using dotnetService.Infrastructure.Postgres;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddHealthChecks();

builder.Services.AddScoped<AppDbContext>(_ =>
       new AppDbContext(builder.Configuration.GetConnectionString("Department_service_db")!)); 

var app = builder.Build();


app.MapGet("/", () => "Hello World!");

app.MapControllers();

app.MapHealthChecks("/health");

if (!app.Environment.IsProduction())
{
    app.MapOpenApi();              // /openapi/v1.json
    app.MapScalarApiReference();   // /scalar/v1
}

await app.RunAsync();
