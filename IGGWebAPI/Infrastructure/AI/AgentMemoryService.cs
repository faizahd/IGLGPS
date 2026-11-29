using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.AI
{
    using Application.DTOs;
    using Application.Interfaces;
    using Dapper;
    using IGGWebAPI.Infrastructure.Data;

    public sealed class AgentMemoryService : IAgentMemoryService
    {
        private readonly DapperContext _context;

        public AgentMemoryService(DapperContext context)
        {
            _context = context;
        }

        public async Task SaveMessageAsync(
            int customerId,
            string conversationId,
            string role,
            string content,
            CancellationToken cancellationToken = default)
        {
            const string sql = """
            INSERT INTO AgentConversationHistory
            (
                CustomerId,
                ConversationId,
                Role,
                Content
            )
            VALUES
            (
                @CustomerId,
                @ConversationId,
                @Role,
                @Content
            );
            """;

            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(
                new CommandDefinition(
                    sql,
                    new
                    {
                        CustomerId = customerId,
                        ConversationId = conversationId,
                        Role = role,
                        Content = content
                    },
                    cancellationToken: cancellationToken));
        }

        public async Task<List<ConversationMessage>> GetHistoryAsync(
            int customerId,
            string conversationId,
            int take = 10,
            CancellationToken cancellationToken = default)
        {
            const string sql = """
            SELECT TOP (@Take)
                Id,
                CustomerId,
                ConversationId,
                Role,
                Content,
                CreatedAt
            FROM AgentConversationHistory
            WHERE CustomerId = @CustomerId
              AND ConversationId = @ConversationId
            ORDER BY CreatedAt DESC, Id DESC;
            """;

            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync<ConversationMessage>(
                new CommandDefinition(
                    sql,
                    new
                    {
                        CustomerId = customerId,
                        ConversationId = conversationId,
                        Take = take
                    },
                    cancellationToken: cancellationToken));

            return result
                .Reverse()
                .ToList();
        }
    }
}
