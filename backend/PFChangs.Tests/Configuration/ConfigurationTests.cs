using System.Text.Json;
using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Configuration;

public class ConfigurationTests
{
    [Fact]
    public void AppSettingsExample_IsValidJson()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..",
            "PFChangs.Api", "appsettings.Example.json");

        var fullPath = Path.GetFullPath(path);
        File.Exists(fullPath).Should().BeTrue(
            because: $"appsettings.Example.json must exist at {fullPath}");

        var json = File.ReadAllText(fullPath);
        var act = () => JsonDocument.Parse(json);
        act.Should().NotThrow(because:
            "appsettings.Example.json must be valid JSON so new developers can copy it");
    }

    [Fact]
    public void AppSettingsExample_ContainsAllRequiredKeys()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..",
            "PFChangs.Api", "appsettings.Example.json");

        var json = File.ReadAllText(Path.GetFullPath(path));
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var requiredKeys = new[]
        {
            "ConnectionStrings",
            "Jwt",
            "Olo",
            "Punchh",
            "Email",
            "Preview",
            "RateLimiting",
            "Seed"
        };

        foreach (var key in requiredKeys)
        {
            root.TryGetProperty(key, out _).Should().BeTrue(
                because: $"appsettings.Example.json must contain the '{key}' section");
        }
    }

    [Fact]
    public void AppSettingsExample_PunchhBaseUrl_IsEmpty()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..",
            "PFChangs.Api", "appsettings.Example.json");

        var json = File.ReadAllText(Path.GetFullPath(path));
        var doc = JsonDocument.Parse(json);

        doc.RootElement
            .GetProperty("Punchh")
            .GetProperty("BaseUrl")
            .GetString()
            .Should().BeEmpty(because:
                "Punchh:BaseUrl must be empty in the example file so MockPunchhService " +
                "is the default — real credentials require certification first");
    }

    [Fact]
    public void AppSettingsExample_EmailSmtpHost_IsEmpty()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..",
            "PFChangs.Api", "appsettings.Example.json");

        var json = File.ReadAllText(Path.GetFullPath(path));
        var doc = JsonDocument.Parse(json);

        doc.RootElement
            .GetProperty("Email")
            .GetProperty("SmtpHost")
            .GetString()
            .Should().BeEmpty(because:
                "Email:SmtpHost must be empty in the example file so NullEmailService " +
                "is the default — real SMTP requires explicit opt-in");
    }
}
