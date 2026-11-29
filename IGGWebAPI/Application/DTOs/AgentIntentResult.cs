using Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public sealed class AgentIntentResult
    {
        public AgentIntent Intent { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
