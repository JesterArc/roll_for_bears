using DotNetEnv;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using roll_for_bears.Database;
using RollForBears.Api;
using RollForBears.Api.MainModules.LoginModule.Services;
using RollForBears.Modules.Notifications;
using RollForBears.Modules.Sessions;
using RollForBears.Modules.Users;
using RollForBears.Modules.RpgContent;
using RollForBears.Modules.Social_Module;
using RollForBears.Modules.Shared_Kernel;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddApplicationPart(typeof(UsersModule).Assembly)
    .AddApplicationPart(typeof(SessionsModule).Assembly);

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddSessionsModule(builder.Configuration);
builder.Services.AddRpgContentModule(builder.Configuration);
builder.Services.AddSocialModule(builder.Configuration);
builder.Services.AddNotificationsModule(builder.Configuration);

builder.Services.AddScoped<IUserValidateService, UserValidateService>();


builder.Services.AddDbContext<RollForBearsContext>(options =>
    options.UseNpgsql(
        Environment.GetEnvironmentVariable("DB_CONNECTION_STRING"))
    );

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy.WithOrigins("http://localhost:4200");
        policy.AllowAnyHeader();
        policy.AllowAnyMethod();
        policy.AllowCredentials();
    });
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problemDetails = new ValidationProblemDetails
        {
            Title = "Invalid input",
            Status = StatusCodes.Status400BadRequest,
            Detail = "One or more validation errors occurred."
        };

        foreach (var entry in context.ModelState)
        {
            if (entry.Value.Errors.Count > 0)
            {
                problemDetails.Errors.Add(entry.Key, entry.Value.Errors.Select(e => e.ErrorMessage).ToArray());
            }
        }

        return new BadRequestObjectResult(problemDetails);
    };
});
builder.Services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddSingleton<InMemoryMessageQueue>();
builder.Services.AddSingleton<IEventBus, EventBus>();
builder.Services.AddHostedService<EventProcessorJob>();

var app = builder.Build();

app.UseCors("Angular");

app.UseMiddleware<ExceptionHandlerMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();