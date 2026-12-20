using Woodshed.Application.Models.Caching;

namespace Woodshed.Application.Contracts.Caching;

public interface ICacheService
{
    /// <summary>
    /// Returns the cached value; on a miss runs <paramref name="factory"/> (typically the database call)
    /// exactly once, even with concurrent callers, and caches its result. A null result is not cached.
    /// Do not call this from inside a <paramref name="factory"/>.
    /// </summary>
    Task<T?> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T?>> factory,
        CachePolicy? policy = null,
        CancellationToken cancellationToken = default) where T : class;

    /// <summary>Adds or replaces the entry for <paramref name="key"/>.</summary>
    void Set<T>(string key, T value, CachePolicy? policy = null) where T : class;

    /// <summary>Removes a single entry. Does not touch any other entry, even related ones.</summary>
    void Remove(string key);
}
