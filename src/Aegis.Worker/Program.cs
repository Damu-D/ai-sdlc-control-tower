using Aegis.Application.Common.Interfaces;
using Aegis.Application.Services;
using Aegis.Application.UseCases;
using Aegis.Infrastructure.Persistence;
using Aegis.Infrastructure.Persistence.Repositories;
using Aegis.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = Host.CreateApplicationBuilder(args);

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
// V1: Register robust JobProcessor
builder.Services.AddSingleton<IJobProcessor, LocalJobProcessor>();
builder.Services.AddScoped<IAiService, AiService>();
builder.Services.AddScoped<RiskService>();
builder.Services.AddScoped<PolicyEngineService>();
builder.Services.AddScoped<AnalysisUseCase>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
