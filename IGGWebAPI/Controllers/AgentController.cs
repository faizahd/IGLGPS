using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IGGWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        private readonly IAgentOrchestrator _agent;

        public AgentController(IAgentOrchestrator agent)
        {
            _agent = agent;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask(
            AgentRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _agent.ExecuteAsync(
                request,
                cancellationToken);

            return Ok(new
            {
                answer = result
            });
        }
    }
}
