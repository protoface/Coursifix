using System.Net;
using System.Net.Http.Headers;
using Courser.Common.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Courser.Common.Services.Caching;

internal sealed partial class CachingHandler(IMemoryCache cache, ILogger<CachingHandler> logger, GeneralConfig config) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        HttpResponseMessage res;
        if (request.Method == HttpMethod.Get && cache.TryGetValue<CacheEntry>(request.RequestUri!, out var cacheEntry) && cacheEntry != null)
        {
            LogUsingCachedResponse(request.RequestUri);
            res = new(cacheEntry.StatusCode) { Content = cacheEntry };
        }
        else
        {
            res = await base.SendAsync(request, cancellationToken);

            if (request.Method == HttpMethod.Get)
            {
                res.EnsureSuccessStatusCode();
                cacheEntry = new(res.StatusCode, await res.Content.ReadAsByteArrayAsync(cancellationToken), res.Content.Headers);
                cache.Set(request.RequestUri!, cacheEntry, DateTimeOffset.Now.Add(config.DataCacheTimeout));
                LogCachingResponse(request.RequestUri, config.DataCacheTimeout);
            }
            else if (request.Method == HttpMethod.Post || request.Method == HttpMethod.Put || request.Method == HttpMethod.Delete ||
                     request.Method == HttpMethod.Patch)
            {
                cache.Remove(request.RequestUri!);
                LogInvalidatingCacheForRequest(request.RequestUri, request.Method);
            }
            else
            {
                LogSkippingCacheForRequestMethod(request.Method);
            }
        }

        return res;
    }


    private sealed record CacheEntry(HttpStatusCode StatusCode, ReadOnlyMemory<byte> Content, HttpContentHeaders Headers)
    {

        public static implicit operator HttpContent(CacheEntry entry)
        {
            var content = new StreamContent(
#if NET11_0_OR_GREATER
                new ReadOnlyMemoryStream(entry.Content)
#else
                new MemoryStream(entry.Content.ToArray())
#endif
            );

            foreach (var httpContentHeader in entry.Headers)
            {
                content.Headers.TryAddWithoutValidation(httpContentHeader.Key, httpContentHeader.Value);
            }
            
            return content;
        }
    }


    [LoggerMessage(Level = LogLevel.Information, Message = "Getting response from cache for {RequestUri}")]
    private partial void LogUsingCachedResponse(Uri? requestUri);

    [LoggerMessage(Level = LogLevel.Information, Message = "Adding response for {RequestUri} to cache for {DataCacheTimeout}")]
    private partial void LogCachingResponse(Uri? requestUri, TimeSpan dataCacheTimeout);

    [LoggerMessage(Level = LogLevel.Information, Message = "Invalidating cache for {RequestUri}, method {RequestMethod}")]
    private partial void LogInvalidatingCacheForRequest(Uri? requestUri, HttpMethod requestMethod);

    [LoggerMessage(Level = LogLevel.Information, Message = "Skipping cache for {RequestMethod} method")]
    private partial void LogSkippingCacheForRequestMethod(HttpMethod requestMethod);
}