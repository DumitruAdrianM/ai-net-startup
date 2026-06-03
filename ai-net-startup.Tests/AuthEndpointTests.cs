using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ai_net_startup.Tests;

public class AuthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AuthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private record LoginRequest(string Username, string Password);
    private record LoginResponse(string Token, string TokenType, DateTimeOffset ExpiresAt);
    private record ErrorResponse(string Error);

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsJwt()
    {
        var client = _factory.CreateClient();

        var req = new LoginRequest("alice", "Password123!");
        var response = await client.PostAsJsonAsync("/api/login", req);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload!.Token));
        Assert.Equal("Bearer", payload.TokenType);

        // Token has 3 dot-separated segments
        var parts = payload.Token.Split('.');
        Assert.Equal(3, parts.Length);

        // Decode payload and assert subject and standard fields
        var json = DecodeBase64UrlToString(parts[1]);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        Assert.Equal("alice", root.GetProperty("sub").GetString());
        Assert.Equal("ai-net-startup", root.GetProperty("iss").GetString());
        Assert.Equal("ai-net-startup-clients", root.GetProperty("aud").GetString());

        // exp should be in the future (at least 30 minutes ahead) but not more than 2 hours
        var now = DateTimeOffset.UtcNow;
        Assert.True(payload.ExpiresAt > now.AddMinutes(30));
        Assert.True(payload.ExpiresAt < now.AddHours(2));
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var req = new LoginRequest("alice", "wrong-password");
        var response = await client.PostAsJsonAsync("/api/login", req);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("invalid_credentials", error!.Error);
    }

    private static string DecodeBase64UrlToString(string base64Url)
    {
        var s = base64Url.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        var bytes = Convert.FromBase64String(s);
        return Encoding.UTF8.GetString(bytes);
    }
}
