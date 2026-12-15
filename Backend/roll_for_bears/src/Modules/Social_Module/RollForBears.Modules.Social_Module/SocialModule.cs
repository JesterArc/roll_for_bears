using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RollForBears.Modules.Social_Module.Contracts.Api;
using RollForBears.Modules.Social_Module.Database;
using RollForBears.Modules.Social_Module.Services;

namespace RollForBears.Modules.Social_Module;

public static class SocialModule
{
    public static IServiceCollection AddSocialModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["DB_CONNECTION_STRING"] ?? throw new InvalidOperationException(
            "DB_CONNECTION_STRING is not configured.");
        
        services.AddScoped<IPlayerReviewsApi, PlayerReviewsService>();
        services.AddScoped<ISessionReviewsApi, SessionReviewsService>();

        services.AddDbContext<ReviewsDbContext>(options => options.UseNpgsql(connectionString));
        
        try
        {
            var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                            ?? throw new InvalidOperationException("JWT_ISSUER is not defined");
        
            var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                              ?? throw new InvalidOperationException("JWT_AUDIENCE is not defined");
        
            var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
                            ?? throw new InvalidOperationException("JWT_SECRET is not defined");
        
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer("reviewsAuth", options =>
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