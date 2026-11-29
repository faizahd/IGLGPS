using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using PDFtoImage;
using Tesseract;

namespace Infrastructure.Services
{
    public sealed class TesseractPdfOcrService : IPdfOcrService
    {
        private readonly ILogger<TesseractPdfOcrService> _logger;

        public TesseractPdfOcrService(
            ILogger<TesseractPdfOcrService> logger)
        {
            _logger = logger;
        }

        public IReadOnlyDictionary<int, string> ExtractPages(
            byte[] pdfBytes,
            IReadOnlyCollection<int> pageIndexes)
        {
            ArgumentNullException.ThrowIfNull(pdfBytes);
            ArgumentNullException.ThrowIfNull(pageIndexes);

            if (pdfBytes.Length == 0)
                throw new ArgumentException("PDF content is empty.");

            if (pageIndexes.Count == 0)
                return new Dictionary<int, string>();

            // Tesseract language-data directory.
            var tessDataPath = Path.Combine(
                AppContext.BaseDirectory,
                "tessdata");

            var trainedDataFile = Path.Combine(
                tessDataPath,
                "eng.traineddata");

            if (!File.Exists(trainedDataFile))
            {
                throw new FileNotFoundException(
                    "Tesseract English language data was not found.",
                    trainedDataFile);
            }

            var results = new Dictionary<int, string>();

            // Create one engine and reuse it for all requested pages.
            using var engine = new TesseractEngine(
                tessDataPath,
                "eng",
                EngineMode.Default);

            engine.DefaultPageSegMode = PageSegMode.Auto;

            var tempDirectory = Path.Combine(
                Path.GetTempPath(),
                "GpsDocumentOcr",
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(tempDirectory);

            try
            {
                foreach (var pageIndex in pageIndexes.Distinct().OrderBy(x => x))
                {
                    if (pageIndex < 0)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(pageIndexes),
                            $"Invalid PDF page index: {pageIndex}");
                    }

                    var imagePath = Path.Combine(
                        tempDirectory,
                        $"page-{pageIndex}.png");

                    _logger.LogInformation(
                        "Starting OCR for PDF page {PageNumber}",
                        pageIndex + 1);

                    // Render the requested PDF page to PNG.
                    using (var pdfStream = new MemoryStream(pdfBytes))
                    {
                        PDFtoImage.Conversion.SavePng(
                        imageFilename: imagePath,
                        pdfStream: pdfStream,
                        page: pageIndex);
                    }

                    if (!File.Exists(imagePath))
                    {
                        throw new IOException(
                            $"Unable to render PDF page {pageIndex + 1}.");
                    }

                    // Load rendered PNG into Tesseract.
                    using var image = Pix.LoadFromFile(imagePath);

                    using var page = engine.Process(image);

                    var extractedText = page.GetText() ?? string.Empty;

                    results[pageIndex] = extractedText.Trim();

                    _logger.LogInformation(
                        "OCR completed for page {PageNumber}. Characters: {CharacterCount}",
                        pageIndex + 1,
                        extractedText.Length);
                }
            }
            finally
            {
                // Always remove temporary PNG files.
                if (Directory.Exists(tempDirectory))
                {
                    try
                    {
                        Directory.Delete(tempDirectory, recursive: true);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "Could not delete temporary OCR directory {Directory}",
                            tempDirectory);
                    }
                }
            }

            return results;
        }
    }
}
