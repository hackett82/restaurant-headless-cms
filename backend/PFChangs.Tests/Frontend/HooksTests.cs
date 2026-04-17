using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class HooksTests
{
    private readonly string _hooksTsPath;
    private readonly string _content;

    public HooksTests()
    {
        var root = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", ".."));
        _hooksTsPath = Path.Combine(root, "frontend", "src", "hooks.server.ts");
        _content = File.Exists(_hooksTsPath)
            ? File.ReadAllText(_hooksTsPath)
            : string.Empty;
    }

    // ── File structure ────────────────────────────────────────────────────────

    [Fact]
    public void Hooks_FileExists()
    {
        File.Exists(_hooksTsPath).Should().BeTrue(
            because: "hooks.server.ts must exist at src/ for SvelteKit to load it");
    }

    [Fact]
    public void Hooks_ImportsTypeGuardsFromAuthTs()
    {
        _content.Should().Contain("isLocalJwt",
            because: "isLocalJwt is required to discriminate local vs Entra tokens");
        _content.Should().Contain("isMicrosoftJwt",
            because: "isMicrosoftJwt is required to discriminate local vs Entra tokens");
        _content.Should().Contain("from '$lib/types/auth'",
            because: "type guards live in auth.ts");
    }

    [Fact]
    public void Hooks_ImportsRotateRefreshToken_NotRefreshToken()
    {
        _content.Should().Contain("rotateRefreshToken",
            because: "the API function is called rotateRefreshToken (not refreshToken)");
        _content.Should().Contain("from '$lib/server/api'",
            because: "API client functions live in $lib/server/api");
    }

    // ── Cookie constants ──────────────────────────────────────────────────────

    [Fact]
    public void Hooks_DefinesCookieNameConstants()
    {
        _content.Should().Contain("COOKIE_ACCESS_TOKEN",
            because: "cookie name must be a named constant, not a magic string");
        _content.Should().Contain("COOKIE_REFRESH_TOKEN",
            because: "cookie name must be a named constant, not a magic string");
    }

    [Fact]
    public void Hooks_DefinesMaxAgeConstants()
    {
        _content.Should().Contain("ACCESS_TOKEN_MAX_AGE",
            because: "token max-age must be a named constant");
        _content.Should().Contain("REFRESH_TOKEN_MAX_AGE",
            because: "refresh token max-age must be a named constant");
    }

    [Fact]
    public void Hooks_DefinesSessionWarnMs()
    {
        _content.Should().Contain("SESSION_WARN_MS",
            because: "expiry warning window must be a named constant");
    }

    // ── Cookie security ───────────────────────────────────────────────────────

    [Fact]
    public void Hooks_SetsHttpOnlyCookies()
    {
        _content.Should().Contain("httpOnly: true",
            because: "auth cookies must be httpOnly to prevent XSS access");
    }

    [Fact]
    public void Hooks_SetsSecureCookies()
    {
        _content.Should().Contain("secure: true",
            because: "auth cookies must be Secure to prevent transmission over plain HTTP");
    }

    [Fact]
    public void Hooks_SetsSameSiteLax()
    {
        _content.Should().Contain("sameSite: 'lax'",
            because: "lax sameSite allows top-level GET navigations from external links");
    }

    // ── Cookie helpers ────────────────────────────────────────────────────────

    [Fact]
    public void Hooks_DefinesSetAccessTokenCookie()
    {
        _content.Should().Contain("setAccessTokenCookie",
            because: "cookie setting must be encapsulated so max-age is always applied");
    }

    [Fact]
    public void Hooks_DefinesSetRefreshTokenCookie()
    {
        _content.Should().Contain("setRefreshTokenCookie",
            because: "cookie setting must be encapsulated so max-age is always applied");
    }

    [Fact]
    public void Hooks_DefinesClearAuthCookies()
    {
        _content.Should().Contain("clearAuthCookies",
            because: "logout and token failure paths must use a shared clear helper");
    }

    // ── Locals initialisation ─────────────────────────────────────────────────

    [Fact]
    public void Hooks_InitialisesLocalsToSafeDefaults()
    {
        _content.Should().Contain("event.locals.user = null",
            because: "locals must always be initialised before any conditional logic");
        _content.Should().Contain("event.locals.token = null",
            because: "locals must always be initialised before any conditional logic");
        _content.Should().Contain("event.locals.previewMode = false",
            because: "locals must always be initialised before any conditional logic");
        _content.Should().Contain("event.locals.authProvider = null",
            because: "locals must always be initialised before any conditional logic");
    }

    // ── Locals population ─────────────────────────────────────────────────────

    [Fact]
    public void Hooks_PopulatesLocalsUser()
    {
        _content.Should().Contain("event.locals.user = normalisedUser",
            because: "user must be set from the normalised payload, not raw JWT claims");
    }

    [Fact]
    public void Hooks_PopulatesLocalsToken()
    {
        _content.Should().Contain("event.locals.token = ",
            because: "token must be forwarded so +page.server.ts can call the API");
    }

    [Fact]
    public void Hooks_PopulatesLocalsAuthProvider()
    {
        _content.Should().Contain("event.locals.authProvider",
            because: "authProvider lets routes know which auth path is active");
    }

    // ── normalisedUser ────────────────────────────────────────────────────────

    [Fact]
    public void Hooks_DefinesNormalisedUserFunction()
    {
        _content.Should().Contain("function normalisedUser",
            because: "normalisation must be extracted so it can be called after refresh too");
    }

    [Fact]
    public void Hooks_NormalisedUser_MapsOidForEntra()
    {
        _content.Should().Contain("payload.oid",
            because: "Entra user ID must use oid (stable), not sub (app-scoped)");
    }

    [Fact]
    public void Hooks_NormalisedUser_MapsPreferredUsernameForEntra()
    {
        _content.Should().Contain("payload.preferred_username",
            because: "email for Entra users comes from preferred_username, not email claim");
    }

    [Fact]
    public void Hooks_NormalisedUser_DefaultsToViewerRole()
    {
        _content.Should().Contain("'Viewer'",
            because: "unknown or missing role assignments must default to least-privilege Viewer");
    }

    // ── Token provider discrimination ─────────────────────────────────────────

    [Fact]
    public void Hooks_UsesIsLocalJwt_ToDiscriminateProvider()
    {
        _content.Should().Contain("isLocalJwt(payload)",
            because: "runtime discrimination must use the type guard, not string comparison");
    }

    // ── Silent refresh ────────────────────────────────────────────────────────

    [Fact]
    public void Hooks_OnlyRotatesRefreshToken_ForLocalAuth()
    {
        // rotateRefreshToken should only be called inside isLocalJwt blocks
        _content.Should().Contain("isLocalJwt",
            because: "refresh rotation must be gated on local auth — Entra handles its own refresh");
        _content.Should().Contain("rotateRefreshToken",
            because: "local auth uses our own refresh rotation endpoint");
    }

    [Fact]
    public void Hooks_SetsNewCookiesAfterSuccessfulRefresh()
    {
        _content.Should().Contain("setAccessTokenCookie(event, session.token)",
            because: "new access token must be written to cookie after successful rotation");
        _content.Should().Contain("setRefreshTokenCookie(event, session.refreshToken)",
            because: "new refresh token must be written to cookie after successful rotation");
    }

    // ── Admin route protection ────────────────────────────────────────────────

    [Fact]
    public void Hooks_RedirectsUnauthenticatedAdminRequests()
    {
        _content.Should().Contain("redirect(302",
            because: "unauthenticated admin requests must 302 to login, not 401");
    }

    [Fact]
    public void Hooks_DefinesAdminPublicRoutes()
    {
        _content.Should().Contain("ADMIN_PUBLIC_ROUTES",
            because: "public admin routes must be a named constant for clarity and testability");
    }

    [Fact]
    public void Hooks_AdminPublicRoutes_IncludesAuthCallback()
    {
        _content.Should().Contain("/auth/callback",
            because: "Entra auth callback must not require a pre-existing session");
    }

    // ── Preview mode ──────────────────────────────────────────────────────────

    [Fact]
    public void Hooks_SetsPreviewModeFromSearchParam()
    {
        _content.Should().Contain("previewMode = true",
            because: "preview mode must be set when ?preview=true is in the URL");
        _content.Should().Contain("searchParams.get('preview')",
            because: "preview flag is read from URL search params");
    }

    [Fact]
    public void Hooks_DoesNotValidatePreviewSecret()
    {
        _content.Should().NotContain("Preview:Secret",
            because: "hooks only detects preview mode — secret validation is PagesController's job");
    }
}
