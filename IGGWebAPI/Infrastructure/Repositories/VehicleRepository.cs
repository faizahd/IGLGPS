using Dapper;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
using IGGWebAPI.Domain.Entitiese;
using IGGWebAPI.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace IGGWebAPI.Infrastructure.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly DapperContext _context;

    public VehicleRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync(int CustomerID,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT CustomerID,VehicleId as ID, VehicleNumber,IMEI,VehicleName,PlateNumber,Model, GPSDeviceId, IsActive, CreatedAt
            FROM dbo.Vehicles where CustomerID=@CustomerID
            ORDER BY VehicleId DESC;
            """;

        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<Vehicle>(
            new CommandDefinition(
                sql, new { CustomerID = CustomerID }, cancellationToken: cancellationToken));
    }
    
    public async Task<Vehicle?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT VehicleId, VehicleNumber, VehicleName,
                   GPSDeviceId, IsActive, CreatedAt
            FROM dbo.Vehicles
            WHERE VehicleId = @Id;
            """;

        using var connection = _context.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<Vehicle>(
            new CommandDefinition(
                sql, new { Id = id },
                cancellationToken: cancellationToken));
    }
   
    public async Task<Vehicle?> GetByIMEIAsync(string IMEI,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT ID,
                       CustomerId AS CustomerID,
                       IMEI,
                       IsActive
            FROM dbo.GPSDevice
            WHERE IMEI = @IMEI;
            """;

        using var connection = _context.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<Vehicle>(
            new CommandDefinition(
                sql, new { IMEI = IMEI },
                cancellationToken: cancellationToken));
    }
    

public async Task<int> CreateAsync(
    Vehicle vehicle,
    CancellationToken cancellationToken = default)
{
    const string sql = """
        INSERT INTO dbo.Vehicles
        (
            VehicleNumber,
            VehicleName,
            PlateNumber,
            Model,
            IMEI,
            CustomerID,
            GPSDeviceId,
            IsActive
        )
        VALUES
        (
            @VehicleNumber,
            @VehicleName,
            @PlateNumber,
            @Model,
            @IMEI,
            @CustomerID,
            @GPSDeviceId,
            @IsActive
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """;

    using var connection = _context.CreateConnection();

    try
    {
        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sql,
                vehicle,
                cancellationToken: cancellationToken));
    }
    catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
    {
        if (ex.Message.Contains("UX_Vehicles_GPSDeviceId"))
        {
            throw new InvalidOperationException(
                "This GPS device is already assigned to another vehicle.", ex);
        }

        if (ex.Message.Contains("UX_Vehicles_VehicleNumber"))
        {
            throw new InvalidOperationException(
                "This vehicle number already exists.", ex);
        }

        throw;
    }
}

public async Task<bool> UpdateAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Vehicles
            SET VehicleNumber = @VehicleNumber,
                VehicleName = @VehicleName,
                GPSDeviceId = @GPSDeviceId,
                PlateNumber=@PlateNumber,
                Model=@Model,
                IsActive = @IsActive
            WHERE VehicleId = @VehicleId;
            """;

        using var connection = _context.CreateConnection();

        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(
                sql, vehicle,
                cancellationToken: cancellationToken));

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            DELETE FROM dbo.Vehicles
            WHERE VehicleId = @Id;
            """;

        using var connection = _context.CreateConnection();

        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(
                sql, new { Id = id },
                cancellationToken: cancellationToken));

        return affectedRows > 0;
    }
    public async Task<bool> ExistsByVehicleNumberAsync(
    string vehicleNumber,
    int? excludeVehicleId = null,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT CASE WHEN EXISTS
        (
            SELECT 1
            FROM dbo.Vehicles
            WHERE VehicleNumber = @VehicleNumber
              AND (@ExcludeVehicleId IS NULL
                   OR VehicleId <> @ExcludeVehicleId)
        )
        THEN CAST(1 AS BIT)
        ELSE CAST(0 AS BIT)
        END;
        """;

        using var connection = _context.CreateConnection();

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new
                {
                    VehicleNumber = vehicleNumber.Trim(),
                    ExcludeVehicleId = excludeVehicleId
                },
                cancellationToken: cancellationToken));
    }
}