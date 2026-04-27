// CommunicationService/Infrastructure/Data/AppDbContextFactory.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using DotNetEnv;
using CommunicationService.Infrastructure.Data;

namespace CommunicationService.Infrastructure.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var envPath = Path.Combine(Directory.GetCurrentDirectory(), "..", ".env");

        if (File.Exists(envPath))
        {
            DotNetEnv.Env.Load(envPath);
        }
        else
        {
            DotNetEnv.Env.Load();
        }

        var appConfig = new AppConfig();

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(appConfig.ConnectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}