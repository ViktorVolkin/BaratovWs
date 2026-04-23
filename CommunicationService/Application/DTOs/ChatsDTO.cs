using System.ComponentModel.DataAnnotations;

namespace CommunicationService.Application.DTOs;


public record ChatDTO(
    [property: Required] Guid? ChatId,
    [property: Required, MinLength(2)] string Title,
    [property: Required] bool IsGroup,
    [property: Required] List<ChatMembersDTO> Users,
    DateTime? LastSent,
    string? LastMessage,
    string? Avatar
);