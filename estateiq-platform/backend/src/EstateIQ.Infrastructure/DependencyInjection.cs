using EstateIQ.Application.Ports;
using EstateIQ.Infrastructure.Configuration;
using EstateIQ.Infrastructure.HealthChecks;
using EstateIQ.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EstateIQ.Infrastructure;

/// <summary>
/// Registers persistence and infrastructure services for the API and worker hosts.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddOptions<PostgreSqlOptions>()
            .Bind(configuration.GetSection("PostgreSql"))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.ConnectionString),
                "PostgreSql:ConnectionString must be configured.")
            .Validate(
                options => options.CommandTimeout > 0,
                "PostgreSql:CommandTimeout must be greater than zero.")
            .ValidateOnStart();

        services.AddDbContext<EstateIqDbContext>((serviceProvider, options) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<PostgreSqlOptions>>().Value;
            var connectionString = settings.ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("PostgreSql:ConnectionString must be configured.");
            }

            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.CommandTimeout(settings.CommandTimeout));
        });

        services.AddSingleton<IDatabaseConnection, PostgreSqlDatabaseConnection>();
        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("postgresql", tags: ["ready"]);

        return services;
    }
}
