

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace IGGWebAPI.SignalR.Hubs
{
   
    [Authorize]
    public class VehicleHub : Hub
    {
        public async Task JoinCustomer(int customerId)
        {
            // Verify customerId against authenticated user's claims
            // before allowing group membership.

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                $"customer-{customerId}");
        }

        public async Task JoinVehicle(string vehicleId)
        {
            // Verify vehicle belongs to authenticated customer.

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                $"vehicle-{vehicleId}");
        }
    }
}
