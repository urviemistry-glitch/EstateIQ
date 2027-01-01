using System.Xml.Linq;
using Xunit;

namespace EstateIQ.Tests.Unit.Architecture;

public sealed class DependencyRulesTests
{
    [Fact]
    public void Domain_has_no_estateiq_project_references()
    {
        var references = GetProjectReferences("EstateIQ.Domain");

        Assert.Empty(references);
    }

    [Fact]
    public void Application_references_only_domain_within_the_solution()
    {
        var references = GetProjectReferences("EstateIQ.Application");

        Assert.Equal(new[] { "EstateIQ.Domain" }, references);
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_hosts_or_tests()
    {
        var references = GetProjectReferences("EstateIQ.Infrastructure");

        Assert.Contains("EstateIQ.Application", references);
        Assert.Contains("EstateIQ.Domain", references);
        Assert.DoesNotContain("EstateIQ.Api", references);
        Assert.DoesNotContain("EstateIQ.Worker", references);
        Assert.DoesNotContain("EstateIQ.Tests.Unit", references);
        Assert.DoesNotContain("EstateIQ.Tests.Integration", references);
    }

    private static string[] GetProjectReferences(string projectName)
    {
        var projectPath = Path.Combine(FindBackendRoot(), "src", projectName, $"{projectName}.csproj");

        return XDocument.Load(projectPath)
            .Descendants()
            .Where(element => element.Name.LocalName == "ProjectReference")
            .Select(element => element.Attribute("Include")?.Value)
            .Where(include => !string.IsNullOrWhiteSpace(include))
            .Select(include => include!.Replace('\\', '/'))
            .Select(include => include.Split('/').Last())
            .Select(file => Path.GetFileNameWithoutExtension(file))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
    }

    private static string FindBackendRoot()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory);
             directory is not null;
             directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "EstateIQ.sln")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("Could not locate EstateIQ.sln from the test output directory.");
    }
}
