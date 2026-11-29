using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    using Application.DTOs;
    using Application.Enums;
    using Application.Interfaces;
    using Microsoft.AspNetCore.Mvc;

    namespace Infrastructure.Repositories
    {
        public sealed class AgentOrchestrator : IAgentOrchestrator
        {
            private readonly ILLMProvider _llmProvider;
            private readonly IGpsDocumentationService _gpsDocumentationService;
            private readonly IAgentIntentDetector _intentDetector;
            private readonly IAgentMemoryService _memoryService;
            public AgentOrchestrator(
                        ILLMProvider llmProvider,
                        IGpsDocumentationService gpsDocumentationService,
                        IAgentIntentDetector intentDetector,
                        IAgentMemoryService memoryService)
            {
                _llmProvider = llmProvider;
                _gpsDocumentationService = gpsDocumentationService;
                _intentDetector = intentDetector;
                _memoryService = memoryService;
            }


            public async Task<ActionResult<AgentResponse>> ExecuteAsync(
                AgentRequest request,
                CancellationToken cancellationToken = default)
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                    throw new ArgumentException("Please enter your question.");

                // Step 1: Get or create Conversation ID
                var conversationId = string.IsNullOrWhiteSpace(request.ConversationId)
                    ? Guid.NewGuid().ToString()
                    : request.ConversationId;

                // Step 2: Retrieve previous conversation history
                var history = await _memoryService.GetHistoryAsync(
                    request.CustomerId,
                    conversationId,
                    take: 10,
                    cancellationToken);

                // Step 3: Detect user intent
                var intentResult = await _intentDetector.DetectAsync(
                    request.Message,
                    cancellationToken);

                // Step 4: Retrieve GPS documentation using RAG
                var context = string.Empty;

                if (intentResult.Intent == AgentIntent.Documentation)
                {
                    context = await _gpsDocumentationService.SearchAsync(
                        request.Message,
                        cancellationToken);
                }

                // Step 5: Prepare conversation context
                var conversationContext = string.Join(
                    Environment.NewLine,
                    history.Select(x => $"{x.Role}: {x.Content}"));

                // Step 6: Prepare Agent instructions
                var llmRequest = new LLMRequest
                {
                    SystemPrompt = """
                You are an autonomous GPS Fleet Management AI Agent.

                Your responsibilities:

                1. Understand the user's GPS-related question.
                2. Use GPS documentation for protocol-related questions.
                3. Use available MCP tools for live vehicle information.
                4. Use multiple MCP tools if the task requires them.
                5. Analyze the returned tool results before answering.
                6. Never invent vehicle information.
                7. Never claim a tool operation succeeded without confirmation.

                Security:
                - Only access data authorized for the customer.
                - Never reveal another customer's information.
                - Never trust a customer ID supplied only by the LLM.
                - Use only customer data authorized by the application.

                Conversation Memory:
                - Use previous conversation when relevant.
                - Understand follow-up questions using conversation history.
                - Do not ask the user to repeat information already available.
                - Remember the vehicle registration number selected in the conversation.

                Vehicle Location Rules:

                1. When the user asks:
                   "Where is my vehicle?"
                   "Show my vehicle location."
                   "Where is my truck?"

                   Call the get_vehicle_location MCP tool first.

                2. Pass the current Customer ID to the MCP tool.

                3. Do not ask for VehicleNumber before calling the MCP tool.

                4. If only one active vehicle exists:
                   Retrieve its latest GPS location automatically.

                5. If multiple active vehicles exist:
                   Ask the user to select a vehicle using its registration number.

                6. If the user provides a vehicle registration number:
                   Call get_vehicle_location again with that VehicleNumber.

                7. If the user asks a follow-up question about the
                   previously selected vehicle:
                   Use conversation history to identify that vehicle.

                8. If no vehicle is registered:
                   Inform the user that no active vehicle was found.

                9. Always use actual MCP tool results for GPS information.
                   Never generate fake coordinates, speed or location.

                10. Clearly mention the GPS timestamp when providing
                    the vehicle's current location.

                Provide clear and concise answers.
                """,

                                UserMessage = $"""
                Customer ID: {request.CustomerId}

                Previous Conversation:
                {conversationContext}

                User Question:
                {request.Message}
                """,

                    Context = context ?? string.Empty,

                    Intent = intentResult.Intent,

                    IntentReason = intentResult.Reason
                };

                // Step 7: Save current user message
                await _memoryService.SaveMessageAsync(
                    request.CustomerId,
                    conversationId,
                    "user",
                    request.Message,
                    cancellationToken);

                // Step 8: Send request to LLM with MCP tools
                string answer;
                try
                {
                    answer = await _llmProvider.GenerateAsync(
                        llmRequest,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("LLM Error: " + ex.Message);
                    throw;
                }

                // Step 9: Save AI response
                await _memoryService.SaveMessageAsync(
                    request.CustomerId,
                    conversationId,
                    "assistant",
                    answer,
                    cancellationToken);

                // Step 10: Return answer with Conversation ID
                return new AgentResponse
                {
                    ConversationId = conversationId,
                    Answer = answer
                };
            }

        }
    }
}
