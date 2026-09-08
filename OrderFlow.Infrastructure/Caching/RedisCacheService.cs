
using Microsoft.Extensions.Caching.Distributed;
using OrderFlow.Application.Abstractions.Caching;
using System.Text.Json;

namespace OrderFlow.Infrastructure.Caching
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var cacheValue = await _cache.GetStringAsync(key);
            if(string.IsNullOrEmpty(cacheValue))
                return default;
            return JsonSerializer.Deserialize<T>(cacheValue);
        }

        public async Task RemoveAsync(string key)
        {
            await _cache.RemoveAsync(key); 
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan expiration)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            var jsonValue = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(key, jsonValue, options);
        }
    }
}
