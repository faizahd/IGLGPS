

using Application.DTOs;

namespace Application.Interfaces
{
    public interface IChatService
    {
        Task<string> AskAsync(ChatRequest request, CancellationToken cancellationToken = default);
    }
}