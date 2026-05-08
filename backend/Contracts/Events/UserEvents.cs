namespace Contracts.Events;

public record UserCreated(Guid Id, string Username, string DisplayName, string? Avatar,string EncryptedKeyring);
public record UserUpdated(Guid Id, string?  NewUsername = null, string? NewDisplayName = null, string? NewAvatar = null, string? EncryptedKeyring = null);