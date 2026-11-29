using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ILLMProvider
    {
        Task<string> GenerateAsync(LLMRequest request,CancellationToken cancellationToken = default);
    }
}
