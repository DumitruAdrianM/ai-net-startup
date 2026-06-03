using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace ai_net_startup.Tests;

public class SecureEndpointAuthTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SecureEndpointAuthTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/secure/ping");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
