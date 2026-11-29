using Application.DTOs;
using Application.Interfaces;

namespace Infrastructure.LLM
{
    public sealed class OpenAIProvider : ILLMProvider
    {
        private readonly HttpClient _httpClient;

        public OpenAIProvider(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateAsync(
            LLMRequest request,
            CancellationToken cancellationToken = default)
        {
            // OpenAI-specific request and response handling
            // Convert request.SystemPrompt, UserMessage and Context
            // into OpenAI's supported API format.

            throw new NotImplementedException(
                "Implement OpenAI API integration here.");
        }
    }
}
