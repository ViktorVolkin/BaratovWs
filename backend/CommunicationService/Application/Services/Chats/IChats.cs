using CommunicationService.Application.DTOs;
using Contracts;
using Microsoft.AspNetCore.Mvc;
using CommunicationService.Domain.Models;
namespace CommunicationService.Application.Services.Chats;

public interface IChats
{
    public Task<OutputDTO<Guid>> CreateChat(ChatDTO NewChat, Guid CreatorId);
    public Task<OutputDTO> LeaveChat(Guid ChatId, Guid User);
    public Task<OutputDTO<List<MessageDTO>>> GetChat(Guid ChatId, Guid UserId, DateTime? before = null);
    public Task<OutputDTO<List<UserChatDTO>>> GetChats(Guid UserId);
    public Task<OutputDTO> UpdateChatSettings(Guid ChatId, Guid AdminId, string? NewName, string? NewAvatarUrl);
    public Task<OutputDTO> InviteToGroup(Guid ChatId, Guid AdminId, string AddingUsername);
    public Task<OutputDTO> SetUserRole(Guid ChatId, Guid OwnerId, Guid TargetUserId, UserRole NewRole);
    public Task<OutputDTO<MessageDTO>> SendMessage(CreateMessageDTO dto, Guid senderId);
    public Task<OutputDTO> MarkAsRead(Guid chatId, Guid userId);
    public Task<OutputDTO> DeleteMessage(Guid MessageId, Guid ChatId, Guid SenderId);
    public Task<bool> IsMember(Guid ChatId, Guid UserId);
    public Task<OutputDTO> SaveChatPublicKey(Guid chatId, Guid userId, string publicKey);
    public Task<OutputDTO<List<UserPublicKeyDTO>>> GetChatPublicKeys(Guid chatId, Guid requesterId);
}