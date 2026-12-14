using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using School.Application.Interfaces;

namespace School.Infrastructure.Caching;

public sealed class RedisCacheService(IDistributedCache distributedCache) : ICacheService
{
    private readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var data = await distributedCache.GetStringAsync(key, cancellationToken);
        if(data is null)
            return default;
        return JsonSerializer.Deserialize<T>(data, JsonOptions);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await distributedCache.RemoveAsync(key,cancellationToken);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default)
    {
        var data = JsonSerializer.Serialize(value, JsonOptions);
        var option = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration
        };
        await distributedCache.SetStringAsync(key,data,option,cancellationToken);
    }
}