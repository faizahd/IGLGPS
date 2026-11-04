namespace IGGWebAPI.Domain.Entitiese
{
    public class Vehicle
    {
        public int ID { get; set; }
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

}
