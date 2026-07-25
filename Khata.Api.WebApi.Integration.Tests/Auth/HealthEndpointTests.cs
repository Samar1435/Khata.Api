using System.Net;
using FluentAssertions;
using Khata.Api.WebApi.Integration.Tests.Fixtures;

namespace Khata.Api.WebApi.Integration.Tests.Auth;

public class HealthEndpointTests : IClassFixture<KhataWebApplicationFactory>
{
    private readonly KhataWebApplicationFactory _factory;

    public HealthEndpointTests(KhataWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
