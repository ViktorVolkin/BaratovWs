namespace CommunicationService.Domain.Models;

public class UsersSimplified
{
    public Guid Id { get; init; }
    public string DisplayName { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string? Avatar { get; set; }
    public string? EncryptedKeyring { get; set; }
    
}