using Aegis.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using System.Text.Json;

namespace Aegis.Infrastructure.Services;

public class RedisJobQueue : IJobQueue
{
    private readonly IConnectionMultiplexer _redis;

    public RedisJobQueue(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task EnqueueAsync<T>(string queueName, T payload)
    {
        var db = _redis.GetDatabase();
        var json = JsonSerializer.Serialize(payload);
        await db.ListRightPushAsync(queueName, json);
    }

    public async Task<T?> DequeueAsync<T>(string queueName)
    {
        var db = _redis.GetDatabase();
        var value = await db.ListLeftPopAsync(queueName);
        
        if (value.IsNullOrEmpty) return default;
        
        return JsonSerializer.Deserialize<T>(value!);
    }
}
