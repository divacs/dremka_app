using Dremka.Application.Abstractions;
using Dremka.Infrastructure.Health;
using Dremka.Infrastructure.Time;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dremka.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "Database";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // Bolje da aplikacija stane odmah nego da pukne na prvom zahtevu.
            throw new InvalidOperationException(
                $"Nedostaje konekcioni string 'ConnectionStrings:{ConnectionStringName}'. " +
                "Podesi ga preko user-secrets (vidi README.md).");
        }

        services.AddSingleton<IClock, SystemClock>();
        services.AddNpgsqlDataSource(connectionString);
        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", timeout: TimeSpan.FromSeconds(5));

        return services;
    }
}
