using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class RealtimeMessageDto
    {
        public string EventType { get; set; } = string.Empty;

        public object? Data { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
