using Core.CrossCuttingConcerns.Caching.Redis;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Text;

namespace Core.CrossCuttingConcerns.Caching.Adapters
{
    public class RedisCacheAdapter : IDistributedCache
    {
        private readonly RedisService _redisService;
        private readonly IDatabase _db;
        public RedisCacheAdapter(RedisService redisService)
        {
            _redisService = redisService;
            _db = _redisService.GetDb();
        }

        public byte[]? Get(string key)
        {
            var value = _db.StringGet(key);
            return value.HasValue ? Encoding.UTF8.GetBytes(value) : null;
        }

        public async Task<byte[]?> GetAsync(string key, CancellationToken token = default)
        {
            var value = await _db.StringGetAsync(key);
            return value.HasValue ? Encoding.UTF8.GetBytes(value) : null;
        }

        public void Refresh(string key)
        {
            // Redis'te "refresh" diye bir mekanizma yok.
            // Ama sliding expiration'ı yeniden başlatmak istersen, TTL'i uzatabilirsin.
            _db.KeyExpire(key, TimeSpan.FromMinutes(30));
        }

        public Task RefreshAsync(string key, CancellationToken token = default)
        {
            _db.KeyExpireAsync(key, TimeSpan.FromMinutes(30));
            return Task.CompletedTask;
        }

        public void Remove(string key)
        {
            _db.KeyDelete(key);
        }

        public async Task RemoveAsync(string key, CancellationToken token = default)
        {
            await _db.KeyDeleteAsync(key);
        }

        public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
        {
            TimeSpan? expiration = options.AbsoluteExpirationRelativeToNow ?? options.SlidingExpiration;
            _db.StringSet(key, Encoding.UTF8.GetString(value), expiration);
        }

        public async Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default)
        {
            TimeSpan? expiration = options.AbsoluteExpirationRelativeToNow ?? options.SlidingExpiration;
            await _db.StringSetAsync(key, Encoding.UTF8.GetString(value), expiration);
        }
    }
}
