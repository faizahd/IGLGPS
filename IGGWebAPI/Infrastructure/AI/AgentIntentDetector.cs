using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.AI
{
    using Application.DTOs;
    using Application.Enums;
    using Application.Interfaces;

    namespace Infrastructure.AI
    {
        public sealed class AgentIntentDetector : IAgentIntentDetector
        {
            public Task<AgentIntentResult> DetectAsync(
                string message,
                CancellationToken cancellationToken = default)
            {
                if (string.IsNullOrWhiteSpace(message))
                {
                    throw new ArgumentException(
                        "Message cannot be empty.");
                }

                var input = message.ToLowerInvariant();

                AgentIntent intent;
                string reason;

                // 1. Vehicle Location
                if (ContainsAny(input,
                    "current location",
                    "vehicle location",
                    "where is my vehicle",
                    "location batao",
                    "gadi kahan hai",
                    "vehicle kahan hai"))
                {
                    intent = AgentIntent.VehicleLocation;
                    reason = "User is asking for vehicle location.";
                }

                // 2. Vehicle Analytics
                else if (ContainsAny(input,
                    "2 hours",
                    "two hours",
                    "stopped for",
                    "stop duration",
                    "stoppage",
                    "kitni der",
                    "kitne ghante",
                    "kitni baar ruki",
                    "analytics"))
                {
                    intent = AgentIntent.VehicleAnalytics;
                    reason = "User is asking for vehicle analytics.";
                }

                // 3. Live Vehicle Status
                else if (ContainsAny(input,
                    "running",
                    "stopped",
                    "idle",
                    "offline",
                    "vehicle status",
                    "kitni vehicles",
                    "kitni gadi",
                    "how many vehicles"))
                {
                    intent = AgentIntent.LiveVehicleStatus;
                    reason = "User is asking for live vehicle status.";
                }

                // 4. GPS Documentation
                else if (ContainsAny(input,
                    "concox",
                    "protocol",
                    "gps device",
                    "operating voltage",
                    "installation",
                    "how does gps work",
                    "gps kaise",
                    "voltage",
                    "imei",
                    "packet",
                    "documentation"))
                {
                    intent = AgentIntent.Documentation;
                    reason = "User is asking for GPS documentation.";
                }

                // 5. General Conversation
                else if (ContainsAny(input,
                    "hello",
                    "hi",
                    "hello agent",
                    "who are you",
                    "thank you",
                    "thanks"))
                {
                    intent = AgentIntent.GeneralConversation;
                    reason = "General conversation.";
                }
                else
                {
                    intent = AgentIntent.Unknown;
                    reason = "Intent could not be identified.";
                }

                return Task.FromResult(new AgentIntentResult
                {
                    Intent = intent,
                    Reason = reason
                });
            }

            private static bool ContainsAny(
                string input,
                params string[] keywords)
            {
                return keywords.Any(input.Contains);
            }
        }
    }
}
