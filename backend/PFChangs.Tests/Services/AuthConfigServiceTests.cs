using FluentAssertions;
using Microsoft.Extensions.Configuration;
using PFChangs.Infrastructure.Services;
using Xunit;

namespace PFChangs.Tests.Services;

public class AuthConfigServiceTests
{
    private static IConfiguration BuildConfig(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    [Fact]
    public void GetConfig_LocalOnly_ReturnsLocalProvider()
    {
        var sut = new AuthConfigService(BuildConfig(new()
        {
            ["Auth:LocalAuthEnabled"] = "true"
        }));

        var result = sut.GetConfig();

        result.Provider.Should().Be("Local");
        result.LocalAuthEnabled.Should().BeTrue();
        result.Entra.Should().BeNull();
    }

    [Fact]
    public void GetConfig_EntraOnly_ReturnsEntraProvider()
    {
        var sut = new AuthConfigService(BuildConfig(new()
        {
            ["Auth:LocalAuthEnabled"] = "false",
            ["Auth:Entra:TenantId"] = "tenant-123",
            ["Auth:Entra:ClientId"] = "client-456"
        }));

        var result = sut.GetConfig();

        result.Provider.Should().Be("Entra");
        result.LocalAuthEnabled.Should().BeFalse();
        result.Entra.Should().NotBeNull();
        result.Entra!.TenantId.Should().Be("tenant-123");
    }

    [Fact]
    public void GetConfig_BothEnabled_ReturnsBothProvider()
    {
        var sut = new AuthConfigService(BuildConfig(new()
        {
            ["Auth:LocalAuthEnabled"] = "true",
            ["Auth:Entra:TenantId"] = "tenant-123",
            ["Auth:Entra:ClientId"] = "client-456"
        }));

        var result = sut.GetConfig();

        result.Provider.Should().Be("Both");
        result.LocalAuthEnabled.Should().BeTrue();
        result.Entra.Should().NotBeNull();
    }

    [Fact]
    public void GetConfig_NeitherConfigured_FallsBackToLocal()
    {
        var sut = new AuthConfigService(BuildConfig(new()
        {
            ["Auth:LocalAuthEnabled"] = "false"
        }));

        var result = sut.GetConfig();

        result.Provider.Should().Be("Local");
        result.Entra.Should().BeNull();
    }
}
