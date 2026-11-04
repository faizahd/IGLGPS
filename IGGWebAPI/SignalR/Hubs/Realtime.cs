using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.SignalR;
using IGGWebAPI.SignalR.Hubs;

namespace IGGWebAPI.SignalR.Services
{
    public class SignalRNotificationService
        : IRealtimeNotificationService
    {
        private readonly IHubContext<VehicleHub> _hubContext;

        public SignalRNotificationService(
            IHubContext<VehicleHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendToCustomerAsync(
            int customerId,
            RealtimeMessageDto message,
            CancellationToken cancellationToken = default)
        {
            await _hubContext.Clients
                .Group($"customer-{customerId}")
                .SendAsync(
                    message.EventType,
                    message,
                    cancellationToken);
        }

        public async Task SendToVehicleAsync(
            string vehicleId,
            RealtimeMessageDto message,
            CancellationToken cancellationToken = default)
        {
            await _hubContext.Clients
                .Group($"vehicle-{vehicleId}")
                .SendAsync(
                    message.EventType,
                    message,
                    cancellationToken);
        }

        public async Task SendToAllAsync(
            RealtimeMessageDto message,
            CancellationToken cancellationToken = default)
        {
            await _hubContext.Clients.All.SendAsync(
                message.EventType,
                message,
                cancellationToken);
        }
    }
}