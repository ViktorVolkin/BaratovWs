using CommunicationService.Domain.Models;
using CommunicationService.Infrastructure.Data;
using Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace CommunicationService.Consumers;

public class UserCreatedConsumer : IConsumer<UserCreated>
{
    private readonly AppDbContext _db;

    public UserCreatedConsumer(AppDbContext db) => _db = db;

    public async Task Consume(ConsumeContext<UserCreated> context)
    {
        var msg = context.Message;
        

        try
        {
            var exists = await _db.UsersSimplified.AnyAsync((u)=>u.Id==msg.Id || u.Username==msg.Username);
            
            if (exists)
            {
                return;
            }

            var newUser = new UsersSimplified(){Avatar=msg.Avatar,DisplayName=msg.DisplayName,Id=msg.Id,Username=msg.Username,EncryptedKeyring=msg.EncryptedKeyring};

            _db.UsersSimplified.Add(newUser);
            await _db.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            throw;
        }
    }
}