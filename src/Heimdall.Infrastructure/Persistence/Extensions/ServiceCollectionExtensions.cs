using Heimdall.Domain.Repositories;
using Heimdall.Infrastructure.Extensions;
using Heimdall.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Heimdall.Infrastructure.Persistence.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        var configuration =  services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<AuditingSaveChangesInterceptor>();
        services.AddDbContext<ApplicationDbContext>((provider, options) => options
            .UseNpgsql(configuration.GetRequiredConnectionString(nameof(Heimdall)))
            .AddInterceptors(provider.GetRequiredService<AuditingSaveChangesInterceptor>()));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IWalletRepository, WalletRepository>();

        return services;
    }
}
