using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace ApiGateway.Tests;

public class GatewayRoutingConfigTests
{
    [Fact]
    public void Appsettings_ShouldExposeShowsInCatalogCluster()
    {
        var configPath = FindRepoFile("src/backend/api-gateway/appsettings.json");
        using var document = JsonDocument.Parse(File.ReadAllText(configPath));

        var routes = document.RootElement
            .GetProperty("ReverseProxy")
            .GetProperty("Routes");

        var showsRoute = routes.GetProperty("catalog-shows");

        showsRoute.GetProperty("ClusterId").GetString().Should().Be("catalog-cluster");
        showsRoute.GetProperty("AuthorizationPolicy").GetString().Should().Be("default");
        showsRoute.GetProperty("Match").GetProperty("Path").GetString().Should().Be("/shows/{**catch-all}");
    }

    private static string FindRepoFile(string relativePath)
    {
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current is not null)
        {
            var candidate = Path.Combine(current.FullName, relativePath);
            if (File.Exists(candidate)) return candidate;
            current = current.Parent;
        }

        throw new FileNotFoundException($"Could not find {relativePath} from test output directory.");
    }
}
