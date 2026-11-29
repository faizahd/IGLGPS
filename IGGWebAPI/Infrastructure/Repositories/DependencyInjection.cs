using Application.Interfaces;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Infrastructure.Data;
using IGGWebAPI.Infrastructure.Repositories;
using Infrastructure.AI;
using Infrastructure.AI.Infrastructure.AI;
using Infrastructure.RAG;
using Infrastructure.Repositories.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure.Repositories
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IVehicleAnalyticsService, VehicleAnalyticsService>();
            // GPS Documentation RAG
            services.AddScoped<IGpsDocumentationService, GpsDocumentationService>();

            // Database
            services.AddSingleton<DapperContext>();

            // Repositories
            services.AddScoped<IGPSDeviceRepository,GPSDeviceRepository>();
            services.AddScoped<IVehicleRepository,VehicleRepository>();
            //Chat service
            services.AddHttpClient<IChatService,GroqChatService>(client =>{client.Timeout = TimeSpan.FromSeconds(120);});
            //Refershed Token
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            //MCP Tool Registered
            // services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly(typeof(VehicleTools).Assembly);
            //AgentIntentDetector
            services.AddScoped<IAgentIntentDetector,AgentIntentDetector>();
            services.AddScoped<IAgentMemoryService, AgentMemoryService>();
            services.AddScoped<IAgentOrchestrator, AgentOrchestrator>();

            return services;
        }
    }
}
