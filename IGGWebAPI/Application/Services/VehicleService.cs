using Domain.Entitiese;
using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
using IGGWebAPI.Domain.Entitiese;
using Microsoft.AspNetCore.Http;

namespace IGGWebAPI.Application.Services;

public class VehicleService
{
    private readonly IVehicleRepository _repository;

    public VehicleService(IVehicleRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<VehicleDto>> GetAllAsync(int CustomerID,
        CancellationToken cancellationToken = default)
    {
        var vehicles = await _repository.GetAllAsync(CustomerID,cancellationToken);

        return vehicles.Select(MapToDto);
    }

    public async Task<VehicleDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await _repository.GetByIdAsync(
            id, cancellationToken);

        return vehicle is null ? null : MapToDto(vehicle);
    }



    public async Task<ServiceResult<VehicleDto>> CreateAsync(
        VehicleDto dto,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate IMEI
        if (string.IsNullOrWhiteSpace(dto.IMEI))
        {
            return new ServiceResult<VehicleDto>
            {
                Success = false,
                Message = "IMEI is required."
            };
        }

        // 2. Validate Vehicle Number
        if (string.IsNullOrWhiteSpace(dto.VehicleNumber))
        {
            return new ServiceResult<VehicleDto>
            {
                Success = false,
                Message = "Vehicle Number is required."
            };
        }

        var vehicleNumber = dto.VehicleNumber.Trim();

        // 3. Check duplicate vehicle number
        var exists = await ExistsByVehicleNumberAsync(
            vehicleNumber,
            cancellationToken: cancellationToken);

        if (exists)
        {
            return new ServiceResult<VehicleDto>
            {
                Success = false,
                Message = "This vehicle already exists."
            };
        }

        // 4. Validate GPS Device
        var device = await _repository.GetByIMEIAsync(
            dto.IMEI.Trim(),
            cancellationToken);

        if (device == null)
        {
            return new ServiceResult<VehicleDto>
            {
                Success = false,
                Message = "GPS device with this IMEI is not registered."
            };
        }

        if (!device.IsActive)
        {
            return new ServiceResult<VehicleDto>
            {
                Success = false,
                Message = "GPS device is inactive."
            };
        }

        

        // 5. Create Vehicle Entity
        var vehicle = new Vehicle
        {
            VehicleNumber = vehicleNumber,
            VehicleName = dto.VehicleName.Trim(),
            GPSDeviceId = device.ID,
            Model = dto.Model,
            IMEI = device.IMEI,
            CustomerID = dto.CustomerID,
            IsActive = dto.IsActive
        };

        // 6. Insert Vehicle
        var result = await _repository.CreateAsync(
            vehicle, cancellationToken);

        // 7. Get newly created vehicle
        var createdVehicle = await GetByIdAsync(
            result, cancellationToken);

        return new ServiceResult<VehicleDto>
        {
            Success = true,
            Message = "Vehicle created successfully.",
            Data = createdVehicle
        };
    }



    public async Task<bool> UpdateAsync(
        int id,
        VehicleDto dto,
        CancellationToken cancellationToken = default)
    {
        var vehicle = new Vehicle
        {
            ID = id,
            VehicleNumber = dto.VehicleNumber.Trim(),
            VehicleName = dto.VehicleName.Trim(),
            GPSDeviceId = dto.GPSDeviceId,
            IsActive = dto.IsActive
        };

        return await _repository.UpdateAsync(
            vehicle, cancellationToken);
    }

    public Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _repository.DeleteAsync(id, cancellationToken);
    }

    private static VehicleDto MapToDto(Vehicle vehicle)
    {
        return new VehicleDto
        {
            CustomerID = vehicle.CustomerID,
            VehicleNumber = vehicle.VehicleNumber,
            VehicleName = vehicle.VehicleName,
            GPSDeviceId = vehicle.GPSDeviceId,
            IsActive = vehicle.IsActive,
            CreatedAt = vehicle.CreatedAt
        };
    }
    public Task<bool> ExistsByVehicleNumberAsync(
    string vehicleNumber,
    int? excludeVehicleId = null,
    CancellationToken cancellationToken = default)
    {
        return _repository.ExistsByVehicleNumberAsync(
            vehicleNumber,
            excludeVehicleId,
            cancellationToken);
    }
}