using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class VehicleStatusDto
    {
        public int TotalVehicles { get; set; }
        public int Running { get; set; }
        public int Stopped { get; set; }
        public int Idle { get; set; }
        public int Offline { get; set; }
    }
}
