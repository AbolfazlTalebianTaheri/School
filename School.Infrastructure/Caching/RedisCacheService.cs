using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using School.Application.Interfaces;
using StackExchange.Redis;
namespace School.Infrastructure.Caching;
public sealed class RedisCacheService(IDistributedCache distributedCache,ILogger<RedisCacheService> logger) : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions =new(JsonSerializerDefaults.Web);
    public async Task<T?> GetAsync<T>(string key,CancellationToken cancellationToken = default)
    {
        try
        {
            var data = await distributedCache.GetStringAsync(key, cancellationToken);
            if (data is null)
                return default;
            return JsonSerializer.Deserialize<T>(data, JsonOptions);
        }
        catch (RedisException ex)
        {
            logger.LogWarning(ex,"Redis Get failed. Key: {CacheKey}", key);
            return default;
        }
    }
    public async Task SetAsync<T>(string key,T value,TimeSpan expiration,CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        if (expiration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiration));
        var data = JsonSerializer.Serialize(value, JsonOptions);
        try
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };
            await distributedCache.SetStringAsync(key, data, options, cancellationToken);
        }
        catch (RedisException ex)
        {
            logger.LogWarning(ex,"Redis Set failed. Key: {CacheKey}", key);
        }
    }
    public async Task RemoveAsync(string key,CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        try
        {
            await distributedCache.RemoveAsync(
                key, cancellationToken);
        }
        catch (RedisException ex)
        {
            logger.LogWarning(ex,"Redis Remove failed. Key: {CacheKey}", key);
        }
    }
}
