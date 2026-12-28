using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;


namespace _4EPlatForm.Infrastrucure.Casching
{
 
    public class RedisCacheService: ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<T?> GetAsync<T>(
            string key,
            CancellationToken cancellationToken = default)
        {
            var data = await _cache.GetStringAsync(
                key, cancellationToken);

            if (data is null)
                return default;

            return JsonSerializer.Deserialize<T>(data);
        }

        public async Task SetAsync<T>(
            string key,
            T value,
            TimeSpan expiration,
            CancellationToken cancellationToken = default)
        {
            var data = JsonSerializer.Serialize(value);

            await _cache.SetStringAsync(
                key,
                data,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                },
                cancellationToken);
        }

        public async Task RemoveAsync(
            string key,
            CancellationToken cancellationToken = default)
        {
            await _cache.RemoveAsync(key, cancellationToken);
        }
    }
}
