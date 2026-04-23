using System.ComponentModel.DataAnnotations;
namespace CommunicationService.Application.DTOs;

public record MessageDTO(
    string Content,
    Guid ChatId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    UsersSimplifiedDTO Author
);


public record CreateMessageDTO(
    [property: Required] Guid? ChatId,

    [property: Required]
    [property: StringLength(2000, MinimumLength = 1, ErrorMessage = "Сообщение слишком короткое или длинное")]
    string Content
);
