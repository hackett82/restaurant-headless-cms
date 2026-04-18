using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class SeedStatusPageTests
{
    private readonly string _srcRoot;
    private readonly string _serverPath;
    private readonly string _pagePath;
    private readonly string _serverContent;
    private readonly string _pageContent;

    public SeedStatusPageTests()
    {
        _srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));

        _serverPath = Path.Combine(_srcRoot, "routes", "admin", "seed-status", "+page.server.ts");
        _pagePath   = Path.Combine(_srcRoot, "routes", "admin", "seed-status", "+page.svelte");

        _serverContent = File.Exists(_serverPath) ? File.ReadAllText(_serverPath) : string.Empty;
        _pageContent   = File.Exists(_pagePath)   ? File.ReadAllText(_pagePath)   : string.Empty;
    }

    // ── File existence ────────────────────────────────────────────────────────

    [Fact]
    public void SeedStatusPage_ServerFileExists()
    {
        File.Exists(_serverPath).Should().BeTrue(
            because: "seed-status/+page.server.ts must load status server-side");
    }

    [Fact]
    public void SeedStatusPage_SvelteFileExists()
    {
        File.Exists(_pagePath).Should().BeTrue(
            because: "seed-status/+page.svelte must exist");
    }

    // ── Server load ───────────────────────────────────────────────────────────

    [Fact]
    public void SeedStatusPage_Server_CallsFetchSeedStatus()
    {
        _serverContent.Should().Contain("fetchSeedStatus",
            because: "load must call the typed fetchSeedStatus() API client");
    }

    [Fact]
    public void SeedStatusPage_Server_HasFillAction()
    {
        _serverContent.Should().Contain("triggerSeedFill",
            because: "fill form action must call triggerSeedFill()");
    }

    [Fact]
    public void SeedStatusPage_Server_RedirectsWhenNoToken()
    {
        _serverContent.Should().Contain("redirect",
            because: "unauthenticated users must be redirected to login");
    }

    // ── Page structure ────────────────────────────────────────────────────────

    [Fact]
    public void SeedStatusPage_HasPageMeta()
    {
        _pageContent.Should().Contain("PageMeta",
            because: "every admin route must include PageMeta for noindex");
    }

    [Fact]
    public void SeedStatusPage_ShowsProductionLock()
    {
        _pageContent.Should().Contain("Production",
            because: "page must warn when running in production and disable fill");
    }

    [Fact]
    public void SeedStatusPage_UsesConfirmModal()
    {
        _pageContent.Should().Contain("ConfirmModal",
            because: "destructive fill action must be confirmed via ConfirmModal");
    }
}
