using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public sealed class ConversationMessage
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public string ConversationId { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
