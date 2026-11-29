using Application.DTOs;
using Application.Interfaces;
using static Application.Interfaces.IChatService;

namespace Infrastructure.Repositories
{
    public sealed class ChatService :IChatService
    {
        private readonly ILLMProvider _llmProvider;
        private readonly IGpsDocumentationService _gpsDocumentationService;

        public ChatService(
            ILLMProvider llmProvider,
            IGpsDocumentationService gpsDocumentationService)
        {
            _llmProvider = llmProvider;
            _gpsDocumentationService = gpsDocumentationService;
        }

        public async Task<string> AskAsync(
            ChatRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                throw new ArgumentException(
                    "Please enter your question.");
            }

            // Step 1: Retrieve relevant GPS documentation
            var context = await _gpsDocumentationService.SearchAsync(
                request.Message,
                cancellationToken);

            // Step 2: Prepare common LLM request
            var llmRequest = new LLMRequest
            {
                SystemPrompt = """
                Answer clearly and accurately.
                If the answer is not available in the provided context
                or tools, say that you cannot verify it.
                """,

                UserMessage = request.Message,

                // Empty RAG context is allowed.
                // The LLM may still answer using MCP tools.
                Context = context ?? string.Empty
            };

            // Step 3: Call whichever provider DI selected
            return await _llmProvider.GenerateAsync(
                llmRequest,
                cancellationToken);
        }
    }
}
