using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IChatService
    {
        Task<string> AskAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default);


    }
}