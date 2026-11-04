namespace IGGWebAPI.Application.DTOs;

public class VehicleDto
{
    public int CustomerID { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string VehicleName { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string IMEI { get; set; } = string.Empty;
    public int? GPSDeviceId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}