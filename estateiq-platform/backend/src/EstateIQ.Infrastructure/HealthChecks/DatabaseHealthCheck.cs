using EstateIQ.Application.Ports;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EstateIQ.Infrastructure.HealthChecks;

/// <summary>
/// Converts persistence connection failures into an unhealthy health-check result.
/// </summary>
public sealed class DatabaseHealthCheck(IDatabaseConnection databaseConnection) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await databaseConnection.CanConnectAsync(cancellationToken);
            return HealthCheckResult.Healthy("PostgreSQL is reachable.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL is not reachable.", exception);
        }
    }
}
