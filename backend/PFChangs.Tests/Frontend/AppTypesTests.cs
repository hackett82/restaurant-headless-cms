using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class AppTypesTests
{
    private readonly string _appDtsPath;
    private readonly string _apiTypesPath;
    private readonly string _authTypesPath;

    public AppTypesTests()
    {
        var root = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", ".."));

        _appDtsPath    = Path.Combine(root, "frontend", "src", "app.d.ts");
        _apiTypesPath  = Path.Combine(root, "frontend", "src", "lib", "types", "api.ts");
        _authTypesPath = Path.Combine(root, "frontend", "src", "lib", "types", "auth.ts");
    }

    [Fact]
    public void AppDts_FileExists()
    {
        File.Exists(_appDtsPath).Should().BeTrue(
            because: "app.d.ts must exist for SvelteKit ambient types");
    }

    [Fact]
    public void AppDts_DefinesLocalsUser()
    {
        var content = File.ReadAllText(_appDtsPath);
        content.Should().Contain("interface Locals",
            because: "App.Locals must be defined for locals.user to be typed");
        content.Should().Contain("user:",
            because: "App.Locals must include the user property");
        content.Should().Contain("token:",
            because: "App.Locals must include the token property for JWT forwarding");
        content.Should().Contain("previewMode:",
            because: "App.Locals must include previewMode for content preview");
    }

    [Fact]
    public void AppDts_DefinesAllFourRoles()
    {
        var content = File.ReadAllText(_appDtsPath);
        content.Should().Contain("SuperAdmin")
            .And.Contain("ContentEditor")
            .And.Contain("LocationManager")
            .And.Contain("Viewer",
                because: "All four roles from the PRD must be defined in the type");
    }

    [Fact]
    public void ApiTypes_DefinesApiResponse()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("interface ApiResponse",
            because: "ApiResponse<T> must be defined to match the .NET envelope");
        content.Should().Contain("success:")
            .And.Contain("data:")
            .And.Contain("errors:",
                because: "All three envelope fields must be present and camelCase");
    }

    [Fact]
    public void ApiTypes_DefinesApiError()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("class ApiError extends Error",
            because: "ApiError must be a typed class so catch blocks can check instanceof");
    }

    [Fact]
    public void ApiTypes_DefinesAllSixHeroFields()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("heroHeadline:")
            .And.Contain("heroSubheading:")
            .And.Contain("heroCTAPrimaryText:")
            .And.Contain("heroCTAPrimaryUrl:")
            .And.Contain("heroCTASecondaryText:")
            .And.Contain("heroCTASecondaryUrl:",
                because: "PageDto must include all six hero fields added to the Page entity");
    }

    [Fact]
    public void AuthTypes_DefinesJwtPayload()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("interface JwtPayload",
            because: "JwtPayload must be typed for hooks.server.ts to decode the JWT safely");
    }
}
