using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Services;
namespace Application.Services
{
    public sealed class KnowledgeIngestionService: IKnowledgeIngestionService
    {
        private readonly IDocumentTextExtractor _extractor;
        private readonly IEmbeddingService _embeddingService;
        private readonly IKnowledgeRepository _repository;
        private readonly ILogger<KnowledgeIngestionService> _logger;

        public KnowledgeIngestionService(
    IDocumentTextExtractor extractor,
    IEmbeddingService embeddingService,
    IKnowledgeRepository repository,
    ILogger<KnowledgeIngestionService> logger)
        { 
            _extractor = extractor;
            _embeddingService = embeddingService;
            _repository = repository;
            _logger = logger;
        }

       

        public async Task<long> UploadAsync(
            string fileName,
            Stream fileStream,
            string category,
            CancellationToken cancellationToken = default)
        {
            // 1. Validate input
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("File name is required.");

            if (fileStream == null || !fileStream.CanRead)
                throw new ArgumentException("Invalid file stream.");

            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category is required.");

            var extension = Path.GetExtension(fileName)
                .ToLowerInvariant();

            var allowedExtensions = new[] { ".pdf", ".docx", ".txt" };

            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException(
                    "Only PDF, DOCX and TXT files are supported.");

            cancellationToken.ThrowIfCancellationRequested();

            _logger.LogInformation(
                "Starting knowledge ingestion for {FileName}",
                fileName);

            // 2. Extract document text
            var extractedText = _extractor.Extract(
                fileStream,
                fileName);

            if (string.IsNullOrWhiteSpace(extractedText))
                throw new ArgumentException(
                    "No readable text found in the document.");

            // 3. Split extracted text into chunks
            var chunks = TextChunker.Split(
                extractedText,
                maxCharacters: 3000,
                overlap: 300);

            if (chunks.Count == 0)
                throw new InvalidOperationException(
                    "Unable to generate document chunks.");

            // 4. Save document metadata
            var documentId = await _repository.CreateDocumentAsync(
                Path.GetFileNameWithoutExtension(fileName),
                category,
                fileName,
                cancellationToken);

            // 5. Generate embeddings and save chunks
            for (int i = 0; i < chunks.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var chunk = chunks[i];

                var embedding =
                    await _embeddingService.CreateEmbeddingAsync(
                        chunk,
                        cancellationToken);

                if (embedding == null )
                {
                    throw new InvalidOperationException(
                        $"Invalid embedding dimension for chunk {i}. " +
                        "Expected 1536 dimensions.");
                }

                await _repository.AddChunkAsync(
                    documentId,
                    i,
                    chunk,
                    embedding,
                    cancellationToken);
            }

            _logger.LogInformation(
                "Knowledge ingestion completed. DocumentId: {DocumentId}, Chunks: {ChunkCount}",
                documentId,
                chunks.Count);

            // 6. Return document ID
            return documentId;
        }
    }

}
