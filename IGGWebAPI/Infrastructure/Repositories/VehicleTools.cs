using Application.Interfaces;
using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;


namespace Infrastructure.Repositories
{
    [McpServerToolType]
    
    public sealed class VehicleTools
    {
        private readonly IVehicleAnalyticsService _vehicleService;

        public VehicleTools( IVehicleAnalyticsService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        // 1. Get all stopped vehicles

        [McpServerTool]
        [Description(
            "Returns the vehicle numbers of all currently stopped vehicles " +
            "for the authorized customer.")]
        public async Task<object> GetStoppedVehicles(CancellationToken cancellationToken)
        {
            return await _vehicleService.GetStoppedVehiclesAsync(1,cancellationToken);
        }

        // 2. Get vehicle stop duration

        [McpServerTool]
        [Description(
            "Returns how long a specific vehicle has been continuously stopped. " +
            "Requires the vehicle number.")]
        public async Task<object> GetVehicleStopDuration(
            [Description("Vehicle registration number")]
        string vehicleNumber,
            CancellationToken cancellationToken)
        {
            return await _vehicleService.GetVehicleStopDurationAsync(1,"323", cancellationToken);
        }

        // 3. Get today's running summary

        [McpServerTool]
        [Description(
            "Returns today's total running duration, stopped duration " +
            "and distance travelled for a specific vehicle.")]
        public async Task<object> GetVehicleTodayRunningSummary(
            [Description("Vehicle registration number")]
        string vehicleNumber,
            CancellationToken cancellationToken)
        {
            return await _vehicleService.GetVehicleTodayRunningSummaryAsync(
                1,vehicleNumber,
                cancellationToken);
        }

        // 4. Get stoppage count

        [McpServerTool]
        [Description(
            "Returns the number of stoppages for a specific vehicle today.")]
        public async Task<object> GetVehicleStoppageCount(
            [Description("Vehicle registration number")]
        string vehicleNumber,
            CancellationToken cancellationToken)
        {
            return await _vehicleService.GetVehicleStoppageCountAsync(
                1,vehicleNumber,
                cancellationToken);
        }

        // 5. Get current location

        [McpServerTool]
        [Description(
            "Returns the latest known GPS location, speed, ignition status " +
            "and GPS timestamp for a specific vehicle.")]
        public async Task<object> GetVehicleCurrentLocation(
            [Description("Vehicle registration number")]
        string vehicleNumber,
            CancellationToken cancellationToken)
        {
            return await _vehicleService.GetVehicleCurrentLocationAsync(
                1,vehicleNumber,
                cancellationToken);
        }
        

    }
}
