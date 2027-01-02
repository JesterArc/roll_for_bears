using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RollForBears.Modules.Notifications.Contracts.Api;
using RollForBears.Modules.Notifications.Database;
using RollForBears.Modules.Notifications.Services;
using RollForBears.Modules.Shared_Kernel.Events;

namespace RollForBears.Modules.Notifications;

public static class NotificationsModule
{
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["DB_CONNECTION_STRING"] ?? throw new InvalidOperationException(
            "DB_CONNECTION_STRING is not configured.");

        services.AddDbContext<NotificationsDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<INotificationApi, NotificationsService>();
        services.AddScoped<INotificationHandler<UserRegistered>, UserRegisteredHandler>();
        services.AddScoped<INotificationHandler<FriendRequestSent>, FriendRequestSentHandler>();

        try
        {
            var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                            ?? throw new InvalidOperationException("JWT_ISSUER is not defined");

            var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                              ?? throw new InvalidOperationException("JWT_AUDIENCE is not defined");

            var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
                            ?? throw new InvalidOperationException("JWT_SECRET is not defined");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer("notificationAuth", options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtIssuer,

                        ValidateAudience = true,
                        ValidAudience = jwtAudience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Convert.FromBase64String(jwtSecret)
                        ),

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
        }

        services.AddAuthorization();

        return services;
    }
}