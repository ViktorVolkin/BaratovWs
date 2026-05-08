using System.ComponentModel.DataAnnotations;
namespace CommunicationService.Application.DTOs;

public record MessageDTO(
    Guid Id,
    string Content,
    Guid ChatId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    UsersSimplifiedDTO Author
);


public record CreateMessageDTO(
    [Required] Guid? ChatId,

    [Required, StringLength(2000, MinimumLength = 1, ErrorMessage = "Сообщение слишком короткое или длинное")]
    string Content
);
