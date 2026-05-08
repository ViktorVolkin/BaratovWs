using System.ComponentModel.DataAnnotations;

namespace UsersService.Application.DTOs;


public record InputRegisterDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(3)] string DisplayName,
    [Required, MinLength(4)] string Password
);

public record InputLoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password,
    bool RememberMe = false
);


public record UserResponseDTO(string DisplayName, string Email, string Username, DateTime CreatedAt, Guid Id, string? Avatar,string? EncryptedKeyring=null);