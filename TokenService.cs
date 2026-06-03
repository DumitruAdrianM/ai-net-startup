using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ai_net_startup;

public static class TokenService
{
    // WARNING: For demo purposes only. In real apps, load from configuration/KeyVault.
    private static readonly byte[] SecretKey = Encoding.UTF8.GetBytes("super-secret-demo-key-change-me-please-1234567890");
    private const string Issuer = "ai-net-startup";
    private const string Audience = "ai-net-startup-clients";

    public static (string token, DateTimeOffset expiresAt) GenerateToken(string subject, TimeSpan? lifetime = null)
    {
        var now = DateTimeOffset.UtcNow;
        var ttl = lifetime ?? TimeSpan.FromHours(1);
        var exp = now.Add(ttl);

        var header = new { alg = "HS256", typ = "JWT" };
        var payload = new
        {
            sub = subject,
            name = subject,
            iss = Issuer,
            aud = Audience,
            iat = ToUnixTimeSeconds(now),
            exp = ToUnixTimeSeconds(exp)
        };

        var headerJson = JsonSerializer.Serialize(header);
        var payloadJson = JsonSerializer.Serialize(payload);

        var headerB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        var payloadB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
        var toSign = Encoding.UTF8.GetBytes($"{headerB64}.{payloadB64}");

        var signature = ComputeHmacSha256(toSign, SecretKey);
        var sigB64 = Base64UrlEncode(signature);

        var token = $"{headerB64}.{payloadB64}.{sigB64}";
        return (token, exp);
    }

    private static long ToUnixTimeSeconds(DateTimeOffset dt) => (long)Math.Floor((dt - DateTimeOffset.UnixEpoch).TotalSeconds);

    private static byte[] ComputeHmacSha256(byte[] data, byte[] key)
    {
        using var hmac = new HMACSHA256(key);
        return hmac.ComputeHash(data);
    }

    private static string Base64UrlEncode(byte[] input)
    {
        var s = Convert.ToBase64String(input)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
        return s;
    }
}
