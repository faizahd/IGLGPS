using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IGpsDocumentationService
    {
        Task<string> SearchAsync(
            string question,
            CancellationToken cancellationToken = default);
    }
}
