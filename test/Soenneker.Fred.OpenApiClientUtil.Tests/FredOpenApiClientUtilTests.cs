using Soenneker.Fred.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;
using System.Threading.Tasks;

namespace Soenneker.Fred.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FredOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IFredOpenApiClientUtil _client;

    public FredOpenApiClientUtilTests(Host host) : base(host)
    {
        _client = Resolve<IFredOpenApiClientUtil>(true);
    }

    [Test]
    public async Task ReusesTheClientWithinTheScope()
    {
        var first = await _client.Get();
        var second = await _client.Get();
        await Assert.That(ReferenceEquals(first, second)).IsTrue();
    }
}


