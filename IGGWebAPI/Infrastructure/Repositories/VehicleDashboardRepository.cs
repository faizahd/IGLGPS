using Application.DTOs;
using Application.Interfaces;
using Dapper;
using IGGWebAPI.Infrastructure.Data;
using System.Data;

namespace Infrastructure.Repositories
{
    public class VehicleDashboardRepository : IVehicleDashboardRepository
    {
        private readonly DapperContext _context;

        public VehicleDashboardRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<VehicleStatusDto?> GetVehicleStatusAsync(
            int customerId,
            CancellationToken cancellationToken)
        {
            using var connection = _context.CreateConnection();

            var command = new CommandDefinition(
                "dbo.GetCustomerVehicleStatus",
                new { CustomerId = customerId },
                commandType: CommandType.StoredProcedure, commandTimeout: 60,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<VehicleStatusDto>(
                command);
        }
    }
}