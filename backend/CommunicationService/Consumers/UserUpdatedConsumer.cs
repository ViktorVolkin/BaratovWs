using Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using CommunicationService.Domain.Models;
using CommunicationService.Infrastructure.Data;

namespace CommunicationService.Consumers;

public class UserUpdatedConsumer : IConsumer<UserUpdated>
{
    private readonly AppDbContext _db;

    public UserUpdatedConsumer(AppDbContext db)
    {
        _db = db;
    }

    public async Task Consume(ConsumeContext<UserUpdated> context)
    {
        var msg = context.Message;

        var user = await _db.UsersSimplified.FirstOrDefaultAsync(u => u.Id == msg.Id);

        if (user != null)
        {
            if (!string.IsNullOrEmpty(msg.NewUsername))
                user.Username = msg.NewUsername;

            if (!string.IsNullOrEmpty(msg.NewDisplayName))
                user.DisplayName = msg.NewDisplayName;

            if (!string.IsNullOrEmpty(msg.NewAvatar))
                user.Avatar = msg.NewAvatar;

            if (!string.IsNullOrEmpty(msg.EncryptedKeyring))
            {
                user.EncryptedKeyring = msg.EncryptedKeyring;
            }


            await _db.SaveChangesAsync();

        }
    }
}
