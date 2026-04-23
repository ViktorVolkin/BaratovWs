namespace CommunicationService.Domain.Models;

public class Chat
{
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public string Title { get; set; } = null!;
    public bool IsGroup { get; set; }
    public string? LastMessage { get; set; }
    public DateTime? LastSent { get; set; }
    public Guid? LastMessageId { get; set; }
    public string? Avatar { get; set; }
}