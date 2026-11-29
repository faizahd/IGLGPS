using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Infrastructure.AIEmbedding
{



   
    public sealed class EmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;

        public EmbeddingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<float[]> CreateEmbeddingAsync(
            string text,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text is required.");

            var requestBody = new
            {
                model = "nomic-embed-text",
                input = text
            };

            var json = JsonSerializer.Serialize(requestBody);

            using var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.PostAsync(
                "/api/embed",
                content,
                cancellationToken);

            var responseText = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Ollama embedding error: {responseText}",
                    null,
                    response.StatusCode);
            }

            using var document = JsonDocument.Parse(responseText);

            var embedding = document.RootElement
                .GetProperty("embeddings")[0];

            return embedding
                .EnumerateArray()
                .Select(x => x.GetSingle())
                .ToArray();
        }
    }
}





