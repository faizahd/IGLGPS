
using Dapper;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
using IGGWebAPI.Infrastructure.Data;
using System.Data;

namespace IGGWebAPI.Infrastructure.Repositories;

public class GPSDeviceRepository : IGPSDeviceRepository
{
    private readonly DapperContext _context;

    public GPSDeviceRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GPSDevice>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<GPSDevice>(
            new CommandDefinition(
                "dbo.usp_GPSDevice_GetAll",
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }

    public async Task<GPSDevice?> GetByIdAsync(
        int id, CancellationToken cancellationToken)
    {
        using var connection = _context.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<GPSDevice>(
            new CommandDefinition(
                "dbo.usp_GPSDevice_GetById",
                new { Id = id },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }

    public async Task<int> CreateAsync(
        GPSDevice device, CancellationToken cancellationToken)
    {
        using var connection = _context.CreateConnection();

        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                "dbo.usp_GPSDevice_Create",
                new
                {
                    device.DeviceNumber,
                    device.DeviceName,
                    device.Model,
                    device.IsActive,
                    device.CreatedAt
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateAsync(
        GPSDevice device, CancellationToken cancellationToken)
    {
        using var connection = _context.CreateConnection();

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                "dbo.usp_GPSDevice_Update",
                new
                {
                    device.Id,
                    device.DeviceNumber,
                    device.DeviceName,
                    device.Model,
                    device.IsActive
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }

    public async Task<bool> DeleteAsync(
        int id, CancellationToken cancellationToken)
    {
        using var connection = _context.CreateConnection();

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                "dbo.usp_GPSDevice_Delete",
                new { Id = id },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }
}
