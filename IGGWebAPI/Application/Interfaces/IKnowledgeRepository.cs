using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IKnowledgeRepository
    {
        Task<long> CreateDocumentAsync(
            string title,
            string category,
            string fileName,
            CancellationToken cancellationToken = default);

        Task AddChunkAsync(
            long documentId,
            int chunkIndex,
            string content,
            float[] embedding,
            CancellationToken cancellationToken = default);

        Task<List<KnowledgeChunkDto>> SearchAsync(
            float[] embedding,
            int topK = 5,
            CancellationToken cancellationToken = default);
    }

}
