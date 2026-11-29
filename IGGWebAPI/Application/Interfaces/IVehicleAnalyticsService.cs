using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{


    public interface IVehicleAnalyticsService
    {
        Task<IReadOnlyList<StoppedVehicleDto>> GetStoppedVehiclesAsync(
            int customerId,
            CancellationToken cancellationToken = default);

        Task<VehicleStopDurationDto?> GetVehicleStopDurationAsync(
            int customerId,
            string vehicleNumber,
            CancellationToken cancellationToken = default);

        Task<VehicleTodayRunningSummaryDto?> GetVehicleTodayRunningSummaryAsync(
            int customerId,
            string vehicleNumber,
            CancellationToken cancellationToken = default);

        Task<VehicleStoppageCountDto?> GetVehicleStoppageCountAsync(
            int customerId,
            string vehicleNumber,
            CancellationToken cancellationToken = default);

        Task<VehicleLocationDto?> GetVehicleCurrentLocationAsync(
            int customerId,
            string vehicleNumber,
            CancellationToken cancellationToken = default);
    }
}
