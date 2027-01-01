using EstateIQ.Application.Ports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EstateIQ.Infrastructure.Persistence;

/// <summary>
/// Implements the application database port using EF Core and the configured provider.
/// A scope is created per check so the singleton health check never captures a scoped DbContext.
/// </summary>
public sealed class PostgreSqlDatabaseConnection(IServiceScopeFactory scopeFactory) : IDatabaseConnection
{
    public async Task CanConnectAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<EstateIqDbContext>();

        if (!await dbContext.Database.CanConnectAsync(cancellationToken))
        {
            throw new InvalidOperationException("The configured PostgreSQL database did not accept a connection.");
        }
    }
}
