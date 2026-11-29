using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    
        public sealed class AgentRequest
        {
            public int CustomerId { get; set; }

            public string Message { get; set; } = string.Empty;

            public string? ConversationId { get; set; }
        }
    
}
