using TrainingService.Clients;
using TrainingService.Repositories;
using NLog;
using NLog.Web;
using Scalar.AspNetCore;
using TrainingService.Messaging;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("start TraningService");

try {

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ITrainingSessionRepository, TrainingSessionRepository>();
builder.Services.AddScoped<IPersonalTrainingRepository, PersonalTrainingRepository>();
builder.Services.AddScoped<ITrainingDataRepository, TrainingDataRepository>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            document.Info = new()
            {
                Title = "FitLife TrainingService API",
                Version = "1.0.0",
                Description = "API for managing training sessions and training data."
            };

            return Task.CompletedTask;
        });
    });

builder.Services.AddHttpClient<UserServiceClient>(client =>
{
// PORT-nr.tilpasses til UserService
    client.BaseAddress = new Uri("https://localhost:5002/");
});

builder.Logging.ClearProviders();
builder.Host.UseNLog();

builder.Services.AddSingleton<RabbitMqConnection>();
builder.Services.AddHostedService<RabbitMqConsumer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
// 1. Lav OpenAPI endepunkt (defaults to /openapi/v1.json)
    app.MapOpenApi();
// 2. Start Scalar webUI (default: /scalar/v1)
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
