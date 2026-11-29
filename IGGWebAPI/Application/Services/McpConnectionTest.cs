using System;
using System.Collections.Generic;
using System.Text;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Application.Services
{

  
    public class McpConnectionTest
    {
        private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;

        public McpConnectionTest(Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task TestConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            var mcpUrl = _configuration["OpenAI:McpServerUrl"];

            if (string.IsNullOrWhiteSpace(mcpUrl))
            {
                throw new InvalidOperationException(
                    "OpenAI:McpServerUrl is missing.");
            }

            var transport = new HttpClientTransport(
                new HttpClientTransportOptions
                {
                    Endpoint = new Uri(mcpUrl),
                    TransportMode = HttpTransportMode.StreamableHttp
                });

            await using var client =
                await McpClient.CreateAsync(transport);
            try
            {
                // Step 1: Discover registered MCP tools
                var tools = await client.ListToolsAsync(
                    cancellationToken: cancellationToken);

                foreach (var tool in tools)
                {
                    Console.WriteLine(
                        $"MCP tool: {tool.Name} - {tool.Description}");
                }

                // Step 2: Execute VehicleTools.GetVehicleStatus
                var result = await client.CallToolAsync(
                    "get_vehicle_status",
                    new Dictionary<string, object?>
                    {
                        ["customerId"] = 10
                    },
                    cancellationToken: cancellationToken);

                // Step 3: Display result
                Console.WriteLine("MCP Tool Result:");

                foreach (var content in result.Content)
                {
                    if (content is ModelContextProtocol.Protocol.TextContentBlock text)
                    {
                        Console.WriteLine(text.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MCP Error: {ex}");
            }
        }
    }

}
