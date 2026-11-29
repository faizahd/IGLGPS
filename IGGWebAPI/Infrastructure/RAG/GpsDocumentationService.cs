using Application.Interfaces;
namespace Infrastructure.RAG
{
    public sealed class GpsDocumentationService: IGpsDocumentationService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IKnowledgeRepository _knowledgeRepository;

        public GpsDocumentationService(
           IKnowledgeRepository knowledgeRepository,
            IEmbeddingService embeddingService)
        {
            _embeddingService = embeddingService;
            _knowledgeRepository = knowledgeRepository;
        }

        public async Task<string> SearchAsync(
            string question,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(question))
                return string.Empty;

            // Step 1: Convert question into embedding.
            var embedding =
                await _embeddingService.CreateEmbeddingAsync(
                    question,
                    cancellationToken);

            // Step 2: Search relevant GPS document chunks.
            var chunks =
                await _knowledgeRepository.SearchAsync(
                    embedding,
                    topK: 5,
                    cancellationToken);

            // Step 3: Format retrieved document content.
            if (chunks.Count == 0)
                return "No relevant GPS documentation was found.";

            return string.Join(
                "\n\n",
                chunks.Select(x =>
                    $"Source: {x.Title}\n" +
                    $"Category: {x.Category}\n" +
                    $"Content: {x.Content}"));
        }
       
    }
}
