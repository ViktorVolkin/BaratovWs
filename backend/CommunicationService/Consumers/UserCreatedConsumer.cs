using CommunicationService.Infrastructure.Data;
using Contracts.Events;
using MassTransit;
namespace CommunicationService.Consumers;

public class UserCreatedConsumer : IConsumer<UserCreated>
{


    private readonly AppDbContext _db;
    public UserCreatedConsumer(AppDbContext db)
    {
        _db = db;
    }

    public async Task Consume(ConsumeContext<UserCreated> context)
    {
        var (Avatar, Id, DisplayName, Username) = context.Message;

    }
}