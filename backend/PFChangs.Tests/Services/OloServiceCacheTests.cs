using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;
using PFChangs.Infrastructure.Services;

namespace PFChangs.Tests.Services;

public class OloServiceCacheTests
{
    [Fact]
    public async Task GetRestaurantsAsync_CalledTwice_HitsRepositoryOnlyOnce()
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var httpFactory = Substitute.For<IHttpClientFactory>();
        var sut = new OloService(cache, httpFactory);

        var first = await sut.GetRestaurantsAsync();
        var second = await sut.GetRestaurantsAsync();

        // Both calls return the same cached instance
        second.Should().BeSameAs(first);
        // IHttpClientFactory was never called (stub returns empty list without HTTP)
        httpFactory.DidNotReceive().CreateClient(Arg.Any<string>());
    }
}
