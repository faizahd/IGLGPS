
using Application.DTOs;
using Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories
{
    public sealed class VehicleAnalyticsService : IVehicleAnalyticsService
    {
        private readonly string _connectionString;

        // Initial business-rule settings
        private const int OfflineMinutes = 15;
        private const int MaxGpsGapSeconds = 300;

        public VehicleAnalyticsService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is not configured.");
        }

        private SqlConnection CreateConnection()
            => new(_connectionString);

        private static void ValidateRequest(
            int customerId,
            string? vehicleNumber = null)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (vehicleNumber is not null &&
                string.IsNullOrWhiteSpace(vehicleNumber))
            {
                throw new ArgumentException(
                    "Vehicle number is required.");
            }
        }

        // 1. Get all currently stopped vehicles
        public async Task<IReadOnlyList<StoppedVehicleDto>>
            GetStoppedVehiclesAsync(
                int customerId,
                CancellationToken cancellationToken = default)
        {
            ValidateRequest(customerId);

            const string sql = """
            WITH LatestGps AS
            (
                SELECT
                    v.VehicleId,
                    v.VehicleNumber,
                    g.Speed,
                    g.Ignition,
                    g.GpsTime,
                    ROW_NUMBER() OVER
                    (
                        PARTITION BY v.VehicleId
                        ORDER BY g.GpsTime DESC
                    ) AS RowNumber
                FROM dbo.Vehicles v
                INNER JOIN dbo.GpsHistory g
                    ON g.VehicleId = v.VehicleId
                WHERE v.CustomerId = @CustomerId
                  AND v.IsActive = 1
            ),
            CurrentStopped AS
            (
                SELECT *
                FROM LatestGps
                WHERE RowNumber = 1
                  AND Speed = 0
                  AND Ignition = 0
                  AND GpsTime >= DATEADD(
                      MINUTE, -@OfflineMinutes, @AsOf)
            )
            SELECT
                s.VehicleId,
                s.VehicleNumber,
                s.Speed,
                stopInfo.StoppedSince,
                DATEDIFF(
                    MINUTE, stopInfo.StoppedSince, @AsOf
                ) AS StopDurationMinutes,
                s.GpsTime
            FROM CurrentStopped s
            OUTER APPLY
            (
                SELECT
                    MIN(h.GpsTime) AS StoppedSince
                FROM dbo.GpsHistory h
                WHERE h.VehicleId = s.VehicleId
                  AND h.GpsTime <= s.GpsTime
                  AND h.GpsTime >
                  (
                      SELECT ISNULL(
                          MAX(previousGps.GpsTime),
                          CONVERT(datetime2, '19000101')
                      )
                      FROM dbo.GpsHistory previousGps
                      WHERE previousGps.VehicleId = s.VehicleId
                        AND previousGps.GpsTime < s.GpsTime
                        AND previousGps.Speed > 0
                  )
                  AND h.Speed = 0
                  AND h.Ignition = 0
            ) stopInfo
            WHERE stopInfo.StoppedSince IS NOT NULL
            ORDER BY s.VehicleNumber;
            """;

            await using var connection = CreateConnection();

            var result = await connection.QueryAsync<StoppedVehicleDto>(
                new CommandDefinition(
                    sql,
                    new
                    {
                        CustomerId = customerId,
                        OfflineMinutes,
                        AsOf = DateTime.UtcNow
                    },
                    cancellationToken: cancellationToken));

            return result.AsList();
        }

        // 2. Get continuous stop duration for one vehicle
        public async Task<VehicleStopDurationDto?>
            GetVehicleStopDurationAsync(
                int customerId,
                string vehicleNumber,
                CancellationToken cancellationToken = default)
        {
            ValidateRequest(customerId, vehicleNumber);

            const string sql = """
            WITH VehicleGps AS
            (
                SELECT
                    v.VehicleId,
                    v.VehicleNumber,
                    g.Speed,
                    g.Ignition,
                    g.GpsTime,
                    ROW_NUMBER() OVER
                    (
                        ORDER BY g.GpsTime DESC
                    ) AS RowNumber
                FROM dbo.Vehicles v
                INNER JOIN dbo.GpsHistory g
                    ON g.VehicleId = v.VehicleId
                WHERE v.CustomerId = @CustomerId
                  AND v.VehicleNumber = @VehicleNumber
                  AND v.IsActive = 1
            )
            SELECT
                latest.VehicleNumber,
                CASE
                    WHEN latest.GpsTime <
                         DATEADD(MINUTE, -@OfflineMinutes, @AsOf)
                        THEN 'Offline'
                    WHEN latest.Speed > 0 THEN 'Running'
                    WHEN latest.Ignition = 1 THEN 'Idle'
                    ELSE 'Stopped'
                END AS Status,
                stopInfo.StoppedSince,
                latest.GpsTime,
                CASE
                    WHEN latest.Speed = 0
                     AND latest.Ignition = 0
                     AND latest.GpsTime >=
                         DATEADD(MINUTE, -@OfflineMinutes, @AsOf)
                    THEN DATEDIFF(
                        MINUTE, stopInfo.StoppedSince, @AsOf)
                    ELSE 0
                END AS StopDurationMinutes,
                CASE
                    WHEN latest.GpsTime <
                         DATEADD(MINUTE, -@OfflineMinutes, @AsOf)
                        THEN 'Latest GPS data is stale.'
                    WHEN latest.Speed > 0
                        THEN 'Vehicle is currently running.'
                    WHEN latest.Ignition = 1
                        THEN 'Vehicle is idle with ignition ON.'
                    ELSE 'Vehicle is currently stopped.'
                END AS Message
            FROM VehicleGps latest
            OUTER APPLY
            (
                SELECT MIN(h.GpsTime) AS StoppedSince
                FROM dbo.GpsHistory h
                WHERE h.VehicleId = latest.VehicleId
                  AND h.GpsTime <= latest.GpsTime
                  AND h.GpsTime >
                  (
                      SELECT ISNULL(
                          MAX(p.GpsTime),
                          CONVERT(datetime2, '19000101')
                      )
                      FROM dbo.GpsHistory p
                      WHERE p.VehicleId = latest.VehicleId
                        AND p.GpsTime < latest.GpsTime
                        AND p.Speed > 0
                  )
                  AND h.Speed = 0
                  AND h.Ignition = 0
            ) stopInfo
            WHERE latest.RowNumber = 1;
            """;

            await using var connection = CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<
                VehicleStopDurationDto>(
                new CommandDefinition(
                    sql,
                    new
                    {
                        CustomerId = customerId,
                        VehicleNumber = vehicleNumber.Trim(),
                        OfflineMinutes,
                        AsOf = DateTime.UtcNow
                    },
                    cancellationToken: cancellationToken));
        }

        // 3. Today's running, idle, stopped time and distance
        public async Task<VehicleTodayRunningSummaryDto?>
            GetVehicleTodayRunningSummaryAsync(
                int customerId,
                string vehicleNumber,
                CancellationToken cancellationToken = default)
        {
            ValidateRequest(customerId, vehicleNumber);

            const string sql = """
            DECLARE @DayStart datetime2 = @Today;
            DECLARE @DayEnd datetime2 = DATEADD(DAY, 1, @DayStart);

            WITH VehicleInfo AS
            (
                SELECT VehicleId, VehicleNumber
                FROM dbo.Vehicles
                WHERE CustomerId = @CustomerId
                  AND VehicleNumber = @VehicleNumber
                  AND IsActive = 1
            ),
            DayGps AS
            (
                SELECT
                    g.GpsTime,
                    g.Speed,
                    g.Ignition,
                    g.Odometer,
                    LEAD(g.GpsTime) OVER
                        (ORDER BY g.GpsTime) AS NextGpsTime,
                    LEAD(g.Odometer) OVER
                        (ORDER BY g.GpsTime) AS NextOdometer
                FROM dbo.GpsHistory g
                INNER JOIN VehicleInfo v
                    ON v.VehicleId = g.VehicleId
                WHERE g.GpsTime >= @DayStart
                  AND g.GpsTime < @DayEnd
            ),
            Summary AS
            (
                SELECT
                    SUM(CASE
                        WHEN Speed > 0
                         AND DATEDIFF(SECOND, GpsTime, NextGpsTime)
                             BETWEEN 1 AND @MaxGpsGapSeconds
                        THEN DATEDIFF(SECOND, GpsTime, NextGpsTime)
                        ELSE 0
                    END) AS RunningSeconds,

                    SUM(CASE
                        WHEN Speed = 0 AND Ignition = 1
                         AND DATEDIFF(SECOND, GpsTime, NextGpsTime)
                             BETWEEN 1 AND @MaxGpsGapSeconds
                        THEN DATEDIFF(SECOND, GpsTime, NextGpsTime)
                        ELSE 0
                    END) AS IdleSeconds,

                    SUM(CASE
                        WHEN Speed = 0 AND Ignition = 0
                         AND DATEDIFF(SECOND, GpsTime, NextGpsTime)
                             BETWEEN 1 AND @MaxGpsGapSeconds
                        THEN DATEDIFF(SECOND, GpsTime, NextGpsTime)
                        ELSE 0
                    END) AS StoppedSeconds,

                    SUM(CASE
                        WHEN Odometer IS NOT NULL
                         AND NextOdometer >= Odometer
                         AND DATEDIFF(SECOND, GpsTime, NextGpsTime)
                             BETWEEN 1 AND @MaxGpsGapSeconds
                        THEN NextOdometer - Odometer
                        ELSE 0
                    END) AS DistanceTravelled
                FROM DayGps
            ),
            Latest AS
            (
                SELECT TOP (1)
                    g.Speed,
                    g.Ignition,
                    g.GpsTime
                FROM dbo.GpsHistory g
                INNER JOIN VehicleInfo v
                    ON v.VehicleId = g.VehicleId
                ORDER BY g.GpsTime DESC
            )
            SELECT
                v.VehicleNumber,
                @DayStart AS [Date],
                CAST(ISNULL(s.RunningSeconds, 0) / 60.0
                    AS int) AS RunningDurationMinutes,
                CAST(ISNULL(s.IdleSeconds, 0) / 60.0
                    AS int) AS IdleDurationMinutes,
                CAST(ISNULL(s.StoppedSeconds, 0) / 60.0
                    AS int) AS StoppedDurationMinutes,
                CAST(ISNULL(s.DistanceTravelled, 0)
                    AS float) AS DistanceTravelledKm,
                CASE
                    WHEN l.GpsTime IS NULL THEN 'NoData'
                    WHEN l.GpsTime <
                         DATEADD(MINUTE, -@OfflineMinutes, @AsOf)
                        THEN 'Offline'
                    WHEN l.Speed > 0 THEN 'Running'
                    WHEN l.Ignition = 1 THEN 'Idle'
                    ELSE 'Stopped'
                END AS CurrentStatus
            FROM VehicleInfo v
            CROSS JOIN Summary s
            OUTER APPLY
            (
                SELECT TOP (1)
                    g.Speed,
                    g.Ignition,
                    g.GpsTime
                FROM dbo.GpsHistory g
                WHERE g.VehicleId = v.VehicleId
                ORDER BY g.GpsTime DESC
            ) l;
            """;

            var now = DateTime.UtcNow;
            var today = now.Date;

            await using var connection = CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<
                VehicleTodayRunningSummaryDto>(
                new CommandDefinition(
                    sql,
                    new
                    {
                        CustomerId = customerId,
                        VehicleNumber = vehicleNumber.Trim(),
                        Today = today,
                        AsOf = now,
                        OfflineMinutes,
                        MaxGpsGapSeconds
                    },
                    cancellationToken: cancellationToken));
        }

        // 4. Count today's stoppage transitions
        public async Task<VehicleStoppageCountDto?>
            GetVehicleStoppageCountAsync(
                int customerId,
                string vehicleNumber,
                CancellationToken cancellationToken = default)
        {
            ValidateRequest(customerId, vehicleNumber);

            const string sql = """
            DECLARE @DayStart datetime2 = @Today;
            DECLARE @DayEnd datetime2 = DATEADD(DAY, 1, @DayStart);

            WITH VehicleInfo AS
            (
                SELECT VehicleId, VehicleNumber
                FROM dbo.Vehicles
                WHERE CustomerId = @CustomerId
                  AND VehicleNumber = @VehicleNumber
                  AND IsActive = 1
            ),
            PreviousRecord AS
            (
                SELECT TOP (1)
                    g.GpsTime,
                    g.Speed,
                    g.Ignition
                FROM dbo.GpsHistory g
                INNER JOIN VehicleInfo v
                    ON v.VehicleId = g.VehicleId
                WHERE g.GpsTime < @DayStart
                ORDER BY g.GpsTime DESC
            ),
            TodayRecords AS
            (
                SELECT
                    g.GpsTime,
                    g.Speed,
                    g.Ignition,
                    LAG(g.Speed) OVER
                        (ORDER BY g.GpsTime) AS PreviousSpeed,
                    LAG(g.Ignition) OVER
                        (ORDER BY g.GpsTime) AS PreviousIgnition
                FROM dbo.GpsHistory g
                INNER JOIN VehicleInfo v
                    ON v.VehicleId = g.VehicleId
                WHERE g.GpsTime >= @DayStart
                  AND g.GpsTime < @DayEnd
            ),
            Counted AS
            (
                SELECT
                    SUM(CASE
                        WHEN Speed = 0
                         AND Ignition = 0
                         AND (
                             PreviousSpeed > 0
                             OR PreviousIgnition = 1
                         )
                        THEN 1 ELSE 0
                    END) AS TotalStoppages
                FROM
                (
                    SELECT
                        GpsTime,
                        Speed,
                        Ignition,
                        PreviousSpeed,
                        PreviousIgnition
                    FROM TodayRecords

                    UNION ALL

                    SELECT
                        p.GpsTime,
                        p.Speed,
                        p.Ignition,
                        NULL,
                        NULL
                    FROM PreviousRecord p
                    WHERE NOT EXISTS
                    (
                        SELECT 1 FROM TodayRecords
                    )
                ) records
            )
            SELECT
                v.VehicleNumber,
                @DayStart AS [Date],
                ISNULL(c.TotalStoppages, 0) AS TotalStoppages,
                CAST(0 AS int) AS TotalStopDurationMinutes
            FROM VehicleInfo v
            CROSS JOIN Counted c;
            """;

            await using var connection = CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<
                VehicleStoppageCountDto>(
                new CommandDefinition(
                    sql,
                    new
                    {
                        CustomerId = customerId,
                        VehicleNumber = vehicleNumber.Trim(),
                        Today = DateTime.UtcNow.Date
                    },
                    cancellationToken: cancellationToken));
        }

        // 5. Get the latest GPS location
        public async Task<VehicleLocationDto?>
            GetVehicleCurrentLocationAsync(
                int customerId,
                string vehicleNumber,
                CancellationToken cancellationToken = default)
        {
            ValidateRequest(customerId, vehicleNumber);

            const string sql = """
            SELECT TOP (1)
                v.VehicleNumber,
                g.Latitude,
                g.Longitude,
                g.Speed,
                CAST(g.Ignition AS bit) AS Ignition,
                g.GpsTime,
                DATEDIFF(MINUTE, g.GpsTime, @AsOf)
                    AS MinutesSinceLastUpdate,
                CASE
                    WHEN g.GpsTime <
                         DATEADD(MINUTE, -@OfflineMinutes, @AsOf)
                        THEN 'Offline'
                    WHEN g.Speed > 0 THEN 'Running'
                    WHEN g.Ignition = 1 THEN 'Idle'
                    ELSE 'Stopped'
                END AS Status
            FROM dbo.Vehicles v
            INNER JOIN dbo.GpsHistory g
                ON g.VehicleId = v.VehicleId
            WHERE v.CustomerId = @CustomerId
              AND v.VehicleNumber = @VehicleNumber
              AND v.IsActive = 1
            ORDER BY g.GpsTime DESC;
            """;

            await using var connection = CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<
                VehicleLocationDto>(
                new CommandDefinition(
                    sql,
                    new
                    {
                        CustomerId = customerId,
                        VehicleNumber = vehicleNumber.Trim(),
                        AsOf = DateTime.UtcNow,
                        OfflineMinutes
                    },
                    cancellationToken: cancellationToken));
        }
    }

}
