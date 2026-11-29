using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public sealed class AgentResponse
    {
        public string ConversationId { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
    }
}
