using UsersService.Application.DTOs;
using UsersService.Domain.Models;
using Contracts;
namespace UsersService.Application.Services;


public interface IUserService
{
    Task<OutputDTO> RenameUsername(Guid userId, string username);
    Task<OutputDTO<List<UserResponseDTO>>> FindUsers(string username);
    Task<OutputDTO<string>> UploadAvatar(Guid userId, IFormFile file);
    Task<OutputDTO> ChangeKeyring(ChangeKeyringRequest Keyring,Guid Id);
}