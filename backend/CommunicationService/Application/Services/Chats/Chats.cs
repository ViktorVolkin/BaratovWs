using CommunicationService.Application.DTOs;
using CommunicationService.Domain.Models;
using CommunicationService.Infrastructure.Data;
using Contracts;
using Contracts.Constants;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommunicationService.Application.Services.Chats;

public class Chats : IChats
{
    private readonly AppDbContext _db;

    public Chats(AppDbContext db)
    {
        _db = db;
    }

    public async Task<OutputDTO<Guid>> CreateChat(ChatDTO NewChat, Guid CreatorId)
    {
        if (NewChat.IsGroup)
        {
            var targetUsers = NewChat.Users
                .Where(u => u.UserId != CreatorId)
                .DistinctBy(u => u.UserId)
                .ToList();

            if (targetUsers.Count <= 1)
                return new OutputDTO<Guid>(false, ErrorCodes.IN_GROUP_MUST_BE_MORE_THAN_ONE_PERSON);

            if (NewChat.Title.Length <= 2)
            {
                return new OutputDTO<Guid>(false, ErrorCodes.VALIDATION_ERROR);
            }

            Chat chat = new Chat { IsGroup = NewChat.IsGroup, Title = NewChat.Title, Avatar = NewChat.Avatar };
            _db.Chat.Add(chat);

            List<ChatMember> members = new() { new ChatMember { Chat = chat, UserId = CreatorId, Role = UserRole.Owner } };

            foreach (var userDto in targetUsers)
            {
                members.Add(new ChatMember { Chat = chat, UserId = userDto.UserId, Role = UserRole.User });
            }

            _db.ChatMembers.AddRange(members);
            await _db.SaveChangesAsync();

            return new OutputDTO<Guid>(true, "Success",chat.Id);
        }
        else
        {
            if (NewChat.Users.Count != 1)
                return new OutputDTO<Guid>(false, ErrorCodes.IN_PRIVATE_CHAT_CANT_BE_MORE_THAN_2_PEOPLE);

            var receiverId = NewChat.Users[0].UserId;

            if (receiverId == Guid.Empty)
                return new OutputDTO<Guid>(false, ErrorCodes.VALIDATION_ERROR);

            var receiverExists = await _db.UsersSimplified.AnyAsync(u => u.Id == receiverId);
            if (!receiverExists)
            {
                return new OutputDTO<Guid>(false, ErrorCodes.USER_NOT_FOUND);
            }

            var alreadyExists = await _db.ChatMembers
                .GroupBy(cm => cm.ChatId)
                .Where(g => g.Count() == 2 && g.All(cm => cm.UserId == CreatorId || cm.UserId == receiverId))
                .AnyAsync();

            if (alreadyExists) return new OutputDTO<Guid>(false, ErrorCodes.CHAT_ALREADY_EXISTS );

            Chat chat = new Chat { IsGroup = false, Title = "" };
            _db.Chat.Add(chat);

            _db.ChatMembers.AddRange(
                new ChatMember { Chat = chat, UserId = CreatorId, Role = UserRole.Owner },
                new ChatMember { Chat = chat, UserId = receiverId, Role = UserRole.User }
            );

            await _db.SaveChangesAsync();
            return new OutputDTO<Guid>(true, "Success",chat.Id);
        }
    }

    public async Task<OutputDTO> LeaveChat(Guid ChatId, Guid UserId)
    {
        var chat = await _db.Chat.FindAsync(ChatId);
        if (chat is null)
            return new OutputDTO(false, ErrorCodes.CHAT_NOT_FOUND);

        var member = await _db.ChatMembers.FindAsync(ChatId, UserId);
        if (member is null)
            return new OutputDTO(false, ErrorCodes.CHAT_MEMBER_NOT_FOUND);

        if (!chat.IsGroup)
        {
            _db.Chat.Remove(chat);
        }
        else
        {
            _db.ChatMembers.Remove(member);

            var remainingMembers = await _db.ChatMembers
                .Where(cm => cm.ChatId == ChatId && cm.UserId != UserId)
                .ToListAsync();

            if (remainingMembers.Count == 0)
            {
                _db.Chat.Remove(chat);
            }
            else if (member.Role == UserRole.Owner)
            {
                var nextOwner = remainingMembers
                    .OrderByDescending(m => m.Role)
                    .First();
                nextOwner.Role = UserRole.Owner;
            }
        }

        await _db.SaveChangesAsync();
        return new OutputDTO(true, "Success");
    }

