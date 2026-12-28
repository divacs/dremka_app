using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace Dremka.Infrastructure.Health;

/// <summary>Proverava da baza stvarno odgovara na upit, ne samo da je port otvoren.</summary>
internal sealed class DatabaseHealthCheck(NpgsqlDataSource dataSource) : IHealthCheck
{
    /// <summary>Šalje <c>SELECT 1</c> i vraća Healthy ako baza odgovori.</summary>
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // Izuzetak se ne hvata ovde: health check servis ga upisuje u log i vraća Unhealthy.
        await using var command = dataSource.CreateCommand("SELECT 1");
        await command.ExecuteScalarAsync(cancellationToken);

        return HealthCheckResult.Healthy();
    }
}
