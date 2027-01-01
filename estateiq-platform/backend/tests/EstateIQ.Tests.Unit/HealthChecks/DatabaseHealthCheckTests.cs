using EstateIQ.Application.Ports;
using EstateIQ.Infrastructure.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Xunit;

namespace EstateIQ.Tests.Unit.HealthChecks;

public sealed class DatabaseHealthCheckTests
{
    [Fact]
    public async Task Returns_healthy_when_the_database_connection_succeeds()
    {
        var check = new DatabaseHealthCheck(new StubDatabaseConnection());

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Healthy, result.Status);
    }

    [Fact]
    public async Task Returns_unhealthy_when_the_database_connection_fails()
    {
        var check = new DatabaseHealthCheck(
            new StubDatabaseConnection(new InvalidOperationException("Connection failed.")));

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Unhealthy, result.Status);
    }

    private sealed class StubDatabaseConnection : IDatabaseConnection
    {
        private readonly Exception? _exception;

        public StubDatabaseConnection(Exception? exception = null)
        {
            _exception = exception;
        }

        public Task CanConnectAsync(CancellationToken cancellationToken = default)
        {
            return _exception is null ? Task.CompletedTask : Task.FromException(_exception);
        }
    }
}
