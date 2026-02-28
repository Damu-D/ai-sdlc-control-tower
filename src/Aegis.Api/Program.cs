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
builder.Services.AddSingleton<IHelper, Helper>();
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.AddScoped<IJobQueue, RedisJobQueue>();
builder.Services.AddScoped<WebhookUseCase>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// V1: Real-time updates
builder.Services.AddSignalR();
// V1: Reliability
builder.Services.AddHostedService<Aegis.Api.Services.OutboxDispatcher>();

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
// V1: Secure Webhook endpoint handled by Controller now
app.MapControllers(); 
app.MapHub<Aegis.Api.Hubs.AegisHub>("/hubs/aegis");

app.MapGet("/health", () => "Aegis API Running");

app.Run();
