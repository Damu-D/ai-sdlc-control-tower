using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Aegis.Infrastructure.Services;

public class GitHubJwtGenerator
{
    public static string CreateJwt(string appId, string privateKeyPem)
    {
        // 1. Parse Private Key
        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem);

        // 2. Head & Payload
        var header = new { alg = "RS256", typ = "JWT" };
        var claim = new
        {
            iat = DateTimeOffset.UtcNow.AddSeconds(-60).ToUnixTimeSeconds(), // Clock skew
            exp = DateTimeOffset.UtcNow.AddMinutes(10).ToUnixTimeSeconds(),
            iss = appId
        };

        var headerJson = JsonSerializer.Serialize(header);
        var payloadJson = JsonSerializer.Serialize(claim);

        var headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        var payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

        // 3. Sign
        var dataToSign = Encoding.UTF8.GetBytes($"{headerBase64}.{payloadBase64}");
        var signature = rsa.SignData(dataToSign, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var signatureBase64 = Base64UrlEncode(signature);

        return $"{headerBase64}.{payloadBase64}.{signatureBase64}";
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
