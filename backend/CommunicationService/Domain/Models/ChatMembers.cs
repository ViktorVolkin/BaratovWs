using CommunicationService.Domain.Models;
namespace CommunicationService.Domain.Models;

public enum UserRole
{
    Owner,
    Admin,
    User,
}
public class ChatMember
{
    public Guid ChatId { get; set; }
    public Chat Chat { get; set; } = null!;

    public Guid UserId { get; set; }
    public UsersSimplified User { get; set; } = null!;

    public DateTime JoinedAt { get; init; }
    public UserRole Role { get; set; } = UserRole.User;
    public int UnreadCount { get; set; } = 0;
    public string? ChatPublicKey { get; set; } 

}
