namespace EstateIQ.Infrastructure.Configuration;

/// <summary>
/// PostgreSQL settings bound from the PostgreSql configuration section.
/// Connection strings are supplied through environment-specific configuration.
/// </summary>
public sealed class PostgreSqlOptions
{
    public string? ConnectionString { get; set; }

    public int CommandTimeout { get; set; } = 30;
}
