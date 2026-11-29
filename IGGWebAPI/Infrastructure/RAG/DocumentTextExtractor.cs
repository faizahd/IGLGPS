
using Application.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using DocumentFormat.OpenXml.Wordprocessing;

public sealed class DocumentTextExtractor : IDocumentTextExtractor
{
    

    private readonly IPdfOcrService _pdfOcrService;

    public DocumentTextExtractor(IPdfOcrService pdfOcrService)
    {
        _pdfOcrService = pdfOcrService;
    }

    public string Extract(Stream stream, string fileName)
    {
        ArgumentNullException.ThrowIfNull(stream);

        if (!stream.CanRead)
            throw new ArgumentException("Stream is not readable.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        if (stream.CanSeek)
            stream.Position = 0;

        var extension =
            Path.GetExtension(fileName).ToLowerInvariant();

        string extractedText = extension switch
        {
            ".pdf" => ExtractPdf(stream),
            ".docx" => ExtractDocx(stream),
            ".txt" => ExtractTxt(stream),

            _ => throw new ArgumentException(
                "Only PDF, DOCX and TXT files are supported.")
        };

        return NormalizeText(extractedText);
    }

    private string ExtractPdf(Stream stream)
    {
        using var memory = new MemoryStream();

        stream.CopyTo(memory);

        var pdfBytes = memory.ToArray();

        var pageTexts = new List<string>();
        var pagesNeedingOcr = new List<int>();

        using (var document = PdfDocument.Open(
            new MemoryStream(pdfBytes)))
        {
            int pageIndex = 0;

            foreach (var page in document.GetPages())
            {
                var pageText = page.Text ?? string.Empty;

                pageTexts.Add(pageText);

                if (!HasMeaningfulText(pageText))
                {
                    pagesNeedingOcr.Add(pageIndex);
                }

                pageIndex++;
            }
        }

        if (pagesNeedingOcr.Count == 0)
        {
            return string.Join(
                Environment.NewLine,
                pageTexts);
        }

        // OCR only pages where PdfPig could not extract meaningful text.
        var ocrResults = _pdfOcrService.ExtractPages(
            pdfBytes,
            pagesNeedingOcr);

        foreach (var pageIndex in pagesNeedingOcr)
        {
            if (ocrResults.TryGetValue(pageIndex, out var ocrText)
                && HasMeaningfulText(ocrText))
            {
                pageTexts[pageIndex] = ocrText;
            }
        }

        return string.Join(
            Environment.NewLine,
            pageTexts);
    }

    private static bool HasMeaningfulText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var words = Regex.Matches(
            text,
            @"\b[\p{L}\p{N}]+\b");

        var alphanumericCount = text.Count(char.IsLetterOrDigit);

        return words.Count >= 12 &&
               alphanumericCount >= 80;
    }

    private static string ExtractDocx(Stream stream)
    {
        using var document =
            WordprocessingDocument.Open(stream, false);

        var body = document.MainDocumentPart?.Document.Body;

        if (body == null)
            return string.Empty;

        return string.Join(
            Environment.NewLine,
            body.Descendants<Paragraph>()
                .Select(p => p.InnerText)
                .Where(p => !string.IsNullOrWhiteSpace(p)));
    }

    private static string ExtractTxt(Stream stream)
    {
        using var reader = new StreamReader(
            stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);

        return reader.ReadToEnd();
    }

    private static string NormalizeText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = text.Replace("\r\n", "\n")
                   .Replace("\r", "\n");

        text = Regex.Replace(text, @"[ \t]+", " ");

        text = Regex.Replace(text, @"\n{3,}", "\n\n");

        return text.Trim();
    }
}


