using IGGWebAPI.Domain.Entities;
using IGGWebAPI.Domain.Entitiese;

namespace IGGWebAPI.Application.Interfaces;

public interface IVehicleRepository
{
    Task<IEnumerable<Vehicle>> GetAllAsync(int CustomerID,
        CancellationToken cancellationToken = default);
    Task<Vehicle?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);
    Task<int> CreateAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByVehicleNumberAsync(string vehicleNumber, int? excludeVehicleId, CancellationToken cancellationToken);
    Task<Vehicle?> GetByIMEIAsync(string IMEI, CancellationToken cancellationToken = default);
    
    }