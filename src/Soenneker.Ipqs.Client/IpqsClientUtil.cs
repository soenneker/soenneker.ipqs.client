using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Ipqs.Client.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Ipqs.Client;

/// <inheritdoc cref="IIpqsClientUtil" />
public sealed class IpqsClientUtil : IIpqsClientUtil
{
    private readonly IHttpClientCache _httpClientCache;
    private static readonly string _prefix = nameof(IpqsClientUtil) + ":" + System.Security.Cryptography.RandomNumberGenerator.GetHexString(16, lowercase: true);
    private static long _nextId;
    private readonly string _clientId = string.Create(_prefix.Length + 16, Interlocked.Increment(ref _nextId), static (buffer, id) =>
    {
        _prefix.AsSpan().CopyTo(buffer);
        id.TryFormat(buffer[_prefix.Length..], out _, "x16");
    });

    public IpqsClientUtil(IHttpClientCache httpClientCache)
    {
        _httpClientCache = httpClientCache;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(_clientId, cancellationToken: cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(_clientId);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(_clientId);
    }
}
