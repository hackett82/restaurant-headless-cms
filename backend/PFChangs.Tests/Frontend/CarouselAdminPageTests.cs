using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class CarouselAdminPageTests
{
    private readonly string _srcRoot;
    private readonly string _serverPath;
    private readonly string _pagePath;
    private readonly string _homeServerPath;
    private readonly string _serverContent;
    private readonly string _pageContent;
    private readonly string _homeServerContent;

    public CarouselAdminPageTests()
    {
        _srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));

        _serverPath     = Path.Combine(_srcRoot, "routes", "admin", "carousel", "+page.server.ts");
        _pagePath       = Path.Combine(_srcRoot, "routes", "admin", "carousel", "+page.svelte");
        _homeServerPath = Path.Combine(_srcRoot, "routes", "+page.server.ts");

        _serverContent     = File.Exists(_serverPath)     ? File.ReadAllText(_serverPath)     : string.Empty;
        _pageContent       = File.Exists(_pagePath)       ? File.ReadAllText(_pagePath)       : string.Empty;
        _homeServerContent = File.Exists(_homeServerPath) ? File.ReadAllText(_homeServerPath) : string.Empty;
    }

    // ── File existence ────────────────────────────────────────────────────────

    [Fact]
    public void CarouselAdminPage_ServerFileExists()
    {
        File.Exists(_serverPath).Should().BeTrue(
            because: "admin/carousel/+page.server.ts must load all slides server-side");
    }

    [Fact]
    public void CarouselAdminPage_SvelteFileExists()
    {
        File.Exists(_pagePath).Should().BeTrue(
            because: "admin/carousel/+page.svelte must exist");
    }

    // ── Server load ───────────────────────────────────────────────────────────

    [Fact]
    public void CarouselAdminPage_Server_CallsFetchCarouselSlides()
    {
        _serverContent.Should().Contain("fetchCarouselSlides",
            because: "load must call fetchCarouselSlides() to get all 8 slots for the admin UI");
    }

    [Fact]
    public void CarouselAdminPage_Server_HasSaveSlideAction()
    {
        _serverContent.Should().Contain("saveSlide",
            because: "each slide form POSTs to ?/saveSlide — the action must be defined");
    }

    [Fact]
    public void CarouselAdminPage_Server_CallsUpdateCarouselSlide()
    {
        _serverContent.Should().Contain("updateCarouselSlide",
            because: "saveSlide action must call the typed updateCarouselSlide() API function");
    }

    [Fact]
    public void CarouselAdminPage_Server_ReadsSlotIndex()
    {
        _serverContent.Should().Contain("slotIndex",
            because: "each form submission identifies which slot to update via slotIndex");
    }

    [Fact]
    public void CarouselAdminPage_Server_ReadsTextPlacement()
    {
        _serverContent.Should().Contain("textPlacement",
            because: "textPlacement must be read from form data and forwarded to the API");
    }

    [Fact]
    public void CarouselAdminPage_Server_ReadsButtonPlacement()
    {
        _serverContent.Should().Contain("buttonPlacement",
            because: "buttonPlacement must be read from form data and forwarded to the API");
    }

    [Fact]
    public void CarouselAdminPage_Server_ReadsIsEnabled()
    {
        _serverContent.Should().Contain("isEnabled",
            because: "the enable/disable toggle must be persisted on save");
    }

    // ── Page structure ────────────────────────────────────────────────────────

    [Fact]
    public void CarouselAdminPage_HasPageMeta()
    {
        _pageContent.Should().Contain("PageMeta",
            because: "every admin route must include PageMeta noindex");
    }

    [Fact]
    public void CarouselAdminPage_HasAdminPageHead()
    {
        _pageContent.Should().Contain("AdminPageHead",
            because: "admin pages must use AdminPageHead for consistent back-link and sign-out");
    }

    [Fact]
    public void CarouselAdminPage_HasTabBar()
    {
        _pageContent.Should().Contain("tab-bar",
            because: "the 8 slides are navigated via a tab bar — each slide is a tab");
    }

    [Fact]
    public void CarouselAdminPage_HasTabPanel()
    {
        _pageContent.Should().Contain("tab-panel",
            because: "each slide's edit form is rendered in a tab panel");
    }

    [Fact]
    public void CarouselAdminPage_HasActiveTabState()
    {
        _pageContent.Should().Contain("activeTab",
            because: "a reactive $state variable must track which tab is currently visible");
    }

    [Fact]
    public void CarouselAdminPage_HasTextPlacementDropdown()
    {
        _pageContent.Should().Contain("textPlacement",
            because: "each slide has a Text Placement dropdown (TopLeft/TopCenter/TopRight)");
    }

    [Fact]
    public void CarouselAdminPage_HasButtonPlacementRadios()
    {
        _pageContent.Should().Contain("buttonPlacement",
            because: "each slide has a Primary Button Placement radio group (Left/Center/Right)");
    }

    [Fact]
    public void CarouselAdminPage_SecondaryButtonHint_ExplainsBlankBehaviour()
    {
        _pageContent.Should().Contain("blank",
            because: "helper text must explain that leaving secondary text blank hides the button");
    }

    [Fact]
    public void CarouselAdminPage_HasEnableToggle()
    {
        _pageContent.Should().Contain("isEnabled",
            because: "each slide has an enable/disable toggle wired to the isEnabled field");
    }

    [Fact]
    public void CarouselAdminPage_TabIndicatorShowsEnabledState()
    {
        _pageContent.Should().Contain("tab-indicator",
            because: "each tab has a dot indicator showing the slide's enabled/disabled state");
    }

    [Fact]
    public void CarouselAdminPage_HeroHeadlineHasFieldHint()
    {
        _pageContent.Should().Contain("field-hint",
            because: "Hero Headline must have a field-hint to align visually with Text Placement label");
    }

    // ── Homepage server — carousel integration ────────────────────────────────

    [Fact]
    public void HomepageServer_CallsFetchEnabledCarouselSlides()
    {
        _homeServerContent.Should().Contain("fetchEnabledCarouselSlides",
            because: "homepage must fetch only enabled slides from the API for rendering");
    }

    [Fact]
    public void HomepageServer_ReturnsCarouselSlidesInPageData()
    {
        _homeServerContent.Should().Contain("carouselSlides",
            because: "the load function must return carouselSlides so +page.svelte can render them");
    }

    [Fact]
    public void HomepageServer_LoadsCarouselInParallelWithPage()
    {
        _homeServerContent.Should().Contain("Promise.all",
            because: "carousel slides should be fetched in parallel with page/promotions for performance");
    }
}
