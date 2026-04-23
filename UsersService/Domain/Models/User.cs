namespace UsersService.Domain.Models;

public class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Username { get; set; }
    public required string DisplayName { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public DateTime CreatedAt { get; init; }
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    public string? Avatar { get; set; }
    public string? AvatarId { get; set; }

    internal static ReadOnlySpan<byte> FindFirst(string v)
    {
        throw new NotImplementedException();
    }
}