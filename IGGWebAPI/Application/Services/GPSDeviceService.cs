using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
namespace IGGWebAPI.Application.Services;

public class GPSDeviceService
{
    private readonly IGPSDeviceRepository _repository;

    public GPSDeviceService(IGPSDeviceRepository repository)
    {
        _repository = repository;
    }
    

    public async Task<int> CreateAsync(
        GPSDevice device,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(device.DeviceNumber))
            throw new ArgumentException("Device number is required.");

        if (string.IsNullOrWhiteSpace(device.DeviceName))
            throw new ArgumentException("Device name is required.");

        return await _repository.CreateAsync(
            device, cancellationToken);
    }
    public async Task<GPSDevice?> GetByIdAsync(
    int id,
    CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            throw new ArgumentException(
                "Device ID must be greater than zero.", nameof(id));
        }

        return await _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public async Task<IEnumerable<GPSDevice>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        int Id,
        CancellationToken cancellationToken)
    {
        if (Id <= 0)
        {
            throw new ArgumentException(
                "Device ID must be greater than zero.",
                nameof(Id));
        }



        // Check whether the device exists
        var existingDevice = await _repository.GetByIdAsync(
            Id, cancellationToken);

        if (existingDevice is null)
        {
            return false;
        }

        // Delete the device
        return await _repository.DeleteAsync(Id,cancellationToken);
    }
    public async Task<bool> UpdateAsync(
        GPSDevice device,
        CancellationToken cancellationToken)
    {
        if (device.Id <= 0)
        {
            throw new ArgumentException(
                "Device ID must be greater than zero.",
                nameof(device.Id));
        }

        if (string.IsNullOrWhiteSpace(device.DeviceNumber))
        {
            throw new ArgumentException(
                "Device number is required.");
        }

        if (string.IsNullOrWhiteSpace(device.DeviceName))
        {
            throw new ArgumentException(
                "Device name is required.");
        }

        // Check whether the device exists
        var existingDevice = await _repository.GetByIdAsync(
            device.Id, cancellationToken);

        if (existingDevice is null)
        {
            return false;
        }

        // Update the device
        return await _repository.UpdateAsync(
            device, cancellationToken);
    }

}