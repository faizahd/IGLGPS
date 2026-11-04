using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public sealed record ChatRequest(string Message,string? ConversationId = null);
}
