using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using UsersService.Infrastructure.Data;

namespace UsersService.Infrastructure.Auth;

public class JwtKeyProvider : IDisposable
{
    private readonly RSA _rsaKey;
    private readonly string _issuer;

    public JwtKeyProvider(IConfiguration config, AppConfig env)
    {
        _issuer = config["JwtSettings:Issuer"] ?? "UsersService";
        var pem = env.PrivateKey;

        _rsaKey = RSA.Create();
        _rsaKey.ImportFromPem(pem);
    }

    public RsaSecurityKey GetKey() => new(_rsaKey);
    public string GetIssuer() => _issuer;
    public void Dispose() => _rsaKey?.Dispose();
}