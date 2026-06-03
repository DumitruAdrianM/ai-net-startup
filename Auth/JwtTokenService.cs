using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ai_net_startup;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}

public class JwtTokenService : IJwtTokenService
{
    private readonly byte[] _key;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly TimeSpan _lifetime;

    public const string DefaultSecret = "super_secret_dev_key_please_change";

    public JwtTokenService(IConfiguration config)
    {
        var secret = config["Jwt:Secret"] ?? DefaultSecret;
        _issuer = config["Jwt:Issuer"] ?? "ai_net_startup";
        _audience = config["Jwt:Audience"] ?? "ai_net_startup_users";
        var minutesStr = config["Jwt:Minutes"] ?? "60";
        if (!int.TryParse(minutesStr, out var minutes)) minutes = 60;
        _lifetime = TimeSpan.FromMinutes(minutes);
        _key = Encoding.UTF8.GetBytes(secret);
    }

    public string GenerateToken(User user)
    {
        var now = DateTimeOffset.UtcNow;
        var exp = now.Add(_lifetime);

        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };

        var payload = new Dictionary<string, object?>
        {
            ["sub"] = user.Username,
            ["name"] = user.Username,
            ["iss"] = _issuer,
            ["aud"] = _audience,
            ["iat"] = now.ToUnixTimeSeconds(),
            ["nbf"] = now.ToUnixTimeSeconds(),
            ["exp"] = exp.ToUnixTimeSeconds()
        };

        var headerJson = JsonSerializer.Serialize(header);
        var payloadJson = JsonSerializer.Serialize(payload);

        var headerSegment = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        var payloadSegment = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

        var toSign = $"{headerSegment}.{payloadSegment}";
        var signatureBytes = ComputeHmacSha256(_key, Encoding.UTF8.GetBytes(toSign));
        var signatureSegment = Base64UrlEncode(signatureBytes);

        return $"{toSign}.{signatureSegment}";
    }

    private static byte[] ComputeHmacSha256(byte[] key, byte[] data)
    {
        using var hmac = new HMACSHA256(key);
        return hmac.ComputeHash(data);
    }

    internal static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
