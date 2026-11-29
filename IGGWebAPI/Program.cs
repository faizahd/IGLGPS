using Application;
using Application.Interfaces;
using IGGWebAPI;
using IGGWebAPI.SignalR.Hubs;
using Infrastructure.LLM;
using Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);
// Dependency registrations
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPresentation(builder.Configuration);

//LLM Services Registered
var aiProvider = builder.Configuration["AI:Provider"];

switch (aiProvider?.ToLowerInvariant())
{
    case "groq":
        builder.Services.AddHttpClient<
            ILLMProvider, GroqProvider>();
        break;

    case "openai":
        builder.Services.AddHttpClient<
            ILLMProvider, OpenAIProvider>();
        break;

    case "claud":
        builder.Services.AddHttpClient<
            ILLMProvider, ClaudeProvider>();
        break;

    default:
        throw new InvalidOperationException(
            $"Unsupported AI provider: {aiProvider}");

}
//MCP Tool Registered
builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly(typeof(VehicleTools).Assembly);

var app = builder.Build();

// Global exception handling
app.UseExceptionHandler();
// HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
// Routing
app.UseRouting();
// CORS
app.UseCors("AngularPolicy");
app.UseRateLimiter();
// Authentication
app.UseAuthentication();
// Authorization
app.UseAuthorization();
// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi("/openapi/{documentName}.json");
    app.MapOpenApi("/openapi/{documentName}.yaml");
}
// API controllers
app.MapControllers();
// MCP
app.MapMcp("/mcp");
// SignalR
app.MapHub<VehicleHub>("/vehicleHub");
app.Run();
