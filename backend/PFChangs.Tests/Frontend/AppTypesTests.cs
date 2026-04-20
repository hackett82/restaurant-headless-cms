using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class AppTypesTests
{
    private readonly string _appDtsPath;
    private readonly string _apiTypesPath;
    private readonly string _authTypesPath;
    private readonly string _apiTsPath;

    public AppTypesTests()
    {
        var root = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", ".."));

        _appDtsPath    = Path.Combine(root, "frontend", "src", "app.d.ts");
        _apiTypesPath  = Path.Combine(root, "frontend", "src", "lib", "types", "api.ts");
        _authTypesPath = Path.Combine(root, "frontend", "src", "lib", "types", "auth.ts");
        _apiTsPath     = Path.Combine(root, "frontend", "src", "lib", "server", "api.ts");
    }

    // ─── app.d.ts ─────────────────────────────────────────────────────────────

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
    public void AppDts_HasAuthProvider_InLocals()
    {
        var content = File.ReadAllText(_appDtsPath);
        content.Should().Contain("authProvider:",
            because: "locals.authProvider lets downstream code know which auth " +
                     "path was used without re-decoding the token");
    }

    // ─── src/lib/types/api.ts ─────────────────────────────────────────────────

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

    // ─── src/lib/types/auth.ts ────────────────────────────────────────────────

    [Fact]
    public void AuthTypes_DefinesMicrosoftJwtPayload()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("interface MicrosoftJwtPayload",
            because: "Entra ID tokens use Microsoft claim names");
        content.Should().Contain("oid:",
            because: "oid is the stable AAD Object ID");
        content.Should().Contain("preferred_username:",
            because: "Microsoft uses preferred_username for the email claim");
        content.Should().Contain("roles?:",
            because: "App role assignments from AAD map to UserRole");
    }

    [Fact]
    public void AuthTypes_DefinesLocalJwtPayload()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("interface LocalJwtPayload",
            because: "Local dev/test auth uses our own JWT with different claims");
        content.Should().Contain("pfchangs-local",
            because: "iss='pfchangs-local' identifies local tokens in hooks.server.ts");
    }

    [Fact]
    public void AuthTypes_DefinesTypeGuards()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("isLocalJwt",
            because: "Type guard needed to discriminate token type at runtime");
        content.Should().Contain("isMicrosoftJwt",
            because: "Type guard needed to discriminate token type at runtime");
    }

    [Fact]
    public void AuthTypes_DefinesAuthConfigDto()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("interface AuthConfigDto",
            because: "Frontend reads this to decide which login UI to show");
        content.Should().Contain("localAuthEnabled:",
            because: "Flag controls whether email/password form is shown");
        content.Should().Contain("provider:",
            because: "Provider field tells the frontend which auth paths are active");
    }

    [Fact]
    public void AuthTypes_DefinesLocalSessionDto()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("interface LocalSessionDto",
            because: "POST /api/auth/login returns this when local auth is enabled");
    }

    [Fact]
    public void AuthTypes_DefinesAadSessionDto()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("interface AadSessionDto",
            because: "POST /api/auth/aad-callback returns this after Entra validation");
    }

    [Fact]
    public void AuthUser_HasAuthProviderField()
    {
        var content = File.ReadAllText(_authTypesPath);
        content.Should().Contain("authProvider:",
            because: "AuthUser must record which provider authenticated the user");
    }

    // ─── src/lib/server/api.ts ────────────────────────────────────────────────

    [Fact]
    public void ApiClient_HasLoginFunction_ForLocalAuth()
    {
        var content = File.ReadAllText(_apiTsPath);
        content.Should().Contain("export async function login(",
            because: "login() is needed for local dev/test auth");
    }

    [Fact]
    public void ApiClient_HasExchangeAadToken_ForEntraAuth()
    {
        var content = File.ReadAllText(_apiTsPath);
        content.Should().Contain("exchangeAadToken",
            because: "AAD callback exchange needed for Entra auth path");
    }

    [Fact]
    public void ApiClient_HasFetchAuthConfig()
    {
        var content = File.ReadAllText(_apiTsPath);
        content.Should().Contain("fetchAuthConfig",
            because: "Login page reads auth config to decide which UI to show");
    }

    [Fact]
    public void ApiClient_HasRotateRefreshToken()
    {
        var content = File.ReadAllText(_apiTsPath);
        content.Should().Contain("rotateRefreshToken",
            because: "Local auth uses refresh token rotation — renamed from refreshToken " +
                     "to make clear it only applies to local auth path");
    }

    // ─── CarouselSlideDto ─────────────────────────────────────────────────────

    [Fact]
    public void ApiTypes_DefinesCarouselSlideDto()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("interface CarouselSlideDto",
            because: "CarouselSlideDto must be defined to type carousel API responses");
    }

    [Fact]
    public void ApiTypes_CarouselSlideDto_HasCoreFields()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("slotIndex:")
            .And.Contain("isEnabled:")
            .And.Contain("heroHeadline:")
            .And.Contain("heroSubheading:",
                because: "CarouselSlideDto must include all core slide fields");
    }

    [Fact]
    public void ApiTypes_CarouselSlideDto_HasCtaFields()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("primaryCTAText:")
            .And.Contain("primaryCTAUrl:")
            .And.Contain("secondaryCTAText:")
            .And.Contain("secondaryCTAUrl:",
                because: "both primary and secondary CTA button fields must be present");
    }

    [Fact]
    public void ApiTypes_CarouselSlideDto_HasBackgroundFields()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("backgroundImageUrl:")
            .And.Contain("backgroundVideoUrl:",
                because: "slides support both image and video backgrounds — both fields required");
    }

    [Fact]
    public void ApiTypes_CarouselSlideDto_HasTextAndButtonPlacement()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("textPlacement:")
            .And.Contain("buttonPlacement:",
                because: "placement fields drive how text/buttons are positioned on the slide");
    }

    [Fact]
    public void ApiTypes_CarouselSlideDto_TextPlacement_IsUnionType()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("'TopLeft'")
            .And.Contain("'TopCenter'")
            .And.Contain("'TopRight'",
                because: "textPlacement must be a string union, not a plain string, " +
                         "to prevent invalid values reaching the homepage renderer");
    }

    [Fact]
    public void ApiTypes_CarouselSlideDto_ButtonPlacement_IsUnionType()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("'Left'")
            .And.Contain("'Center'")
            .And.Contain("'Right'",
                because: "buttonPlacement must be a string union to prevent invalid class bindings");
    }

    // ─── LtoSectionDto ────────────────────────────────────────────────────────

    [Fact]
    public void ApiTypes_DefinesLtoSectionDto()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("interface LtoSectionDto",
            because: "LtoSectionDto must be defined to type the section header API response");
    }

    [Fact]
    public void ApiTypes_LtoSectionDto_HasRequiredFields()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("title:")
            .And.Contain("subheadLine1:")
            .And.Contain("subheadLine2:",
                because: "LtoSectionDto must include all three editable header fields");
    }

    // ─── LtoItemDto ───────────────────────────────────────────────────────────

    [Fact]
    public void ApiTypes_DefinesLtoItemDto()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("interface LtoItemDto",
            because: "LtoItemDto must be defined to type the food item API response");
    }

    [Fact]
    public void ApiTypes_LtoItemDto_HasCoreFields()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("sortOrder:")
            .And.Contain("isEnabled:",
                because: "LtoItemDto must include sortOrder for tab ordering and isEnabled for visibility toggle");
    }

    [Fact]
    public void ApiTypes_LtoItemDto_HasUrlFields()
    {
        var content = File.ReadAllText(_apiTypesPath);
        content.Should().Contain("imageUrl:")
            .And.Contain("orderNowUrl:")
            .And.Contain("seeDetailsUrl:",
                because: "LtoItemDto must include all three URL fields matching the homepage card buttons");
    }
}
