using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.RegularExpressions;
using UsersService.Application.DTOs;
using Contracts.Constants;
using UsersService.Domain.Models;
using UsersService.Infrastructure.Auth;
using UsersService.Infrastructure.Data;

namespace UsersService.Application.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly RsaSecurityKey _signingKey;
    private readonly string _issuer;
    public AuthService(AppDbContext db, JwtKeyProvider jwtProvider)
    {
        _db = db;
        _signingKey = jwtProvider.GetKey();
        _issuer = jwtProvider.GetIssuer();
    }

    public async Task<AuthResult> RegisterAsync(InputRegisterDto dto, string? ip, string userAgent)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return new AuthResult(false, ErrorCodes.USER_ALREADY_EXISTS, null, null, TimeSpan.Zero, null);

        string raw = Guid.NewGuid().ToString("N").Substring(0, 12);
        string handle = Regex.Replace(raw, ".{4}", "$0-").TrimEnd('-');

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = dto.Email,
            DisplayName = dto.DisplayName,
            Username = handle,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            CreatedAt = DateTime.UtcNow
        };

        var sessionDuration = TimeSpan.FromDays(7);
        var session = CreateSession(user.Id, sessionDuration, ip, userAgent, true);

        _db.Users.Add(user);
        _db.Sessions.Add(session);
        await _db.SaveChangesAsync();

        var accessToken = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken(session);

        var endpointData = new UserResponseDTO(user.DisplayName, user.Email, user.Username, user.CreatedAt, user.Id, user.Avatar);
        return new AuthResult(true, null, accessToken, refreshToken, sessionDuration, endpointData);
    }

    public async Task<AuthResult> LoginAsync(InputLoginDto dto, string? ip, string userAgent)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null) return new AuthResult(false, ErrorCodes.USER_NOT_FOUND, null, null, TimeSpan.Zero, null);

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return new AuthResult(false, ErrorCodes.INVALID_CREDENTIALS, null, null, TimeSpan.Zero, null);

        var duration = dto.RememberMe ? TimeSpan.FromDays(7) : TimeSpan.FromHours(12);
        var session = CreateSession(user.Id, duration, ip, userAgent, dto.RememberMe);

        _db.Sessions.Add(session);
        await _db.SaveChangesAsync();

        var accessToken = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken(session);
        var endpointData = new UserResponseDTO(user.DisplayName, user.Email, user.Username, user.CreatedAt, user.Id, user.Avatar);

        return new AuthResult(Success: true, Code: null, AccessToken: accessToken, RefreshToken: refreshToken, CookieDuration: duration, Data: endpointData);
    }

    public async Task<UserResponseDTO> GetProfileAsync(Guid userId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found");

        return new UserResponseDTO(user.DisplayName, user.Email, user.Username, user.CreatedAt, user.Id, null,user.EncryptedKeyring);
    }

    public async Task<AuthResult> RefreshTokenAsync(string refreshToken, string? ip, string userAgent)
    {
        var session = await ValidateRefreshTokenAsync(refreshToken);
        if (session == null)
            return new AuthResult(false, ErrorCodes.SESSION_INVALID_OR_EXPIRED, null, null, TimeSpan.Zero, null);

        var duration = session.RememberMe ? TimeSpan.FromDays(7) : TimeSpan.FromHours(12);

        session.RefreshToken = Guid.NewGuid();
        session.ExpiresAt = DateTime.UtcNow.Add(duration);
        session.Ip = ip;
        session.UserAgent = userAgent;

        await _db.SaveChangesAsync();

        var newAccess = GenerateAccessToken(session.User);
        var newRefresh = GenerateRefreshToken(session);

        return new AuthResult(true, null, newAccess, newRefresh, duration, null);
    }

    public async Task<bool> LogoutAsync(string? refreshToken)
    {
        if (!string.IsNullOrEmpty(refreshToken))
        {
            var handler = new JwtSecurityTokenHandler();
            try
            {
                var jwtToken = handler.ReadJwtToken(refreshToken);
                var sid = jwtToken.Claims.FirstOrDefault(c => c.Type == "sid")?.Value;
                if (Guid.TryParse(sid, out var sessionId))
                {
                    var session = await _db.Sessions.FindAsync(sessionId);
                    if (session != null && session.IsActive)
                    {
                        session.IsActive = false;
                        await _db.SaveChangesAsync();
                    }
                }
            }
            catch { }
        }
        return true;
    }


    private Session CreateSession(Guid userId, TimeSpan duration, string? ip, string ua, bool rememberMe) => new()
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        CreatedAt = DateTime.UtcNow,
        ExpiresAt = DateTime.UtcNow.Add(duration),
        Ip = ip,
        UserAgent = ua,
        IsActive = true,
        RememberMe = rememberMe,
        RefreshToken = Guid.NewGuid()
    };

    private string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim("id", user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };
        return CreateJwtToken(claims, _signingKey, TimeSpan.FromMinutes(30));
    }

    private string GenerateRefreshToken(Session session)
    {
        var claims = new[]
        {
            new Claim("sid", session.Id.ToString()),
            new Claim("id", session.UserId.ToString()),
            new Claim("rt", session.RefreshToken.ToString())
        };
        var ttl = session.ExpiresAt - DateTime.UtcNow;
        return CreateJwtToken(claims, _signingKey, ttl > TimeSpan.Zero ? ttl : TimeSpan.FromDays(7));
    }

    private string CreateJwtToken(Claim[] claims, AsymmetricSecurityKey key, TimeSpan expires)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.Add(expires),
            Issuer = _issuer,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.RsaSha256)
        };
        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }

    private async Task<Session?> ValidateRefreshTokenAsync(string refreshToken)
    {
        try
        {
            var validationParams = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _signingKey,
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            };

            var principal = new JwtSecurityTokenHandler().ValidateToken(refreshToken, validationParams, out _);
            var sessionId = Guid.Parse(principal.FindFirst("sid")?.Value ?? "");
            var tokenRefreshGuid = Guid.Parse(principal.FindFirst("rt")?.Value ?? "");

            var session = await _db.Sessions.Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null || !session.IsActive || session.ExpiresAt <= DateTime.UtcNow || session.RefreshToken != tokenRefreshGuid)
                return null;

            return session;
        }
        catch { return null; }
    }
}