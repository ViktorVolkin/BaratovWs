using System.ComponentModel.DataAnnotations;
using CommunicationService.Domain.Models;
namespace CommunicationService.Application.DTOs;



public record ChatMembersDTO(
    [property: Required] UserRole Role,
    [property: Required] Guid UserId,
    DateTime? JoinedAt
);