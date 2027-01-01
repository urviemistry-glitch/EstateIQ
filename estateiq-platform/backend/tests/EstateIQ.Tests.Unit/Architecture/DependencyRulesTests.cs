using EstateIQ.Domain.Exceptions;
using EstateIQ.Application.Ports;
using EstateIQ.Infrastructure.HealthChecks;
using Xunit;

namespace EstateIQ.Tests.Unit.Architecture;

public sealed class DependencyRulesTests
{
    [Fact]
    public void Domain_has_no_estateiq_project_references()
    {
        var references = GetEstateIQReferences(typeof(DomainException).Assembly);

        Assert.Empty(references);
    }

    [Fact]
    public void Application_references_only_domain_within_the_solution()
    {
        var references = GetEstateIQReferences(typeof(IDatabaseConnection).Assembly);

        Assert.Equal(new[] { "EstateIQ.Domain" }, references);
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_hosts_or_tests()
    {
        var references = GetEstateIQReferences(typeof(DatabaseHealthCheck).Assembly);

        Assert.DoesNotContain("EstateIQ.Api", references);
        Assert.DoesNotContain("EstateIQ.Worker", references);
        Assert.DoesNotContain("EstateIQ.Tests.Unit", references);
        Assert.DoesNotContain("EstateIQ.Tests.Integration", references);
    }

    private static string[] GetEstateIQReferences(System.Reflection.Assembly assembly)
    {
        return assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .Where(name => name?.StartsWith("EstateIQ.", StringComparison.Ordinal) == true)
            .Select(name => name!)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
    }
}
