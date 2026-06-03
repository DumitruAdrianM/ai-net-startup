using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ai_net_startup;

namespace ai_net_startup.Tests;

public class AuthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AuthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private record TokenResponseDto(string Token);

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsJwt()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/login", new { username = "alice", password = "password123" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));

        var parts = body.Token.Split('.');
        Assert.Equal(3, parts.Length);

        // verify header
        var headerJson = Base64UrlDecodeToString(parts[0]);
        using (var headerDoc = JsonDocument.Parse(headerJson))
        {
            Assert.Equal("HS256", headerDoc.RootElement.GetProperty("alg").GetString());
            Assert.Equal("JWT", headerDoc.RootElement.GetProperty("typ").GetString());
        }

        // verify payload basic claims
        var payloadJson = Base64UrlDecodeToString(parts[1]);
        using (var payloadDoc = JsonDocument.Parse(payloadJson))
        {
            Assert.Equal("alice", payloadDoc.RootElement.GetProperty("sub").GetString());
            var exp = payloadDoc.RootElement.GetProperty("exp").GetInt64();
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Assert.True(exp > now);
        }

        // verify signature using the known default secret used by the app
        var signedData = $"{parts[0]}.{parts[1]}";
        var expectedSignature = ComputeHmacSha256Base64Url(JwtTokenService.DefaultSecret, signedData);
        Assert.Equal(expectedSignature, parts[2]);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/login", new { username = "alice", password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static string Base64UrlDecodeToString(string input)
    {
        var bytes = Base64UrlDecode(input);
        return Encoding.UTF8.GetString(bytes);
    }

    private static byte[] Base64UrlDecode(string input)
    {
        string s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }

    private static string ComputeHmacSha256Base64Url(string secret, string data)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToBase64String(hash).TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
