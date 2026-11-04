
using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IGGWebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IVehicleDashboardService _service;

        public DashboardController(
            IVehicleDashboardService service)
        {
            _service = service;
        }

        [HttpGet("vehicle-status")]
        public async Task<IActionResult> GetVehicleStatus(
            [FromQuery] int customerId,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetVehicleStatusAsync(
                customerId,
                cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Customer vehicle status not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Vehicle status retrieved successfully",
                data = result
            });
        }
    }
}
