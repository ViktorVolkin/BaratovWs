using System.ComponentModel.DataAnnotations;
using Contracts.Constants;

namespace UsersService.Application.DTOs;

public record RenameRequest(
    [Required]
    [MinLength(3, ErrorMessage = ErrorCodes.VALIDATION_ERROR)]
    string Username
);
public record ChangeKeyringRequest(
    [Required] string Keyring
);