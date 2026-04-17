using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Infrastructure;

public class DockerComposeTests
{
    private readonly string _composePath;

    public DockerComposeTests()
    {
        _composePath = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", "..",
            "docker-compose.yml"));
    }

    [Fact]
    public void DockerCompose_FileExists()
    {
        File.Exists(_composePath).Should().BeTrue(
            because: $"docker-compose.yml must exist at the repo root: {_composePath}");
    }

    [Fact]
    public void DockerCompose_ContainsSqlServerService()
    {
        var content = File.ReadAllText(_composePath);
        content.Should().Contain("sqlserver",
            because: "docker-compose.yml must define the sqlserver service");
    }

    [Fact]
    public void DockerCompose_ContainsHealthCheck()
    {
        var content = File.ReadAllText(_composePath);
        content.Should().Contain("healthcheck",
            because: "SQL Server container must have a healthcheck so dependent " +
                     "services wait for it to be ready before connecting");
    }

    [Fact]
    public void DockerCompose_SqlServerPort_Is1433()
    {
        var content = File.ReadAllText(_composePath);
        content.Should().Contain("1433:1433",
            because: "SQL Server must be accessible on the standard port 1433");
    }

    [Fact]
    public void DockerCompose_HasNamedVolume()
    {
        var content = File.ReadAllText(_composePath);
        content.Should().Contain("sqlserver-data",
            because: "SQL Server data must persist in a named volume between container restarts");
    }
}
