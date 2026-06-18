using K2.Application;
using K2.Cryptography;
using K2.Endpoints;
using K2.Infrastructure;
using K2.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// -- Dependency Injection --
builder.Services.AddHealthChecks();

builder.Services.AddApplicationLayer();
builder.Services.AddPersistenceLayer();
builder.Services.AddCryptographyLayer();
builder.Services.AddInfrastructureLayer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

app.MapJwksEndpoint();
app.MapOidcDiscoveryEndpoint();

app.Run();
