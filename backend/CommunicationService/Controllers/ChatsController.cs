using CommunicationService.Application.DTOs;
using CommunicationService.Application.Hubs;
using CommunicationService.Application.Services.Chats;
using CommunicationService.Controllers;
using CommunicationService.Domain.Models;
using CommunicationService.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

[ApiController]
[Route("api/[controller]")]
public class ChatsController : BaseController
{
    private readonly IChats _chatsService;
    private readonly IHubContext<ChatHub> _hubContext;
    public ChatsController(AppDbContext db, IChats chatsService, IHubContext<ChatHub>hubContext) : base(db)
    {
        _chatsService = chatsService;
        _hubContext = hubContext;

    }

    [HttpPost]
    public async Task<IActionResult> CreateChat([FromBody] ChatDTO dto)
    {
        var result = await _chatsService.CreateChat(dto, UserId);  
        
        if (!result.Ok)
            return BadRequest(result);

        if (!dto.IsGroup && dto.Users?.Count == 1)
        {
            var participantId = dto.Users[0].UserId;
            
            await _hubContext.Clients.User(UserId.ToString()).SendAsync("ChatCreated", result.Data);
            await _hubContext.Clients.User(participantId.ToString()).SendAsync("ChatCreated", result.Data);
            
        }
        else if (dto.IsGroup)
        {
            await _hubContext.Clients.User(UserId.ToString()).SendAsync("ChatCreated", result.Data);
        }

        return Ok(result);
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


    [HttpPatch("{chatId}/public-key")] 
    public async Task<IActionResult> UploadPublicKey(Guid chatId, [FromBody] ChatPublicKeyDTO dto)
    {
        
        var result = await _chatsService.SaveChatPublicKey(chatId, UserId, dto.PublicKey);
        
        
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{chatId}/public-keys")]
    public async Task<IActionResult> GetChatPublicKeys(Guid chatId)
    {
        
        var result = await _chatsService.GetChatPublicKeys(chatId, UserId);
        

        return result.Ok ? Ok(result) : Forbid();
    }
}
