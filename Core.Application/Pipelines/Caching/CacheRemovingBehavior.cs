using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text;
using System.Text.Json;

namespace Core.Application.Pipelines.Caching;

public class CacheRemovingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, ICacheRemoverRequest
{
    private readonly IDistributedCache _distributedCache;

    public CacheRemovingBehavior(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request.BypassCache)
            return await next();

        TResponse response = await next();

        if (!string.IsNullOrWhiteSpace(request.CacheGroupKey))
        {
            byte[]? cachedGroup = await _distributedCache.GetAsync(request.CacheGroupKey, cancellationToken);
            if (cachedGroup != null)
            {
                HashSet<string> keysInGroup = JsonSerializer.Deserialize<HashSet<string>>(Encoding.UTF8.GetString(cachedGroup))!;
                foreach (string key in keysInGroup)
                    await _distributedCache.RemoveAsync(key, cancellationToken);
            }
            await _distributedCache.RemoveAsync(request.CacheGroupKey, cancellationToken);
            await _distributedCache.RemoveAsync($"{request.CacheGroupKey}SlidingExpiration",cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(request.CacheKey))
            await _distributedCache.RemoveAsync(request.CacheKey,cancellationToken);

        return response;
    }
}
