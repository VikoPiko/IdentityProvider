using K2.Application;
using K2.Cryptography;
using K2.Domain.OIDC;
using K2.Endpoints;
using K2.Infrastructure;
using K2.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("all", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// -- Dependency Injection --
builder.Services.AddHealthChecks();

builder.Services.AddApplicationLayer();
builder.Services.AddPersistenceLayer(builder.Configuration);
builder.Services.AddCryptographyLayer();
builder.Services.AddInfrastructureLayer();

builder.Services.AddSingleton<AuthorizationCodeStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("all");

app.MapControllers();

app.MapHealthChecks("/health");

app.MapJwksEndpoint();
app.MapOidcDiscoveryEndpoint();

app.Run();
