using Microsoft.Extensions.Caching.Distributed;
using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;

namespace DatabaseApi.Cache;

/// <summary>
/// Cache de leitura do catálogo, no mesmo padrão do <c>VhsCache</c> do catalog-service.
/// Envolve <see cref="IDistributedCache"/> com uma interface GetOrSet genérica,
/// centralizando a política de expiração e o prefixo de chave.
///
/// Padrão de projeto: Decorator — adiciona cache sem alterar o ShowRepository.
/// </summary>
public sealed class CatalogCache
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<CatalogCache> _logger;

    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromSeconds(60);

    // IDs inexistentes são cacheados por um tempo curto para evitar que o banco
    // seja consultado repetidamente para chaves que nunca vão existir.
    private static readonly TimeSpan NegativeExpiration = TimeSpan.FromSeconds(10);

    private const string KeyPrefix = "catalog:";
    private const string NullSentinel = "__null__";

    // Um semáforo por chave serializa escritas concorrentes para a mesma entrada:
    // evita cache stampede onde 50 VUs chegam simultaneamente na chave fria,
    // todos recebem MISS e todos consultam o banco em paralelo.
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> _keyLocks = new();

    public CatalogCache(IDistributedCache cache, ILogger<CatalogCache> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Retorna o valor em cache (HIT) ou executa <paramref name="factory"/> uma única vez
    /// para chaves frias (MISS), mesmo sob requisições concorrentes.
    /// </summary>
    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T?>> factory, TimeSpan? expiration = null)
    {
        var fullKey = $"{KeyPrefix}{key}";

        // Caminho rápido: sem lock em cache hit.
        var cachedBytes = await _cache.GetAsync(fullKey);
        if (cachedBytes is not null)
        {
            _logger.LogDebug("[CatalogCache] HIT {Key}", fullKey);
            if (Encoding.UTF8.GetString(cachedBytes) == NullSentinel) return default;
            return JsonSerializer.Deserialize<T>(cachedBytes);
        }

        // MISS — serializar via semáforo por chave para evitar stampede.
        var sem = _keyLocks.GetOrAdd(fullKey, _ => new SemaphoreSlim(1, 1));
        await sem.WaitAsync();
        try
        {
            // Segundo check após adquirir o lock: outro waiter pode ter populado o cache.
            cachedBytes = await _cache.GetAsync(fullKey);
            if (cachedBytes is not null)
            {
                _logger.LogDebug("[CatalogCache] HIT (post-lock) {Key}", fullKey);
                if (Encoding.UTF8.GetString(cachedBytes) == NullSentinel) return default;
                return JsonSerializer.Deserialize<T>(cachedBytes);
            }

            _logger.LogDebug("[CatalogCache] MISS {Key}", fullKey);
            var value = await factory();

            if (value is not null)
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? DefaultExpiration,
                };
                await _cache.SetAsync(fullKey, JsonSerializer.SerializeToUtf8Bytes(value), options);
            }
            else
            {
                // Cache negativo de curta duração evita queries repetidas para IDs inexistentes
                // (ex.: IDs históricos de recomendações que saíram do catálogo ativo).
                var nullOptions = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = NegativeExpiration,
                };
                await _cache.SetAsync(fullKey, Encoding.UTF8.GetBytes(NullSentinel), nullOptions);
            }

            return value;
        }
        finally
        {
            sem.Release();
        }
    }
}
