// CommunicationService/Application/DTOs/ChatDTO.cs
using System.ComponentModel.DataAnnotations;

namespace CommunicationService.Application.DTOs;

public record ChatDTO(
    [Required] Guid? ChatId,

    [Required, MinLength(2)] string Title,

    [Required] bool IsGroup,

    [Required] List<ChatMembersDTO> Users,

    DateTime? LastSent,
    string? LastMessage,
    string? Avatar
);