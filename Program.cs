using TrainingService.Clients;
using TrainingService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ITrainingRepository, TrainingRepositoryMock>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<UserServiceClient>(client =>
{
// PORT-nr. herunder skal tilpasses jeres eget UserService (se launchSettings
    client.BaseAddress = new Uri("https://localhost:5002/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
