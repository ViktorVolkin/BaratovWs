using Microsoft.AspNetCore.SignalR;

namespace CommunicationService.Infrastructure.SignalR;

public class CustomUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User?.FindFirst("id")?.Value;
    }
}
