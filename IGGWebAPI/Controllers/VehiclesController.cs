using Domain.Entitiese;
using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Application.Services;
using IGGWebAPI.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using static Microsoft.FSharp.Core.ByRefKinds;

namespace IGGWebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/vehicles")]
public class VehiclesController : ControllerBase
{
    private readonly VehicleService _service;

    public VehiclesController(VehicleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetVehicles(
    [FromQuery] int customerId,
    CancellationToken cancellationToken)
    {
        var vehicles = await _service.GetAllAsync(
            customerId, cancellationToken);

        return Ok(new ApiResponse
        {
            StatusCode = 200,
            Success = true,
            Message = "Vehicles retrieved successfully",
            Data = vehicles
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var vehicle = await _service.GetByIdAsync(
            id, cancellationToken);

        if (vehicle is null)
            return NotFound(new { message = "Vehicle not found." });

        return Ok(vehicle);
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(
    [FromBody] VehicleDto dto,
    CancellationToken cancellationToken)
    {

        try
        {
            //dto.VehicleNumber = vehicleNumber;

            var result = await _service.CreateAsync(dto, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message,
                    data = result.Data
                });
            }
            return Ok(new
            {
                success = true,
                message = result.Message,
                data = result.Data
            });


        }
        catch (SqlException ex)
            when ((ex.Number == 2601 || ex.Number == 2627) &&
                  ex.Message.Contains(
                      "UX_Vehicles_VehicleNumber",
                      StringComparison.OrdinalIgnoreCase))
        {
            // Handles duplicate inserts caused by simultaneous requests.
            return Conflict(new
            {
                statusCode = StatusCodes.Status409Conflict,
                success = false,
                message = "This vehicle already exists.",
                data = (object?)null
            });
            
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] VehicleDto dto,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid vehicle ID." });

        if (string.IsNullOrWhiteSpace(dto.VehicleNumber) ||
            string.IsNullOrWhiteSpace(dto.VehicleName))
        {
            return BadRequest(new
            {
                message = "Vehicle number and vehicle name are required."
            });
        }

        var updated = await _service.UpdateAsync(
            id, dto, cancellationToken);

        if (!updated)
            return NotFound(new { message = "Vehicle not found." });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteAsync(
            id, cancellationToken);

        if (!deleted)
            return NotFound(new { message = "Vehicle not found." });

        return NoContent();
    }

   
}