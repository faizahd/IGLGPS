using Application.Interfaces;
using Application.Services;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Application.Services;
using IGGWebAPI.Domain.Entities;
using IGGWebAPI.ExceptionHandling;
using IGGWebAPI.Infrastructure.Data;
using IGGWebAPI.Infrastructure.Repositories;
using IGGWebAPI.Infrastructure.Services;
using IGGWebAPI.SignalR.Hubs;
using IGGWebAPI.SignalR.Services;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add DbContext with connection string from config
builder.Services.AddSingleton<IGGWebAPI.Infrastructure.Data.DapperContext>();
builder.Services.AddScoped<GPSDeviceService>();
builder.Services.AddScoped<IGPSDeviceRepository, GPSDeviceRepository>();
builder.Services.AddHttpClient<IChatService, Infrastructure.Repositories.OpenAIChatService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(120);
    });
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddTransient<McpConnectionTest>();
builder.Services.AddSignalR();

builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly();
// Register the global exception handler.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
// Register the standard problem-details service.
builder.Services.AddProblemDetails();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
//authentication configuration
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IPasswordHasher<AppUser>,PasswordHasher<AppUser>>();
//vehicle crud
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
//Dashboard
builder.Services.AddScoped<
    IVehicleDashboardRepository,
    VehicleDashboardRepository>();

builder.Services.AddScoped<
    IVehicleDashboardService,
    VehicleDashboardService>();

// Customer
builder.Services.AddScoped<ICreateWithUserAsync, CustomerRepository>();
builder.Services.AddScoped<CustomerService>();

//signalR

builder.Services.AddScoped<
    IRealtimeNotificationService,
    SignalRNotificationService>();

// Keep your existing service registrations above.

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException(
        "JWT secret is not configured.");

builder.Services
    .AddAuthentication(options =>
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
                ValidIssuer = builder.Configuration["Jwt:Issuer"],

                ValidateAudience = true,
                ValidAudience = builder.Configuration["Jwt:Audience"],

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSecret)),

                ValidateLifetime = true
            };

        // IMPORTANT: SignalR JWT authentication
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

builder.Services.AddCors(options =>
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


builder.Services.AddRateLimiter(options =>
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
var app = builder.Build();

// Global exception handling
app.UseExceptionHandler();

// HTTPS
app.UseHttpsRedirection();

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
    app.MapOpenApi();
}
// API controllers
app.MapControllers();
// MCP
app.MapMcp("/mcp");
// SignalR
app.MapHub<VehicleHub>("/vehicleHub");
app.Run();
