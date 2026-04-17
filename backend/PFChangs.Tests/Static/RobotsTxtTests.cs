using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Static;

public class RobotsTxtTests
{
    private readonly string _robotsTxtPath;
    private readonly string[] _lines;

    public RobotsTxtTests()
    {
        _robotsTxtPath = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", "..",
            "frontend", "static", "robots.txt"));

        _lines = File.Exists(_robotsTxtPath)
            ? File.ReadAllLines(_robotsTxtPath)
            : Array.Empty<string>();
    }

    [Fact]
    public void RobotsTxt_FileExists()
    {
        File.Exists(_robotsTxtPath).Should().BeTrue(
            because: $"robots.txt must exist at {_robotsTxtPath}");
    }

    [Fact]
    public void RobotsTxt_DisallowsAdminRoutes()
    {
        _lines.Should().Contain("Disallow: /admin",
            because: "Admin routes must not be crawled or indexed by search engines");
    }

    [Fact]
    public void RobotsTxt_DisallowsApiRoutes()
    {
        _lines.Should().Contain("Disallow: /api",
            because: "Raw API responses must not be indexed");
    }

    [Fact]
    public void RobotsTxt_DisallowsAccountRoutes()
    {
        _lines.Should().Contain("Disallow: /account",
            because: "User account pages must not be indexed");
    }

    [Fact]
    public void RobotsTxt_HasUserAgentWildcard()
    {
        _lines.Should().Contain("User-agent: *",
            because: "robots.txt must apply to all crawlers");
    }

    [Fact]
    public void RobotsTxt_AllowsPublicContent()
    {
        _lines.Should().Contain("Allow: /",
            because: "All public content pages must be crawlable");
    }
}
