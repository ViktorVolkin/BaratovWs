using System.Reflection;

namespace UsersService.Infrastructure.Data;

public class AppConfig
{
    public string PublicKey { get; init; }
    public string PrivateKey { get; init; }
    public string DefaultConnection { get; init; }
    public string Node { get; init; }
    public string CloudinaryURL { get; init; }

    public AppConfig()
    {
        PublicKey = Environment.GetEnvironmentVariable("PUBLIC_KEY") ?? "";
        PrivateKey = Environment.GetEnvironmentVariable("PRIVATE_KEY") ?? "";
        DefaultConnection = Environment.GetEnvironmentVariable("USERS_DATABASE_CONNECTION_STRING") ?? "";
        Node = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "";
        CloudinaryURL = Environment.GetEnvironmentVariable("CLOUDINARY_URL") ?? "";


        var missingFields = this.GetType()
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.PropertyType == typeof(string))
                    .Where(p => string.IsNullOrWhiteSpace((string?)p.GetValue(this)))
                    .Select(p => p.Name)
                    .ToList();

        if (missingFields.Any())
        {
            throw new Exception($"Пропущены обязательные поля в .env: {string.Join(", ", missingFields)}");
        }

    }
}
