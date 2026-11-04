using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Application.Services
{
    [McpServerToolType]
    public static class GreetTool
    {
        [McpServerTool]
        [Description("Greets a person by name.")]
        public static string Greet([Description("The   person's name")] string name)
        {
            return $"Hello, {name}! MCP is working.";
        }

    }
}
