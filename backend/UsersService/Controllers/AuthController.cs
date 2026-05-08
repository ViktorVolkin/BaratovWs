using Contracts;
using Contracts.Constants;
using Contracts.Events;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersService.Application.DTOs;
using UsersService.Application.Services;

[ApiController]
[Route("api/auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _auth;
    private readonly IConfiguration _config;
    private readonly IPublishEndpoint _publish;

    public AuthController(IAuthService auth, IConfiguration config, IPublishEndpoint publish)
    {
        _auth = auth;
        _config = config;
        _publish = publish;
    }

    [HttpPost("register")]
    public async Task<ActionResult<OutputDTO>> Register([FromBody] InputRegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto, ClientIp, Request.Headers.UserAgent);

        if (!result.Success || result.Data is null)
            return result.Code == ErrorCodes.USER_ALREADY_EXISTS
                ? Conflict(new OutputDTO(false, result.Code))
                : StatusCode(500, new OutputDTO(false, ErrorCodes.INTERNAL_SERVER_ERROR));

        SetAuthCookies(result.AccessToken!, result.RefreshToken!, result.CookieDuration);

        await _publish.Publish(new UserCreated(result.Data.Id, result.Data.Username, result.Data.DisplayName, result.Data.Avatar ?? "",null));

        return Created("", new OutputDTO(true));
    }

    [HttpPost("login")]
    public async Task<ActionResult<OutputDTO<UserResponseDTO>>> Login([FromBody] InputLoginDto dto)
    {
        var result = await _auth.LoginAsync(dto, ClientIp, Request.Headers.UserAgent);

        if (!result.Success)
            return result.Code == ErrorCodes.USER_NOT_FOUND
                ? NotFound(new OutputDTO(false, result.Code))
                : Unauthorized(new OutputDTO(false, result.Code));

        SetAuthCookies(result.AccessToken!, result.RefreshToken!, result.CookieDuration);
        return Ok(new OutputDTO<UserResponseDTO>(Ok: true, Data: result.Data));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<OutputDTO<UserResponseDTO>>> GetMe()
    {
        var profile = await _auth.GetProfileAsync(UserId);

        if (profile == null)
            return NotFound(new OutputDTO<UserResponseDTO>(false, ErrorCodes.USER_NOT_FOUND));

        return Ok(new OutputDTO<UserResponseDTO>(Ok: true, Code: null, Data: profile));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<OutputDTO>> Refresh()
    {
        var token = Request.Cookies["long_lived_token"];
        if (string.IsNullOrEmpty(token))
            return Unauthorized(new OutputDTO(false, ErrorCodes.NO_REFRESH_TOKEN));

        var result = await _auth.RefreshTokenAsync(token, ClientIp, Request.Headers.UserAgent);

        if (!result.Success)
            return Unauthorized(new OutputDTO(false, result.Code));

        SetAuthCookies(result.AccessToken!, result.RefreshToken!, result.CookieDuration);
        return Ok(new OutputDTO(true));
    }

    [HttpPost("logout")]
    public async Task<ActionResult<OutputDTO>> Logout()
    {
        var token = Request.Cookies["long_lived_token"];
        await _auth.LogoutAsync(token);
        ClearAuthCookies();
        return Ok(new OutputDTO(true));
    }
}