    public async Task<OutputDTO<List<MessageDTO>>> GetChat(Guid ChatId, Guid UserId, DateTime? before = null)
    {
        var isMember = await _db.ChatMembers
            .AnyAsync(cm => cm.ChatId == ChatId && cm.UserId == UserId);

        if (!isMember)
            return new OutputDTO<List<MessageDTO>>(false, ErrorCodes.FORBIDDEN);

        var query = _db.Messages.Where(m => m.ChatId == ChatId);

        if (before.HasValue)
        {
            query = query.Where(m => m.CreatedAt < before.Value);
        }

        var messages = await query
            .Include(m => m.Author)
            .OrderByDescending(m => m.CreatedAt)
            .Take(50)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDTO(
                m.Id,
                m.Content,
                m.ChatId,
                m.CreatedAt,
                m.UpdatedAt,
                new UsersSimplifiedDTO(m.Author.Id, m.Author.DisplayName, m.Author.Username, m.Author.Avatar)
            ))
            .ToListAsync();

        return new OutputDTO<List<MessageDTO>>(true, Data: messages);
    }

    public async Task<OutputDTO> UpdateChatSettings(Guid ChatId, Guid AdminId, string? NewName, string? NewAvatarUrl)
    {
        var member = await _db.ChatMembers.FindAsync(ChatId, AdminId);
        if (member == null || (member.Role != UserRole.Admin && member.Role != UserRole.Owner))
        {
            return new OutputDTO(false, ErrorCodes.FORBIDDEN);
        }

        var chat = await _db.Chat.FindAsync(ChatId);
        if (chat == null) return new OutputDTO(false, ErrorCodes.CHAT_NOT_FOUND);

        if (!string.IsNullOrWhiteSpace(NewName)) chat.Title = NewName;
        if (!string.IsNullOrWhiteSpace(NewAvatarUrl)) chat.Avatar = NewAvatarUrl;

        await _db.SaveChangesAsync();
        return new OutputDTO(true, "Success");
    }

    public async Task<OutputDTO<List<UserChatDTO>>> GetChats(Guid UserId)
    {
        var chatData = await _db.ChatMembers
            .Where(cm => cm.UserId == UserId)
            .Select(cm => new
            {
                Member = cm,
                Chat = cm.Chat,
                OtherUser = !cm.Chat.IsGroup
                    ? (from otherMember in _db.ChatMembers
                       where otherMember.ChatId == cm.ChatId && otherMember.UserId != UserId
                       join user in _db.UsersSimplified on otherMember.UserId equals user.Id
                       select new { user.DisplayName, user.Avatar })
                      .FirstOrDefault()
                    : null
            })
            .OrderByDescending(x => x.Chat.LastSent)
            .ToListAsync();

        var result = chatData.Select(x => new UserChatDTO(
            x.Chat.Id,
            x.Chat.IsGroup 
                ? x.Chat.Title 
                : (x.OtherUser?.DisplayName ?? "Удаленный пользователь"),
            x.Chat.LastMessage,
            x.Chat.LastSent,
            x.Member.UnreadCount,
            x.Chat.IsGroup ? x.Chat.Avatar : x.OtherUser?.Avatar,
            x.Chat.IsGroup
        )).ToList();

        return new OutputDTO<List<UserChatDTO>>(true, Data: result);
    }

    public async Task<OutputDTO> InviteToGroup(Guid ChatId, Guid AdminId, string AddingUsername)
    {
        var inviter = await _db.ChatMembers.FindAsync(ChatId, AdminId);
        if (inviter == null || (inviter.Role != UserRole.Admin && inviter.Role != UserRole.Owner))
        {
            return new OutputDTO(false, ErrorCodes.FORBIDDEN);
        }

        var targetUser = await _db.UsersSimplified.FirstOrDefaultAsync(u => u.Username == AddingUsername);
        if (targetUser == null) return new OutputDTO(false, ErrorCodes.USER_NOT_FOUND);

        var alreadyMember = await _db.ChatMembers.AnyAsync(cm => cm.ChatId == ChatId && cm.UserId == targetUser.Id);
        if (alreadyMember) return new OutputDTO(false, ErrorCodes.USER_ALREADY_IN_CHAT);

        _db.ChatMembers.Add(new ChatMember
        {
            ChatId = ChatId,
            UserId = targetUser.Id,
            Role = UserRole.User
        });

        await _db.SaveChangesAsync();
        return new OutputDTO(true, "User invited successfully");
    }

    public async Task<OutputDTO> SetUserRole(Guid ChatId, Guid OwnerId, Guid TargetUserId, UserRole NewRole)
    {
        var requester = await _db.ChatMembers.FindAsync(ChatId, OwnerId);
        if (requester == null || requester.Role != UserRole.Owner)
        {
            return new OutputDTO(false, ErrorCodes.FORBIDDEN);
        }

        var targetMember = await _db.ChatMembers.FindAsync(ChatId, TargetUserId);
        if (targetMember == null)
        {
            return new OutputDTO(false, ErrorCodes.CHAT_MEMBER_NOT_FOUND);
        }

        if (NewRole == UserRole.Owner)
        {
            requester.Role = UserRole.Admin;
        }

        targetMember.Role = NewRole;

        await _db.SaveChangesAsync();
        return new OutputDTO(true);
    }

    public async Task<OutputDTO<MessageDTO>> SendMessage(CreateMessageDTO dto, Guid senderId)
    {
        if (!dto.ChatId.HasValue)
            return new OutputDTO<MessageDTO>(false, ErrorCodes.VALIDATION_ERROR);

        var member = await _db.ChatMembers
            .Include(cm => cm.User)
            .FirstOrDefaultAsync(cm => cm.ChatId == dto.ChatId.Value && cm.UserId == senderId);

        if (member == null)
            return new OutputDTO<MessageDTO>(false, ErrorCodes.FORBIDDEN);

        var message = new Message
        {
            ChatId = dto.ChatId.Value,
            AuthorId = senderId,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Messages.Add(message);
        
        await _db.SaveChangesAsync();

        var chat = await _db.Chat.FindAsync(dto.ChatId.Value);
        if (chat != null)
        {
            chat.LastMessage = dto.Content;
            chat.LastSent = message.CreatedAt;
            chat.LastMessageId = message.Id;
            
            await _db.SaveChangesAsync();
        }

        await _db.ChatMembers
            .Where(cm => cm.ChatId == dto.ChatId.Value && cm.UserId != senderId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.UnreadCount, m => m.UnreadCount + 1));

        var resultDto = new MessageDTO(
            message.Id,
            message.Content,
            message.ChatId,
            message.CreatedAt,
            message.UpdatedAt,
            new UsersSimplifiedDTO(
                member.User.Id,
                member.User.DisplayName,
                member.User.Username,
                member.User.Avatar
            )
        );

        return new OutputDTO<MessageDTO>(true, Data: resultDto);
    }

    public async Task<OutputDTO> DeleteMessage(Guid MessageId, Guid ChatId, Guid SenderId)
    {
        var message = await _db.Messages.Include(m => m.Chat).FirstOrDefaultAsync(m => m.Id == MessageId);
        if (message is null) return new OutputDTO(false, ErrorCodes.MESSAGE_NOT_FOUND);

        if (message.ChatId != ChatId) return new OutputDTO(false, ErrorCodes.FORBIDDEN);

        var chatMember = await _db.ChatMembers.FindAsync(ChatId, SenderId);
        if (chatMember is null) return new OutputDTO(false, ErrorCodes.FORBIDDEN);

        bool isAuthor = message.AuthorId == SenderId;
        bool hasPower = chatMember.Role == UserRole.Admin || chatMember.Role == UserRole.Owner;

        if (!isAuthor && !hasPower) return new OutputDTO(false, ErrorCodes.FORBIDDEN);

        if (message.Chat.LastMessageId == MessageId)
        {
            var prev = await _db.Messages
                .Where(m => m.ChatId == ChatId && m.Id != MessageId)
                .OrderByDescending(m => m.CreatedAt)
                .FirstOrDefaultAsync();

            message.Chat.LastMessage = prev?.Content;
            message.Chat.LastSent = prev?.CreatedAt;
            message.Chat.LastMessageId = prev?.Id; 
        }
        
        _db.Messages.Remove(message);
        await _db.SaveChangesAsync();
        
        return new OutputDTO(true);
    }

    public async Task<bool> IsMember(Guid ChatId, Guid UserId)
    {
        return await _db.ChatMembers.AnyAsync(cm => cm.ChatId == ChatId && cm.UserId == UserId);
    }

    public async Task<OutputDTO> MarkAsRead(Guid chatId, Guid userId)
    {
        await _db.ChatMembers
            .Where(cm => cm.ChatId == chatId && cm.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.UnreadCount, 0));

        return new OutputDTO(true);
    }


    public async Task<OutputDTO> SaveChatPublicKey(Guid chatId, Guid userId, string publicKey)
    {
        var member = await _db.ChatMembers.FindAsync(chatId, userId);
        if (member == null) return new OutputDTO(false, ErrorCodes.CHAT_MEMBER_NOT_FOUND);
        
        if (string.IsNullOrWhiteSpace(publicKey))
            return new OutputDTO(false, ErrorCodes.VALIDATION_ERROR);

        member.ChatPublicKey = publicKey;
        await _db.SaveChangesAsync();
        return new OutputDTO(true, "Success");
    }

    public async Task<OutputDTO<List<UserPublicKeyDTO>>> GetChatPublicKeys(Guid chatId, Guid requesterId)
    {
        var isMember = await _db.ChatMembers.AnyAsync(cm => cm.ChatId == chatId && cm.UserId == requesterId);
        if (!isMember) return new OutputDTO<List<UserPublicKeyDTO>>(false, ErrorCodes.FORBIDDEN);

        var keys = await _db.ChatMembers
            .Where(cm => cm.ChatId == chatId && cm.UserId != requesterId && cm.ChatPublicKey != null)
            .Select(cm => new UserPublicKeyDTO(cm.UserId, cm.ChatPublicKey!))
            .ToListAsync();

        return new OutputDTO<List<UserPublicKeyDTO>>(true, Data: keys);
    }
}