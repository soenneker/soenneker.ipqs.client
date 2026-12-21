using System;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Utils.HttpClientCache;

namespace Soenneker.Ipqs.Client.Tests;

public sealed class ClientIsolationTests
{
    [Test]
    public async Task Clients_are_reused_only_within_the_same_provider(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();

        await using var first = new IpqsClientUtil(cache);
        await using var second = new IpqsClientUtil(cache);
        var client = await first.Get(cancellationToken: cancellationToken);
        if (client != await first.Get(cancellationToken: cancellationToken) || client == await second.Get(cancellationToken: cancellationToken))
            throw new InvalidOperationException("Unexpected cache sharing.");
    }
}
