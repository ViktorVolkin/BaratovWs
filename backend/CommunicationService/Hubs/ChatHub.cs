using CommunicationService.Application.DTOs;
using CommunicationService.Application.Services.Chats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CommunicationService.Application.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IChats _chatsService;
    private Guid UserId => Guid.TryParse(Context.UserIdentifier, out var id) ? id : Guid.Empty;

    public ChatHub(IChats chatsService) => _chatsService = chatsService;

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public async Task JoinChatsRoom()
    {
    if (UserId == Guid.Empty) return;
    
    await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{UserId}-chats");
    }

    public async Task NotifyChatCreated(Guid chatId, Guid creatorId, Guid participantId)
    {
        
        await Clients.User(creatorId.ToString()).SendAsync("ChatCreated", chatId);
        await Clients.User(participantId.ToString()).SendAsync("ChatCreated", chatId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }

        public async Task JoinChat(Guid chatId)
    {
        
        if (UserId == Guid.Empty || chatId == Guid.Empty) 
        {
            await Clients.Caller.SendAsync("Error", "INVALID_PARAMS");
            return;
        }

        var isMember = await _chatsService.IsMember(chatId, UserId);

        if (isMember)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, chatId.ToString());
            await Clients.Caller.SendAsync("Joined", chatId);
        }
        else
        {
            await Clients.Caller.SendAsync("Error", "FORBIDDEN");
        }
    }



    public async Task LeaveChat(Guid chatId) => 
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatId.ToString());

    public async Task SendMessage(CreateMessageDTO dto)
{

    if (UserId == Guid.Empty || !dto.ChatId.HasValue || string.IsNullOrWhiteSpace(dto.Content))
    {
        await Clients.Caller.SendAsync("Error", "VALIDATION_ERROR");
        return;
    }

    try 
    {
        var result = await _chatsService.SendMessage(dto, UserId);

        if (!result.Ok || result.Data == null)
        {
            await Clients.Caller.SendAsync("Error", result.Code ?? "UNKNOWN");
            return;
        }

        var groupName = dto.ChatId.Value.ToString();
        
        await Clients.Group(groupName).SendAsync("ReceiveMessage", result.Data);
    }
    catch (Exception ex)
    {
        await Clients.Caller.SendAsync("Error", "SERVER_ERROR");
        throw;
    }
}

    public async Task DeleteMessage(Guid messageId, Guid chatId)
    {
        if (UserId == Guid.Empty) return;

        var result = await _chatsService.DeleteMessage(messageId, chatId, UserId);
        if (result.Ok)
            await Clients.Group(chatId.ToString()).SendAsync("MessageDeleted", messageId);
        else
            await Clients.Caller.SendAsync("Error", result.Code);
    }

    public async Task MarkAsRead(Guid chatId)
    {
        if (UserId == Guid.Empty) return;
        
        await _chatsService.MarkAsRead(chatId, UserId);
        await Clients.Caller.SendAsync("ChatRead", chatId);
    }
}