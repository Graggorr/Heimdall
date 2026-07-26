using Microsoft.Extensions.Configuration;
using static System.ArgumentException;

namespace Heimdall.Infrastructure.Extensions;

public static class ConfigurationExtensions
{
    public static string GetRequiredConnectionString(this IConfiguration configuration, string name)
    {
        var connectionString = configuration.GetConnectionString(name);
        ThrowIfNullOrWhiteSpace(connectionString, $"ConnectionStrings:{name}");

        return connectionString;
    }
}
