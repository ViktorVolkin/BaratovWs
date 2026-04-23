using Microsoft.EntityFrameworkCore;

namespace CommunicationService.Infrastructure.Data.Migrations;

public static class DataExtension
{

    public static void Migrate(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var DbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        DbContext.Database.Migrate();
    }
}
