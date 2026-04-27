using Microsoft.AspNetCore.Mvc;
using UsersService.Domain.Models;

public abstract class BaseApiController : ControllerBase
{
    protected Guid UserId => Guid.TryParse(User.FindFirst("id")?.Value, out var guid) ? guid : Guid.Empty;

    protected string? ClientIp =>
        Request.Headers.TryGetValue("X-Forwarded-For", out var forwarded)
            ? forwarded.ToString().Split(',').First().Trim()
            : HttpContext.Connection.RemoteIpAddress?.ToString();

    protected void SetAuthCookies(string access, string refresh, TimeSpan duration)
    {
        var config = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var isProd = (config["Env:NodeEnv"] ?? "").ToLower() == "production";

        var isLocalhost = HttpContext.Request.Host.Host == "localhost";

        var opts = new CookieOptions
        {
            HttpOnly = true,
            Secure = isProd,
            SameSite = isProd ? SameSiteMode.None : SameSiteMode.Lax,
            Domain = "localhost"
        };

        Response.Cookies.Append("short_lived_token", access,
            new CookieOptions(opts) { MaxAge = TimeSpan.FromMinutes(30) });
        Response.Cookies.Append("long_lived_token", refresh,
            new CookieOptions(opts) { MaxAge = duration, Path = "/api/auth" });
    }
    protected void ClearAuthCookies()
    {
        var config = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var isProd = (config["Env:NodeEnv"] ?? "").ToLower() == "production";
        var opts = new CookieOptions { HttpOnly = true, Secure = isProd, SameSite = isProd ? SameSiteMode.None : SameSiteMode.Lax };

        Response.Cookies.Delete("short_lived_token", opts);
        Response.Cookies.Delete("long_lived_token", new CookieOptions(opts) { Path = "/api/auth" });
    }
}
