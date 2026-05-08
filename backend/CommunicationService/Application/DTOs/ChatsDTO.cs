using System.ComponentModel.DataAnnotations;

namespace CommunicationService.Application.DTOs;

public record ChatDTO(
    Guid? ChatId,

    string Title,

    [Required] bool IsGroup,

    [Required] List<ChatMembersDTO> Users,

    DateTime? LastSent,
    string? LastMessage,
    string? Avatar
);