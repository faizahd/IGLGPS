using Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public sealed class LLMRequest
    {
        public string SystemPrompt { get; set; } = string.Empty;

        public string UserMessage { get; set; } = string.Empty;

        public string Context { get; set; } = string.Empty;

        public AgentIntent Intent { get; set; }

        public string IntentReason { get; set; } = string.Empty;
    }

}
