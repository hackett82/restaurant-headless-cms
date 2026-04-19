using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class AuthCallbackPageTests
{
    private readonly string _srcRoot;
    private readonly string _serverPath;
    private readonly string _pagePath;
    private readonly string _serverContent;
    private readonly string _pageContent;

    public AuthCallbackPageTests()
    {
        _srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));

        _serverPath = Path.Combine(_srcRoot, "routes", "auth", "callback", "+page.server.ts");
        _pagePath   = Path.Combine(_srcRoot, "routes", "auth", "callback", "+page.svelte");

        _serverContent = File.Exists(_serverPath) ? File.ReadAllText(_serverPath) : string.Empty;
        _pageContent   = File.Exists(_pagePath)   ? File.ReadAllText(_pagePath)   : string.Empty;
    }

    [Fact]
    public void CallbackPage_ServerFileExists() =>
        File.Exists(_serverPath).Should().BeTrue();

    [Fact]
    public void CallbackPage_SvelteFileExists() =>
        File.Exists(_pagePath).Should().BeTrue();

    [Fact]
    public void CallbackPage_Server_ReadsCodeFromUrl() =>
        _serverContent.Should().Contain("url.searchParams.get('code')",
            because: "callback must extract the authorisation code from the Microsoft redirect URL");

    [Fact]
    public void CallbackPage_Server_RedirectsAfterSuccess() =>
        _serverContent.Should().Contain("redirect(302",
            because: "callback must redirect to the original destination after setting cookies");

    [Fact]
    public void CallbackPage_Server_HandlesErrorParam() =>
        _serverContent.Should().Contain("error",
            because: "callback must handle the error param Microsoft sends when sign-in fails");

    [Fact]
    public void CallbackPage_HasPageMeta() =>
        _pageContent.Should().Contain("PageMeta",
            because: "callback page must include PageMeta for noindex");
}
