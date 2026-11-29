using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAgentOrchestrator
    {
        Task<ActionResult<AgentResponse>> ExecuteAsync(
        AgentRequest request,
        CancellationToken cancellationToken = default);
    }
}
