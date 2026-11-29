using Application.DTOs;
using Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Repositories
{
    public sealed class KnowledgeRepository : IKnowledgeRepository
    {
        private readonly string _connectionString;

        public KnowledgeRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string not configured.");
        }

        // 1. Save document metadata
        public async Task<long> CreateDocumentAsync(
            string title,
            string category,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            const string sql = """
            INSERT INTO dbo.KnowledgeDocuments
                (Title, Category, FileName, CreatedAt)
            OUTPUT INSERTED.DocumentId
            VALUES
                (@Title, @Category, @FileName, GETUTCDATE());
            """;

            await using var connection =
                new SqlConnection(_connectionString);

            var command = new CommandDefinition(
                sql,
                new
                {
                    Title = title,
                    Category = category,
                    FileName = fileName
                },
                cancellationToken: cancellationToken);

            return await connection.ExecuteScalarAsync<long>(command);
        }

        // 2. Save document chunk and embedding

        public async Task AddChunkAsync(
            long documentId,
            int chunkIndex,
            string content,
            float[] embedding,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Chunk content cannot be empty.");

            if (embedding == null || embedding.Length != 768)
                throw new ArgumentException(
                    "Embedding must contain 768 dimensions.");

            const string sql = """
        INSERT INTO dbo.KnowledgeChunks
        (
            DocumentId,
            ChunkIndex,
            ChunkText,
            Embedding
        )
        VALUES
        (
            @DocumentId,
            @ChunkIndex,
            @ChunkText,
            @Embedding
        );
        """;

            await using var connection =
                new SqlConnection(_connectionString);

            var embeddingJson = JsonSerializer.Serialize(embedding);

            var command = new CommandDefinition(
                sql,
                new
                {
                    DocumentId = documentId,
                    ChunkIndex = chunkIndex,
                    ChunkText = content,
                    Embedding = embeddingJson
                },
                cancellationToken: cancellationToken);

            await connection.ExecuteAsync(command);
        }

        public async Task<List<KnowledgeChunkDto>> SearchAsync(
    float[] embedding,
    int topK = 5,
    CancellationToken cancellationToken = default)
        {
            using var connection = new SqlConnection(_connectionString);

            const string sql = @"
        SELECT
            kc.Id as ChunkId,
            kc.DocumentId,
            kc.ChunkIndex,
            kc.ChunkText AS Content,
            kd.Title,
            kd.Category,
             kc.Embedding AS EmbeddingJson
        FROM dbo.KnowledgeChunks kc
        INNER JOIN dbo.KnowledgeDocuments kd
            ON kd.DocumentId = kc.DocumentId;";

            var rows = await connection.QueryAsync<KnowledgeChunkDto>(
                new CommandDefinition(
                    sql,
                    cancellationToken: cancellationToken));

            var results = rows
    .Select(chunk =>
    {
        var storedEmbedding =
            JsonSerializer.Deserialize<float[]>(
                chunk.EmbeddingJson ?? "[]")
            ?? Array.Empty<float>();

        var similarity = CosineSimilarity(
            embedding,
            storedEmbedding);

        Console.WriteLine(
            $"ChunkId: {chunk.ChunkId}, " +
            $"Query dimensions: {embedding.Length}, " +
            $"Stored dimensions: {storedEmbedding.Length}, " +
            $"Similarity: {similarity}");

                return new
                {
                    Chunk = chunk,
                    Similarity = similarity
                };
            })
            .OrderByDescending(x => x.Similarity)
            .Take(topK)
            .Select(x =>
            {
                x.Chunk.Similarity = x.Similarity;
                return x.Chunk;
            })
            .ToList();

            return results;
        }

        private static double CosineSimilarity(float[] a, float[] b)
        {
            if (a.Length == 0 || a.Length != b.Length)
                return 0;

            double dot = 0;
            double magnitudeA = 0;
            double magnitudeB = 0;

            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                magnitudeA += a[i] * a[i];
                magnitudeB += b[i] * b[i];
            }

            if (magnitudeA == 0 || magnitudeB == 0)
                return 0;

            return dot / (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
        }
    }
}
