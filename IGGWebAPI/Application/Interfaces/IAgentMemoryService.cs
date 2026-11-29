using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAgentMemoryService
    {
        Task SaveMessageAsync(
            int customerId,
            string conversationId,
            string role,
            string content,
            CancellationToken cancellationToken = default);

        Task<List<ConversationMessage>> GetHistoryAsync(
            int customerId,
            string conversationId,
            int take = 10,
            CancellationToken cancellationToken = default);
    }
}
