using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Clients;
using TrainingService.Repositories;
using NLog;
using NLog.Web;
using Scalar.AspNetCore;
using TrainingService.Messaging;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Info("start TraningService");

try {

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter()
            );
        });


builder.Services.AddScoped<ITrainingSessionRepository, TrainingSessionRepository>();
builder.Services.AddScoped<IPersonalTrainingRepository, PersonalTrainingRepository>();
builder.Services.AddScoped<ITrainingDataRepository, TrainingDataRepository>();

string mySecret = builder.Configuration["Secret"] ?? "none";
string myIssuer = builder.Configuration["Issuer"] ?? "none";
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = myIssuer,
            ValidAudience = "http://localhost",
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(mySecret))
        };
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["UserService:BaseUrl"]!);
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

app.UseAuthentication();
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
