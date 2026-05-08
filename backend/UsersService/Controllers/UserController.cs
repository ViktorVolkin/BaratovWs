using System.ComponentModel.DataAnnotations;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersService.Application.DTOs;
using UsersService.Application.Services;
using Contracts.Constants;
using UsersService.Domain.Models;
using Contracts.Events;
using Contracts;
namespace UsersService.Controllers;


[ApiController]
[Route("api/users")]
public class UserController : BaseApiController
{


    private IUserService _service;
    private readonly IPublishEndpoint _publish;

    public UserController(IUserService service, IPublishEndpoint publish)
    {
        _service = service;
        _publish = publish;

    }


    [Authorize]
    [HttpGet("find-all")]
    public async Task<ActionResult<OutputDTO<List<UserResponseDTO>>>> FindUsers([FromQuery] string username)
    {
        var result = await _service.FindUsers(username);

        return result;
    }


    [Authorize]
    [HttpPatch("rename")]
    public async Task<ActionResult<OutputDTO>> RenameUsername([FromBody] RenameRequest request)
    {
        var userIdClaim = User.FindFirst("id")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(new OutputDTO(false, ErrorCodes.UNAUTHORIZED));

        var result = await _service.RenameUsername(userId, request.Username);
        await _publish.Publish(new UserUpdated(userId, request.Username, null, null));

        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [Authorize]
    [HttpPost("upload-avatar")]
    public async Task<ActionResult<OutputDTO<string>>> UploadAvatar([FromForm] IFormFile file)
    {
        var userIdClaim = User.FindFirst("id")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new OutputDTO<string>(Ok: false, Code: ErrorCodes.UNAUTHORIZED));
        }
        var result = await _service.UploadAvatar(userId, file);
        if (!result.Ok)
        {
            return BadRequest(result);
        }
        await _publish.Publish(new UserUpdated(userId, null, null, result.Data));
        return result;
    }


    [Authorize]
    [HttpPatch("keyring")]
    public async Task<OutputDTO> ChangeKeyring([FromBody] ChangeKeyringRequest Keyring)
    {
        var result = await _service.ChangeKeyring(Keyring:Keyring,Id:UserId);
        if (result.Ok)
        {
            await _publish.Publish(new UserUpdated(Id:UserId,EncryptedKeyring:Keyring.Keyring));
        }
        return result;
    }
}

