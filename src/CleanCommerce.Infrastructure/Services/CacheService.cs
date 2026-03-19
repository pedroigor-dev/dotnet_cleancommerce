using System.Text.Json;
using CleanCommerce.Domain.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace CleanCommerce.Infrastructure.Services;

public class CacheService(IDistributedCache cache, IConnectionMultiplexer redis) : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var data = await cache.GetStringAsync(key, cancellationToken);
            return data is null ? default : JsonSerializer.Deserialize<T>(data, JsonOptions);
        }
        catch (RedisConnectionException)
        {
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiry ?? TimeSpan.FromMinutes(10)
            };

            var data = JsonSerializer.Serialize(value, JsonOptions);
            await cache.SetStringAsync(key, data, options, cancellationToken);
        }
        catch (RedisConnectionException) { }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await cache.RemoveAsync(key, cancellationToken);
        }
        catch (RedisConnectionException) { }
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!redis.IsConnected) return;

            var server = redis.GetServer(redis.GetEndPoints().First());
            var db = redis.GetDatabase();
            var keys = server.Keys(pattern: $"{prefix}*").ToArray();

            if (keys.Length > 0)
                await db.KeyDeleteAsync(keys);
        }
        catch (RedisConnectionException) { }
    }
}
