using System.Reflection;
namespace CommunicationService.Infrastructure.Data;

public class AppConfig
{

    public string? PublicKey { get; init; }
    public string? ConnectionString { get; init; }



    public AppConfig()
    {
        PublicKey = Environment.GetEnvironmentVariable("PUBLIC_KEY" ?? "");
        ConnectionString = Environment.GetEnvironmentVariable("COMMUNICATION_DATABASE_CONNECTION_STRING" ?? "");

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