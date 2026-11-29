using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IEmbeddingService
    {
        Task<float[]> CreateEmbeddingAsync(
            string text,
            CancellationToken cancellationToken = default);
    }
}
