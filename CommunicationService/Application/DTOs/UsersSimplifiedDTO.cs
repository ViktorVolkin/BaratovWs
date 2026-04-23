namespace CommunicationService.Application.DTOs;

public record UsersSimplifiedDTO(
    Guid Id,
    string DisplayName,
    string Username,
    string? Avatar
);
public record UserChatDTO(
    Guid Id,
    string Title,
    string? LastMessage,
    DateTime? LastSent,
    int UnreadCount,
    string? Avatar,
    bool IsGroup
);
