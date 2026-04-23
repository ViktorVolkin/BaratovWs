namespace UsersService.Domain.Models;

public class Session
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime CreatedAt { get; init; }
    public DateTime ExpiresAt { get; set; }
    public string? UserAgent { get; set; }
    public string? Ip { get; set; }
    public bool IsActive { get; set; } = true;
    public bool RememberMe { get; set; } = false;
    public Guid RefreshToken { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}