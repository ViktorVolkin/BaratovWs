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

    public ChatHub(IChats chatsService)
    {
        _chatsService = chatsService;
    }

    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"[🔌 SignalR] Connected: ConnectionId={Context.ConnectionId}, UserId={UserId}");
        await base.OnConnectedAsync();
    }

    // 👇 Логирование отключения
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"[🔌 SignalR] Disconnected: ConnectionId={Context.ConnectionId}, UserId={UserId}, Error={exception?.Message ?? "None"}");
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinChat(Guid chatId)
    {
        Console.WriteLine($"[💬 JoinChat] Attempt: UserId={UserId}, ChatId={chatId}");

        if (UserId == Guid.Empty)
        {
            Console.WriteLine($"[💬 JoinChat] Rejected: UserId is empty");
            await Clients.Caller.SendAsync("Error", "UNAUTHORIZED");
            return;
        }

        var isMember = await _chatsService.IsMember(chatId, UserId);
        Console.WriteLine($"[💬 JoinChat] IsMember={isMember}");

        if (isMember)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, chatId.ToString());
            Console.WriteLine($"[💬 JoinChat] Success: Added to group {chatId}");
            await Clients.Caller.SendAsync("Joined", chatId); // 👈 Ответ клиенту
        }
        else
        {
            Console.WriteLine($"[💬 JoinChat] Forbidden: User not member");
            await Clients.Caller.SendAsync("Error", "FORBIDDEN");
        }
    }



    public async Task LeaveChat(Guid chatId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatId.ToString());
    }


    public async Task SendMessage(CreateMessageDTO dto)
    {
        if (UserId == Guid.Empty || !dto.ChatId.HasValue) return;

        var result = await _chatsService.SendMessage(dto, UserId);

        if (result.Ok && result.Data != null)
        {
            await Clients.Group(dto.ChatId.Value.ToString()).SendAsync("ReceiveMessage", result.Data);
        }
        else
        {
            await Clients.Caller.SendAsync("Error", result.Code);
        }
    }

    public async Task DeleteMessage(Guid messageId, Guid chatId)
    {
        if (UserId == Guid.Empty) return;

        var result = await _chatsService.DeleteMessage(messageId, chatId, UserId);

        if (result.Ok)
        {
            await Clients.Group(chatId.ToString()).SendAsync("MessageDeleted", messageId);
        }
        else
        {
            await Clients.Caller.SendAsync("Error", result.Code);
        }
    }
    public async Task MarkAsRead(Guid chatId)
    {
        if (UserId == Guid.Empty) return;

        await _chatsService.MarkAsRead(chatId, UserId);

        await Clients.Caller.SendAsync("ChatRead", chatId);
    }

}
