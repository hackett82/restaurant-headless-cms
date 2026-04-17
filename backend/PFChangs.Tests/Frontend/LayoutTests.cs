using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class LayoutTests
{
    private readonly string _srcRoot;
    private readonly string _layoutServerPath;
    private readonly string _layoutSveltePath;
    private readonly string _navPath;
    private readonly string _footerPath;
    private readonly string _bannerPath;

    public LayoutTests()
    {
        var root = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", ".."));
        _srcRoot = Path.Combine(root, "frontend", "src");

        _layoutServerPath = Path.Combine(
            _srcRoot, "routes", "+layout.server.ts");
        _layoutSveltePath = Path.Combine(
            _srcRoot, "routes", "+layout.svelte");
        _navPath = Path.Combine(
            _srcRoot, "lib", "components", "ui", "Nav.svelte");
        _footerPath = Path.Combine(
            _srcRoot, "lib", "components", "ui", "Footer.svelte");
        _bannerPath = Path.Combine(
            _srcRoot, "lib", "components",
            "ui", "CookieConsentBanner.svelte");
    }

    // ── Layout server ─────────────────────────────────────────────────────────

    [Fact]
    public void LayoutServer_FileExists()
    {
        File.Exists(_layoutServerPath).Should().BeTrue(
            because: "+layout.server.ts must exist to populate auth state");
    }

    [Fact]
    public void LayoutServer_ExposesUser()
    {
        var content = File.ReadAllText(_layoutServerPath);
        content.Should().Contain("locals.user",
            because: "Nav needs user to render auth-aware links");
    }

    [Fact]
    public void LayoutServer_ExposesPreviewMode()
    {
        var content = File.ReadAllText(_layoutServerPath);
        content.Should().Contain("previewMode",
            because: "Layout needs previewMode to show the preview banner");
    }

    [Fact]
    public void LayoutServer_ExposesAuthProvider()
    {
        var content = File.ReadAllText(_layoutServerPath);
        content.Should().Contain("authProvider",
            because: "Layout exposes authProvider so pages can show the " +
                     "correct logout flow for the active auth provider");
    }

    // ── Layout svelte ─────────────────────────────────────────────────────────

    [Fact]
    public void Layout_FileExists()
    {
        File.Exists(_layoutSveltePath).Should().BeTrue();
    }

    [Fact]
    public void Layout_ImportsAppCss()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("app.css",
            because: "Root layout must import app.css so brand tokens are " +
                     "available on every page");
    }

    [Fact]
    public void Layout_RendersNavComponent()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("<Nav",
            because: "Nav must render on every public and admin page");
    }

    [Fact]
    public void Layout_PassesUserToNav()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("user={data.user}",
            because: "Nav needs the user prop to render auth-aware links");
    }

    [Fact]
    public void Layout_RendersFooter()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("<Footer");
    }

    [Fact]
    public void Layout_RendersCookieConsentBanner()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("CookieConsentBanner",
            because: "Cookie consent must appear on every page");
    }

    [Fact]
    public void Layout_RendersPreviewBanner_Conditionally()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("previewMode",
            because: "Preview banner must only render when previewMode is true");
        content.Should().Contain("Close preview",
            because: "Preview banner must include a close link per PRD Section 10.4");
    }

    [Fact]
    public void Layout_HasMainLandmark()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("<main",
            because: "Page content must be wrapped in a main landmark for accessibility");
        content.Should().Contain("id=\"main-content\"",
            because: "main element needs an id for skip-navigation links");
    }

    [Fact]
    public void Layout_HasPreviewBannerAriaLabel()
    {
        var content = File.ReadAllText(_layoutSveltePath);
        content.Should().Contain("aria-label",
            because: "Preview banner region must have an aria-label for screen readers");
    }

    // ── Nav component ─────────────────────────────────────────────────────────

    [Fact]
    public void Nav_FileExists()
    {
        File.Exists(_navPath).Should().BeTrue();
    }

    [Fact]
    public void Nav_AcceptsUserProp()
    {
        var content = File.ReadAllText(_navPath);
        content.Should().Contain("user",
            because: "Nav must accept user prop for auth-aware rendering");
    }

    [Fact]
    public void Nav_DoesNotIncludeOffersLink()
    {
        var content = File.ReadAllText(_navPath);
        content.Should().NotContain("href=\"/offers\"",
            because: "Offers link is absent from live pfchangs.com DOM per recon");
    }

    [Fact]
    public void Nav_DoesNotIncludeBeveragesLink()
    {
        var content = File.ReadAllText(_navPath);
        content.Should().NotContain("href=\"/beverages\"",
            because: "Beverages link is absent from live pfchangs.com DOM per recon");
    }

    [Fact]
    public void Nav_HasTransparentHeader()
    {
        var content = File.ReadAllText(_navPath);
        content.Should().Contain("header",
            because: "Header element must be present and transparent per recon");
    }

    [Fact]
    public void Nav_HasBlackNavBackground()
    {
        var content = File.ReadAllText(_navPath);
        content.Should().Contain("#000000",
            because: "Nav child background is #000000 per confirmed recon — " +
                     "NOT the header element");
    }

    [Fact]
    public void Nav_ShowsAdminLink_ForElevatedRoles()
    {
        var content = File.ReadAllText(_navPath);
        content.Should().Contain("admin",
            because: "Admin link must appear for SuperAdmin and ContentEditor roles");
    }

    // ── Footer component ──────────────────────────────────────────────────────

    [Fact]
    public void Footer_FileExists()
    {
        File.Exists(_footerPath).Should().BeTrue();
    }

    [Fact]
    public void Footer_IncludesPrivacyPolicyLink()
    {
        var content = File.ReadAllText(_footerPath);
        content.Should().Contain("/privacy-policy",
            because: "Privacy Policy page is seeded and must be linked from footer");
    }

    [Fact]
    public void Footer_IncludesCookiePolicyLink()
    {
        var content = File.ReadAllText(_footerPath);
        content.Should().Contain("/cookie-policy",
            because: "Cookie Policy page is seeded and must be linked from footer");
    }

    [Fact]
    public void Footer_IncludesTermsLink()
    {
        var content = File.ReadAllText(_footerPath);
        content.Should().Contain("/terms-of-use",
            because: "Terms of Use page is seeded and must be linked from footer");
    }

    [Fact]
    public void Footer_HasAlsoOfInterestBar()
    {
        var content = File.ReadAllText(_footerPath);
        content.Should().Contain("interest",
            because: "'Also of interest' link bar confirmed above footer " +
                     "columns in recon/homepage-notes.md");
    }

    // ── CookieConsentBanner placeholder ──────────────────────────────────────

    [Fact]
    public void CookieBanner_FileExists()
    {
        File.Exists(_bannerPath).Should().BeTrue(
            because: "Placeholder must exist so the layout import does not fail");
    }
}
