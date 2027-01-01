using System.Net;
using System.Net.Http.Json;
using EstateIQ.Api.Contracts;
using EstateIQ.Infrastructure.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace EstateIQ.Tests.Integration;

public sealed class ApiStartupTests : IClassFixture<EstateIqApiFactory>
{
    private readonly EstateIqApiFactory _factory;
    private readonly HttpClient _client;

    public ApiStartupTests(EstateIqApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public void Api_loads_postgresql_configuration()
    {
        var options = _factory.Services
            .GetRequiredService<IOptions<PostgreSqlOptions>>()
            .Value;

        Assert.False(string.IsNullOrWhiteSpace(options.ConnectionString));
        Assert.Equal(30, options.CommandTimeout);
    }

    [Fact]
    public async Task Health_endpoint_reports_a_healthy_application()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Healthy", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Readiness_endpoint_includes_the_database_check()
    {
        var response = await _client.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("postgresql", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Versioned_platform_endpoint_returns_status()
    {
        var response = await _client.GetAsync("/api/v1/platform");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var status = await response.Content.ReadFromJsonAsync<PlatformStatusResponse>();
        Assert.NotNull(status);
        Assert.Equal("EstateIQ", status.Name);
        Assert.Equal("ready", status.Status);
        Assert.Equal("1.0", status.ApiVersion);
    }
}
