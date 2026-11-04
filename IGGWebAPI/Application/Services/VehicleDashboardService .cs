using Application.DTOs;
using Application.Interfaces;

namespace Application.Services
{
    public class VehicleDashboardService : IVehicleDashboardService
    {
        private readonly IVehicleDashboardRepository _repository;

        public VehicleDashboardService(
            IVehicleDashboardRepository repository)
        {
            _repository = repository;
        }

        public async Task<VehicleStatusDto?> GetVehicleStatusAsync(
            int customerId,
            CancellationToken cancellationToken)
        {
            return await _repository.GetVehicleStatusAsync(
                customerId,
                cancellationToken);
        }
    }
}