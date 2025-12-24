using ProductManagement.Core.Interfaces;
using StackExchange.Redis;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductManagement.Infrastructure.Caching
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDatabase _database;
        private readonly string _prefix = string.Empty;

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
            // Try to derive instance name from multiplexer configuration if available
            try
            {
                var cfg = redis.Configuration;
                // Not all configs contain an instance name; keep empty if absent
                // Allow external callers to include prefix in keys if needed
            }
            catch { }
        }

        public async Task<T> GetAsync<T>(string key)
        {
            var value = await _database.StringGetAsync(_prefix + key);
            if (value.IsNullOrEmpty)
                return default;

            return JsonSerializer.Deserialize<T>(value);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan expiration)
        {
            var serialized = JsonSerializer.Serialize(value);
            await _database.StringSetAsync(_prefix + key, serialized, expiration);
        }

        public async Task RemoveAsync(string key)
        {
            await _database.KeyDeleteAsync(_prefix + key);
        }
    }
}
