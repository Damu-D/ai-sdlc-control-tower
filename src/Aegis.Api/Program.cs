using Aegis.Application.Common.Interfaces;
using Aegis.Application.Services;
using Aegis.Application.UseCases;
using Aegis.Infrastructure.Persistence;
using Aegis.Infrastructure.Persistence.Repositories;
using Aegis.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AegisDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(sp => 
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis") ?? "localhost"));

// Repos
builder.Services.AddScoped<IPrRepository, EfPrRepository>();
builder.Services.AddScoped<IPolicyRepository, EfPolicyRepository>();
builder.Services.AddScoped<IIncidentRepository, EfIncidentRepository>();

// Services
builder.Services.AddScoped<IJobQueue, RedisJobQueue>();
builder.Services.AddScoped<WebhookUseCase>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Migrate on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AegisDbContext>();
    db.Database.EnsureCreated(); // Simplified for MVP
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/webhook/github", async (HttpContext context, WebhookUseCase useCase) =>
{
    using var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();
    // In real app: Verify signature here
    var eventType = context.Request.Headers["X-GitHub-Event"].ToString();
    
    await useCase.HandleAsync(eventType, body);
    return Results.Ok();
})
.WithOpenApi();

app.MapGet("/health", () => "Aegis API Running");

app.Run();
