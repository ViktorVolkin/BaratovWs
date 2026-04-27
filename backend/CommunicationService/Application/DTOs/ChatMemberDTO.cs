// CommunicationService/Application/DTOs/ChatMembersDTO.cs
using System.ComponentModel.DataAnnotations;
using CommunicationService.Domain.Models;

namespace CommunicationService.Application.DTOs;

public record ChatMembersDTO(
    [Required] UserRole Role,
    [Required] Guid UserId,
    DateTime? JoinedAt
);  