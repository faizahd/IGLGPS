using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IRealtimeNotificationService
    {
        public interface IRealtimeNotificationService
        {
            Task SendToCustomerAsync(
                int customerId,
                RealtimeMessageDto message,
                CancellationToken cancellationToken = default);

            Task SendToVehicleAsync(
                string vehicleId,
                RealtimeMessageDto message,
                CancellationToken cancellationToken = default);

            Task SendToAllAsync(
                RealtimeMessageDto message,
                CancellationToken cancellationToken = default);
        }
    }
}
