using EstateIQ.Application.Ports;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EstateIQ.Tests.Integration;

public sealed class EstateIqApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PostgreSql:ConnectionString"] =
                    "Host=localhost;Database=estateiq_tests;Username=estateiq",
                ["Cors:AllowedOrigins:0"] = "http://localhost:4200"
            });
        });
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDatabaseConnection>();
            services.AddSingleton<IDatabaseConnection, HealthyDatabaseConnection>();
        });
    }

    private sealed class HealthyDatabaseConnection : IDatabaseConnection
    {
        public Task CanConnectAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
