using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace CatalogService.Cache;

/// <summary>
/// Cache wrapper in the VHS (Very Hot Storage) pattern.
/// Wraps IDistributedCache with a generic GetOrSet interface,
/// centralizing the expiration policy and the key prefix.
///
/// Design pattern: Decorator — adds caching behavior
/// without changing the services that consume the data.
/// </summary>
public class VhsCache
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<VhsCache> _logger;

    // Default expiration time: 1 hour
    // Theater coordinates do not change often
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromHours(1);

    private const string KeyPrefix = "vhs:";

    public VhsCache(IDistributedCache cache, ILogger<VhsCache> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Returns the cached value if it exists (HIT).
    /// Otherwise, runs the factory, stores and returns the result (MISS).
    /// </summary>
    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T?>> factory, TimeSpan? expiration = null)
    {
        var fullKey = $"{KeyPrefix}{key}";

        var cachedBytes = await _cache.GetAsync(fullKey);
        if (cachedBytes != null)
        {
            _logger.LogInformation("[VhsCache] HIT for key: {Key}", fullKey);
            return JsonSerializer.Deserialize<T>(cachedBytes);
        }

        _logger.LogInformation("[VhsCache] MISS for key: {Key} — calling factory", fullKey);
        var value = await factory();

        if (value != null)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? DefaultExpiration,
            };
            await _cache.SetAsync(fullKey, JsonSerializer.SerializeToUtf8Bytes(value), options);
        }

        return value;
    }

    /// <summary>
    /// Remove uma entrada do cache manualmente.
    /// Useful to invalidate coordinates after a data update.
    /// </summary>
    public void Invalidate(string key)
    {
        var fullKey = $"{KeyPrefix}{key}";
        _cache.Remove(fullKey);
        _logger.LogInformation("[VhsCache] Key invalidated: {Key}", fullKey);
    }
}
