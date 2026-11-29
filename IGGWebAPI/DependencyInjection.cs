using Application.Interfaces;
using Application.Services;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
using IGGWebAPI.ExceptionHandling;
using IGGWebAPI.Infrastructure.Repositories;
using IGGWebAPI.Infrastructure.Services;
using IGGWebAPI.SignalR.Services;
using Infrastructure.AIEmbedding;
using Infrastructure.LLM;
using Infrastructure.RAG;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;

namespace IGGWebAPI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
        { 
            // Register the global exception handler.
            services.AddExceptionHandler<GlobalExceptionHandler>();
            // Register the standard problem-details service.
            services.AddProblemDetails();
            services.AddControllers();
            services.AddOpenApi();
            services.AddSwaggerGen();
            
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
            services.AddScoped<IPdfOcrService, TesseractPdfOcrService>();
            services.AddScoped<IVehicleAnalyticsService, VehicleAnalyticsService>();
            services.AddScoped<IDocumentTextExtractor, DocumentTextExtractor>();
            services.AddHttpClient<IEmbeddingService, EmbeddingService>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:11434");
                client.Timeout = TimeSpan.FromSeconds(120);
            });
            // Knowledge ingestion
            services.AddScoped<IKnowledgeIngestionService,KnowledgeIngestionService>();
            // Knowledge repository
            services.AddScoped<IKnowledgeRepository,KnowledgeRepository>();
            // GPS documentation RAG service
             services.AddScoped<IGpsDocumentationService,GpsDocumentationService>();
            
            // Chat orchestrator
            services.AddScoped<IChatService, ChatService>();
           
           
            services.AddScoped<IVehicleRepository, VehicleRepository>();
            services.AddScoped<IVehicleDashboardRepository, VehicleDashboardRepository>();

            services.AddScoped<IVehicleDashboardService, VehicleDashboardService>();

            // Customer
            services.AddScoped<ICreateWithUserAsync, CustomerRepository>();
            services.AddScoped<CustomerService>();
            //signalR
            services.AddScoped<IRealtimeNotificationService, SignalRNotificationService>();

            // JWT Secret
            var jwtSecret = configuration["Jwt:Secret"]
                ?? throw new InvalidOperationException(
                    "JWT secret is not configured.");
            // JWT Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Jwt:Issuer"],

                        ValidateAudience = true,
                        ValidAudience = configuration["Jwt:Audience"],

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSecret)),

                        ValidateLifetime = true
                    };

                // SignalR JWT authentication
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken =
                            context.Request.Query["access_token"];

                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/vehicleHub"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AngularPolicy", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });


            services.AddRateLimiter(options =>
            {
                options.AddPolicy("LoginPolicy", context =>
                {
                    var identifier = context.Request.Headers["X-Login-Identifier"]
                        .ToString()
                        .Trim()
                        .ToLowerInvariant();

                    if (string.IsNullOrWhiteSpace(identifier))
                        identifier = context.Connection.RemoteIpAddress?.ToString()
                            ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        identifier,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        });
                });
            });
            return services;
        }
    }
}
