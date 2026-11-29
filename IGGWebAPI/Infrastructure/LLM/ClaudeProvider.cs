using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace Infrastructure.LLM
{
    public sealed class ClaudeProvider : ILLMProvider
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ClaudeProvider(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GenerateAsync(
            LLMRequest request,
            CancellationToken cancellationToken = default)
        {
            var apiKey =
                Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
                ?? _configuration["Claude:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Claude API key is missing.");
            }

            var model = _configuration["Claude:Model"]
                        ?? "Claude Opus,5.5";

            var body = new
            {
                model,
                max_tokens = 2048,
                system = request.SystemPrompt,
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = $"""
                            Retrieved GPS documentation:

                            <retrieved_context>
                            {request.Context}
                            </retrieved_context>

                            User question:
                            {request.UserMessage}
                            """
                    }
                }
            };

            using var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.anthropic.com/v1/messages");

            httpRequest.Headers.Add("x-api-key", apiKey);
            httpRequest.Headers.Add("anthropic-version", "2023-06-01");

            httpRequest.Content = JsonContent.Create(body);

            using var response = await _httpClient.SendAsync(
                httpRequest,
                cancellationToken);

            var responseText = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Claude API error ({(int)response.StatusCode}): {responseText}",
                    null,
                    response.StatusCode);
            }

            using var document = JsonDocument.Parse(responseText);

            var answer = new System.Text.StringBuilder();

            if (document.RootElement.TryGetProperty(
                "content", out var content))
            {
                foreach (var item in content.EnumerateArray())
                {
                    if (
                        item.TryGetProperty("type", out var type) &&
                        type.GetString() == "text" &&
                        item.TryGetProperty("text", out var text))
                    {
                        answer.AppendLine(text.GetString());
                    }
                }
            }

            if (answer.Length == 0)
            {
                throw new InvalidOperationException(
                    "Claude returned no text response.");
            }

            return answer.ToString().Trim();
        }
    }
}