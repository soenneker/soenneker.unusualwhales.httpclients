using Soenneker.UnusualWhales.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.UnusualWhales.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class UnusualWhalesOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IUnusualWhalesOpenApiHttpClient _httpclient;

    public UnusualWhalesOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IUnusualWhalesOpenApiHttpClient>(true);
    }

    [Test]
    public void Default()
    {

    }
}
