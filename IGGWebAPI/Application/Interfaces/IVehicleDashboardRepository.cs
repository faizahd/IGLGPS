using Application.DTOs;

namespace Application.Interfaces
{
    public interface IVehicleDashboardRepository
    {
        Task<VehicleStatusDto?> GetVehicleStatusAsync(
            int customerId,
            CancellationToken cancellationToken);
    }
}