
using Application.Interfaces;
using Application.Services;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Application.Services;
using Microsoft.Extensions.DependencyInjection;
namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Business Services - Scoped
            services.AddScoped<GPSDeviceService>();
            services.AddScoped<VehicleService>();
            services.AddScoped<CustomerService>();           

            // Knowledge ingestion
            services.AddScoped<IKnowledgeIngestionService, KnowledgeIngestionService>();
            //SignalR
            services.AddTransient<McpConnectionTest>();
            services.AddSignalR();
            services.AddScoped<IAuthService, AuthService>();
            //vehicle crud
            services.AddScoped<VehicleService>();
           
            return services;
        }
    }
}
