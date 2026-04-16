using Microsoft.Extensions.Caching.Memory;
using PFChangs.Core.Services;

namespace PFChangs.Infrastructure.Services;

/// <summary>
/// Stub Olo service. Caches restaurant list for 5 minutes.
/// Full implementation will call the Olo Ordering API via IHttpClientFactory.
/// </summary>
public class OloService : IOloService
{
    private const string CacheKey = "olo:restaurants";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _cache;
    private readonly IHttpClientFactory _httpClientFactory;

    public OloService(IMemoryCache cache, IHttpClientFactory httpClientFactory)
    {
        _cache = cache;
        _httpClientFactory = httpClientFactory;
    }

    public Task<IReadOnlyList<OloRestaurant>> GetRestaurantsAsync()
    {
        if (_cache.TryGetValue(CacheKey, out IReadOnlyList<OloRestaurant>? cached) && cached is not null)
            return Task.FromResult(cached);

        // Stub: return empty list until real Olo integration is built.
        IReadOnlyList<OloRestaurant> restaurants = [];
        _cache.Set(CacheKey, restaurants, CacheDuration);
        return Task.FromResult(restaurants);
    }
}
