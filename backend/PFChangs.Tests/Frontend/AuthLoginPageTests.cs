using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class AuthLoginPageTests
{
    private readonly string _srcRoot;
    private readonly string _serverPath;
    private readonly string _pagePath;
    private readonly string _serverContent;
    private readonly string _pageContent;

    public AuthLoginPageTests()
    {
        _srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));

        _serverPath = Path.Combine(_srcRoot, "routes", "admin", "login", "+page.server.ts");
        _pagePath   = Path.Combine(_srcRoot, "routes", "admin", "login", "+page.svelte");

        _serverContent = File.Exists(_serverPath) ? File.ReadAllText(_serverPath) : string.Empty;
        _pageContent   = File.Exists(_pagePath)   ? File.ReadAllText(_pagePath)   : string.Empty;
    }

    [Fact]
    public void LoginPage_ServerFileExists() =>
        File.Exists(_serverPath).Should().BeTrue();

    [Fact]
    public void LoginPage_SvelteFileExists() =>
        File.Exists(_pagePath).Should().BeTrue();

    [Fact]
    public void LoginPage_Server_ReadsRedirectToParam() =>
        _serverContent.Should().Contain("redirectTo",
            because: "login must redirect to the originally requested page after success");

    [Fact]
    public void LoginPage_Server_SetsAccessTokenCookie() =>
        _serverContent.Should().Contain("access_token",
            because: "access token must be stored in an httpOnly cookie server-side");

    [Fact]
    public void LoginPage_Server_SetsRefreshTokenCookie() =>
        _serverContent.Should().Contain("refresh_token",
            because: "refresh token must be stored in an httpOnly cookie server-side");

    [Fact]
    public void LoginPage_HasEmailInput() =>
        _pageContent.Should().Contain("type=\"email\"",
            because: "login form must have an email input");

    [Fact]
    public void LoginPage_HasPasswordInput() =>
        _pageContent.Should().Contain("type=\"password\"",
            because: "login form must have a password input");

    [Fact]
    public void LoginPage_HasPageMeta() =>
        _pageContent.Should().Contain("PageMeta",
            because: "every public route must include PageMeta for noindex");

    [Fact]
    public void LoginPage_HasMicrosoftButton() =>
        _pageContent.Should().Contain("Sign in with Microsoft",
            because: "login page must render Microsoft SSO button when Entra is configured");
}
