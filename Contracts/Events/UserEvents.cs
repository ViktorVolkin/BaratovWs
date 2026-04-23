namespace Contracts.Events;

public record UserCreated(Guid Id, string Username, string DisplayName, string? Avatar);
public record UserUpdated(Guid Id, string? NewUsername, string? NewDisplayName, string? NewAvatar);