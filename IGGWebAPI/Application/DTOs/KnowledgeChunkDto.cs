using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{


    public sealed class KnowledgeChunkDto
    {
        public long ChunkId { get; set; }

        public long DocumentId { get; set; }

        public int ChunkIndex { get; set; }

        public string Content { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string DocumentTitle { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string? EmbeddingJson { get; set; }

        public double Similarity { get; set; }
    }
    public sealed class StoppedVehicleDto
    {
        public long VehicleId { get; set; }
        public string VehicleNumber { get; set; } = string.Empty;
        public double Speed { get; set; }
        public DateTime StoppedSince { get; set; }
        public int StopDurationMinutes { get; set; }
        public DateTime GpsTime { get; set; }
    }

    public sealed class VehicleStopDurationDto
    {
        public string VehicleNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? StoppedSince { get; set; }
        public DateTime GpsTime { get; set; }
        public int StopDurationMinutes { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public sealed class VehicleTodayRunningSummaryDto
    {
        public string VehicleNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int RunningDurationMinutes { get; set; }
        public int IdleDurationMinutes { get; set; }
        public int StoppedDurationMinutes { get; set; }
        public double DistanceTravelledKm { get; set; }
        public string CurrentStatus { get; set; } = string.Empty;
    }

    public sealed class VehicleStoppageCountDto
    {
        public string VehicleNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int TotalStoppages { get; set; }
        public int TotalStopDurationMinutes { get; set; }
    }

    public sealed class VehicleLocationDto
    {
        public string VehicleNumber { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Speed { get; set; }
        public bool Ignition { get; set; }
        public DateTime GpsTime { get; set; }
        public int MinutesSinceLastUpdate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
