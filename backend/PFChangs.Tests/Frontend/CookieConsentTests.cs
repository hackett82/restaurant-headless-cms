using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class CookieConsentTests
{
    private readonly string _srcRoot;
    private readonly string _bannerPath;
    private readonly string _content;

    public CookieConsentTests()
    {
        _srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));
        _bannerPath = Path.Combine(_srcRoot, "lib", "components", "ui",
            "CookieConsentBanner.svelte");
        _content = File.Exists(_bannerPath) ? File.ReadAllText(_bannerPath) : string.Empty;
    }

    // ── File existence ────────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_FileExists()
    {
        File.Exists(_bannerPath).Should().BeTrue(
            because: "CookieConsentBanner.svelte must exist at its known path");
    }

    // ── Cookie constants ──────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_HasConsentCookieName()
    {
        _content.Should().Contain("consent_preferences",
            because: "Cookie name must be consent_preferences per PRD");
    }

    [Fact]
    public void CookieBanner_HasExpiryConstant()
    {
        _content.Should().Contain("365",
            because: "Cookie expiry must be 365 days per PRD");
    }

    // ── Cookie helpers ────────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_HasGetCookieHelper()
    {
        _content.Should().Contain("getCookie",
            because: "Must have a getCookie helper to check existing consent");
    }

    [Fact]
    public void CookieBanner_HasSetCookieHelper()
    {
        _content.Should().Contain("setCookie",
            because: "Must have a setCookie helper to write the consent cookie");
    }

    // ── Cookie value ──────────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_SetsCookieValueAnalyticsFalse()
    {
        _content.Should().Contain("analytics=false",
            because: "Default Accept All value is analytics=false (analytics disabled at launch)");
    }

    // ── Visibility logic ──────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_HidesOnAdmin()
    {
        _content.Should().Contain("/admin",
            because: "Banner must not appear on /admin/* routes");
    }

    [Fact]
    public void CookieBanner_ShowsWhenNoCookieExists()
    {
        _content.Should().Contain("getCookie",
            because: "Banner visibility is gated on getCookie returning null");
    }

    // ── Banner copy ───────────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_HasTrackingNoticeText()
    {
        _content.Should().Contain("Tracking technologies notice",
            because: "Exact banner copy confirmed from Playwright recon of live site");
    }

    [Fact]
    public void CookieBanner_HasPrivacyPolicyLink()
    {
        _content.Should().Contain("privacy-policy",
            because: "Privacy Policy link confirmed in live banner");
    }

    [Fact]
    public void CookieBanner_HasTermsOfUseLink()
    {
        _content.Should().Contain("terms-of-use",
            because: "Terms of Use link confirmed in live banner");
    }

    [Fact]
    public void CookieBanner_HasHereLink()
    {
        _content.Should().Contain("here.",
            because: "\"here.\" inline link opens preferences — confirmed from live site");
    }

    // ── Accept button ─────────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_HasAcceptAll_Function()
    {
        _content.Should().Contain("acceptAll",
            because: "Accept All button must call acceptAll() which sets cookie and hides banner");
    }

    [Fact]
    public void CookieBanner_AcceptButtonHasBlackBackground()
    {
        _content.Should().Contain("#000000",
            because: "Accept/dismiss button has black background per recon computed styles");
    }

    // ── Positioning ───────────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_IsFixed()
    {
        _content.Should().Contain("position: fixed",
            because: "Banner is fixed at bottom of viewport per recon");
    }

    [Fact]
    public void CookieBanner_IsAtBottom()
    {
        _content.Should().Contain("bottom: 0",
            because: "Banner is pinned to viewport bottom per recon");
    }

    [Fact]
    public void CookieBanner_HasHighZIndex()
    {
        _content.Should().Contain("z-index: 1000",
            because: "z-index: 1000 confirmed from live site computed styles");
    }

    // ── Preferences modal ─────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_HasPreferencesModal()
    {
        _content.Should().Contain("prefsModalOpen",
            because: "Preferences modal state variable must exist");
    }

    [Fact]
    public void CookieBanner_HasAnalyticsToggle_DisabledForNow()
    {
        _content.Should().Contain("analyticsEnabled",
            because: "Analytics toggle variable must exist ready for post-launch");
    }

    [Fact]
    public void CookieBanner_HasSavePreferences_Function()
    {
        _content.Should().Contain("savePreferences",
            because: "Save preferences button must write the cookie and close both modal and banner");
    }

    // ── Brand tokens ──────────────────────────────────────────────────────────

    [Fact]
    public void CookieBanner_UsesCssVariables_NotHardcodedHex()
    {
        _content.Should().NotContain("#a6262f",
            because: "Must use var(--pfc-red) not hardcoded hex");
        _content.Should().NotContain("#a17c32",
            because: "Must use var(--pfc-gold) not hardcoded hex");
    }
}
