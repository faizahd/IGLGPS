using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAgentIntentDetector
    {
        Task<AgentIntentResult> DetectAsync(
            string message,
            CancellationToken cancellationToken = default);
    }
}
