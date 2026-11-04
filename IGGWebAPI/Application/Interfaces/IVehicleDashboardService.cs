using Application.DTOs;

namespace Application.Interfaces
{
    public interface IVehicleDashboardService
    {
        Task<VehicleStatusDto?> GetVehicleStatusAsync(
            int customerId,
            CancellationToken cancellationToken);
    }
}