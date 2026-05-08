using UsersService.Infrastructure.Data;
using UsersService.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using Contracts.Constants;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Contracts;
namespace UsersService.Application.Services;

public class UserService : IUserService
{

    private readonly AppDbContext _db;
    private readonly Cloudinary _cloud;
    public UserService(AppDbContext db, Cloudinary cloud)
    {
        _db = db;
        _cloud = cloud;
    }

    public async Task<OutputDTO> RenameUsername(Guid userId, string username)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
        {
            return new OutputDTO(Ok: false, Code: ErrorCodes.VALIDATION_ERROR);
        }

        var isBusy = await _db.Users.AnyAsync(u => u.Username == username && u.Id != userId);
        if (isBusy)
        {
            return new OutputDTO(Ok: false, Code: ErrorCodes.ALREADY_BUSY);
        }

        var user = await _db.Users.FindAsync(userId);
        if (user is null)
        {
            return new OutputDTO(Ok: false, Code: ErrorCodes.USER_NOT_FOUND);
        }
        user.Username = username;

        await _db.SaveChangesAsync();

        return new OutputDTO(Ok: true, Code: "Success");
    }

    public async Task<OutputDTO<List<UserResponseDTO>>> FindUsers(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return new OutputDTO<List<UserResponseDTO>>(Ok: true, "Success", new List<UserResponseDTO>());

        var search = username.ToLower();

        var users = await _db.Users
            .Where(u => u.Username.ToLower().Contains(search))
            .OrderBy(u => !u.Username.ToLower().StartsWith(search))
            .ThenBy(u => u.Username.Length)
            .Take(10)
            .Select(u => new UserResponseDTO(u.DisplayName, u.Email, u.Username, u.CreatedAt, u.Id, u.Avatar))
            .ToListAsync();

        return new OutputDTO<List<UserResponseDTO>>(true, "Success", users);

    }

    public async Task<OutputDTO<string>> UploadAvatar(Guid userId, IFormFile file)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
        {
            return new OutputDTO<string>(Ok: false, ErrorCodes.USER_NOT_FOUND);
        }
        var allowedTypes = new[] { "image/jpg", "image/jpeg", "image/png", "image/webp" };

        if (file.Length > 5 * 1024 * 1024)
        {
            return new OutputDTO<string>(Ok: false, ErrorCodes.FILE_TOO_LARGE);

        }

        if (!allowedTypes.Contains(file.ContentType.ToLower()))
        {
            return new OutputDTO<string>(Ok: false, ErrorCodes.INVALID_FILE_TYPE);
        }
        if (!string.IsNullOrEmpty(user.AvatarId))
        {
            await _cloud.DestroyAsync(new DeletionParams(user.AvatarId));
        }

        using var stream = file.OpenReadStream();

        var imageSettings = new ImageUploadParams
        {

            File = new FileDescription(file.FileName, stream),
            DisplayName = $"user_{user.Id}"
        };
        var upload = await _cloud.UploadAsync(imageSettings);
        if (upload.Error != null)
        {
            return new OutputDTO<string>(Ok: false, ErrorCodes.NETWORK_ERROR);

        }
        string url = upload.SecureUrl.ToString();

        user.Avatar = url;
        user.AvatarId = upload.PublicId;
        await _db.SaveChangesAsync();
        return new OutputDTO<string>(Ok: true, "Success", url);
    }

    public async Task<OutputDTO> ChangeKeyring(ChangeKeyringRequest Keyring,Guid UserId)
    {
        var user = await _db.Users.FindAsync(UserId);
        if (user is null)
        {
            return new OutputDTO(Ok:false,Code:ErrorCodes.USER_NOT_FOUND);
        }
        if (String.IsNullOrWhiteSpace(Keyring.Keyring))
        {
            return new OutputDTO(Ok:false,Code:ErrorCodes.VALIDATION_ERROR);
        }
        user.EncryptedKeyring = Keyring.Keyring;
        await _db.SaveChangesAsync();

        return new OutputDTO(Ok:true);
    }

}