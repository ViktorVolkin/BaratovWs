using CommunicationService.Application.DTOs;
using CommunicationService.Application.Services.Chats;
using CommunicationService.Controllers;
using CommunicationService.Domain.Models;
using CommunicationService.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ChatsController : BaseController
{
    private readonly IChats _chatsService;

    public ChatsController(AppDbContext db, IChats chatsService) : base(db)
    {
        _chatsService = chatsService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateChat([FromBody] ChatDTO dto)
    {
        var result = await _chatsService.CreateChat(dto, UserId);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetUserChats()
    {
        var result = await _chatsService.GetChats(UserId);
        return Ok(result);
    }

    [HttpGet("{chatId}/messages")]
    public async Task<IActionResult> GetChatMessages(Guid chatId, [FromQuery] DateTime? before)
    {
        var result = await _chatsService.GetChat(chatId, UserId, before);
        return result.Ok ? Ok(result) : Forbid();
    }

    [HttpDelete("{chatId}/leave")]
    public async Task<IActionResult> LeaveChat(Guid chatId)
    {
        var result = await _chatsService.LeaveChat(chatId, UserId);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{chatId}/settings")]
    public async Task<IActionResult> UpdateSettings(Guid chatId, [FromBody] UpdateSettingsDTO dto)
    {
        var result = await _chatsService.UpdateChatSettings(chatId, UserId, dto.Name, dto.AvatarUrl);
        return result.Ok ? Ok(result) : Forbid();
    }

    [HttpPost("{chatId}/invite")]
    public async Task<IActionResult> InviteUser(Guid chatId, [FromQuery] string username)
    {
        var result = await _chatsService.InviteToGroup(chatId, UserId, username);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{chatId}/read")]
    public async Task<IActionResult> MarkAsRead(Guid chatId)
    {
        var result = await _chatsService.MarkAsRead(chatId, UserId);
        return Ok(result);
    }



    [HttpPatch("{chatId}/members/{targetUserId}/role")]
    public async Task<IActionResult> SetUserRole(Guid chatId, Guid targetUserId, [FromQuery] UserRole role)
    {
        var result = await _chatsService.SetUserRole(chatId, UserId, targetUserId, role);
        return result.Ok ? Ok(result) : Forbid();
    }

}
