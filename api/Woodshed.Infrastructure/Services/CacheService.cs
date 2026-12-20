using Microsoft.Extensions.Caching.Memory;
using Woodshed.Application.Contracts.Caching;
using Woodshed.Application.Models.Caching;

namespace Woodshed.Infrastructure.Services;

// Singleton: it owns the locks, so it must outlive a request.
public sealed class CacheService(IMemoryCache memoryCache) : ICacheService
{
    private static readonly CachePolicy DefaultPolicy = new(
        Sliding: TimeSpan.FromMinutes(10),
        Absolute: TimeSpan.FromHours(5));

    // GetOrCreate is not atomic: two requests that miss at the same time would both hit the database.
    // A lock per key stripe makes the second one wait and then find the value the first one cached.
    // Fixed size on purpose: it stays bounded no matter how many distinct keys show up.
    private readonly SemaphoreSlim[] _locks = [.. Enumerable
        .Range(0, 32)
        .Select(_ => new SemaphoreSlim(1, 1))];

    public async Task<T?> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T?>> factory,
        CachePolicy? policy = null,
        CancellationToken cancellationToken = default) where T : class
    {
        if (memoryCache.TryGetValue(key, out T? cached))
        {
            return cached;
        }

        var gate = _locks[(uint)key.GetHashCode() % (uint)_locks.Length];
        await gate.WaitAsync(cancellationToken);

        try
        {
            if (memoryCache.TryGetValue(key, out cached))
            {
                return cached;
            }

            var value = await factory(cancellationToken);

            if (value is not null)
            {
                Set(key, value, policy);
            }

            return value;
        }
        finally
        {
            gate.Release();
        }
    }

    public void Set<T>(string key, T value, CachePolicy? policy = null) where T : class
    {
        policy ??= DefaultPolicy;

        var options = new MemoryCacheEntryOptions();

        if (policy.Sliding is { } sliding)
        {
            options.SetSlidingExpiration(sliding);
        }

        if (policy.Absolute is { } absolute)
        {
            options.SetAbsoluteExpiration(absolute);
        }

        memoryCache.Set(key, value, options);
    }

    public void Remove(string key) => memoryCache.Remove(key);
}
