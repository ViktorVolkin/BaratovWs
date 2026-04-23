namespace CommunicationService.Domain.Models;

public class Message
{
    public Guid Id { get; init; }
    public string Content { get; set; } = null!;
    public Guid ChatId { get; init; }
    public Guid AuthorId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; set; }
    public UsersSimplified Author { get; set; } = null!;
    public Chat Chat { get; set; } = null!;
    
}
