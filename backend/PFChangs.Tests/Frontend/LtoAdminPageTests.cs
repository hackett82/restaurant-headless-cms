using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class LtoAdminPageTests
{
    private readonly string _srcRoot;
    private readonly string _serverPath;
    private readonly string _pagePath;
    private readonly string _homeServerPath;
    private readonly string _serverContent;
    private readonly string _pageContent;
    private readonly string _homeServerContent;

    public LtoAdminPageTests()
    {
        _srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));

        _serverPath     = Path.Combine(_srcRoot, "routes", "admin", "lto", "+page.server.ts");
        _pagePath       = Path.Combine(_srcRoot, "routes", "admin", "lto", "+page.svelte");
        _homeServerPath = Path.Combine(_srcRoot, "routes", "+page.server.ts");

        _serverContent     = File.Exists(_serverPath)     ? File.ReadAllText(_serverPath)     : string.Empty;
        _pageContent       = File.Exists(_pagePath)       ? File.ReadAllText(_pagePath)       : string.Empty;
        _homeServerContent = File.Exists(_homeServerPath) ? File.ReadAllText(_homeServerPath) : string.Empty;
    }

    // ── File existence ────────────────────────────────────────────────────────

    [Fact]
    public void LtoAdminPage_ServerFileExists()
    {
        File.Exists(_serverPath).Should().BeTrue(
            because: "admin/lto/+page.server.ts must load section + items server-side");
    }

    [Fact]
    public void LtoAdminPage_SvelteFileExists()
    {
        File.Exists(_pagePath).Should().BeTrue(
            because: "admin/lto/+page.svelte must exist");
    }

    // ── Server load ───────────────────────────────────────────────────────────

    [Fact]
    public void LtoAdminPage_Server_CallsFetchLtoSection()
    {
        _serverContent.Should().Contain("fetchLtoSection",
            because: "load must fetch the singleton LTO section header for editing");
    }

    [Fact]
    public void LtoAdminPage_Server_CallsFetchLtoItems()
    {
        _serverContent.Should().Contain("fetchLtoItems",
            because: "load must fetch all 8 LTO items for the admin tab editor");
    }

    [Fact]
    public void LtoAdminPage_Server_LoadsInParallel()
    {
        _serverContent.Should().Contain("Promise.all",
            because: "section and items should be fetched in parallel for performance");
    }

    // ── Server actions — saveSection ──────────────────────────────────────────

    [Fact]
    public void LtoAdminPage_Server_HasSaveSectionAction()
    {
        _serverContent.Should().Contain("saveSection",
            because: "section header form POSTs to ?/saveSection");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsTitleFromSectionForm()
    {
        _serverContent.Should().Contain("title",
            because: "saveSection action must read the title field from form data");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsSubheadLine1()
    {
        _serverContent.Should().Contain("subheadLine1",
            because: "saveSection action must read subheadLine1 from form data");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsSubheadLine2()
    {
        _serverContent.Should().Contain("subheadLine2",
            because: "saveSection action must read subheadLine2 from form data");
    }

    [Fact]
    public void LtoAdminPage_Server_CallsUpdateLtoSection()
    {
        _serverContent.Should().Contain("updateLtoSection",
            because: "saveSection must call the typed updateLtoSection() API function");
    }

    // ── Server actions — saveItem ─────────────────────────────────────────────

    [Fact]
    public void LtoAdminPage_Server_HasSaveItemAction()
    {
        _serverContent.Should().Contain("saveItem",
            because: "each item form POSTs to ?/saveItem");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsItemId()
    {
        _serverContent.Should().Contain("id",
            because: "saveItem must read the item id to target the correct LTO record");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsIsEnabled()
    {
        _serverContent.Should().Contain("isEnabled",
            because: "the enable/disable toggle must be persisted on save");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsImageUrl()
    {
        _serverContent.Should().Contain("imageUrl",
            because: "saveItem must read imageUrl from form data to update the dish photo");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsOrderNowUrl()
    {
        _serverContent.Should().Contain("orderNowUrl",
            because: "saveItem must read orderNowUrl for the Order Now button destination");
    }

    [Fact]
    public void LtoAdminPage_Server_ReadsSeeDetailsUrl()
    {
        _serverContent.Should().Contain("seeDetailsUrl",
            because: "saveItem must read seeDetailsUrl for the See Details button destination");
    }

    [Fact]
    public void LtoAdminPage_Server_CallsUpdateLtoItem()
    {
        _serverContent.Should().Contain("updateLtoItem",
            because: "saveItem must call the typed updateLtoItem() API function");
    }

    // ── Page structure ────────────────────────────────────────────────────────

    [Fact]
    public void LtoAdminPage_HasPageMeta()
    {
        _pageContent.Should().Contain("PageMeta",
            because: "every admin route must include PageMeta with noindex");
    }

    [Fact]
    public void LtoAdminPage_PageMeta_HasNoindex()
    {
        _pageContent.Should().Contain("noindex",
            because: "admin pages must not be indexed by search engines");
    }

    [Fact]
    public void LtoAdminPage_HasAdminPageHead()
    {
        _pageContent.Should().Contain("AdminPageHead",
            because: "admin pages must use AdminPageHead for consistent back-link and sign-out");
    }

    [Fact]
    public void LtoAdminPage_HasSectionHeaderForm()
    {
        _pageContent.Should().Contain("saveSection",
            because: "the section header form must POST to ?/saveSection");
    }

    [Fact]
    public void LtoAdminPage_HasTabBar()
    {
        _pageContent.Should().Contain("tab-bar",
            because: "the 8 items are navigated via a tab bar");
    }

    [Fact]
    public void LtoAdminPage_HasTabPanel()
    {
        _pageContent.Should().Contain("tab-panel",
            because: "each item's edit form is rendered in a tab panel");
    }

    [Fact]
    public void LtoAdminPage_HasActiveTabState()
    {
        _pageContent.Should().Contain("activeTab",
            because: "a reactive $state variable must track which item tab is visible");
    }

    [Fact]
    public void LtoAdminPage_HasTabIndicator()
    {
        _pageContent.Should().Contain("tab-indicator",
            because: "each tab has a dot indicator showing the item's enabled/disabled state");
    }

    [Fact]
    public void LtoAdminPage_HasIsEnabledToggle()
    {
        _pageContent.Should().Contain("isEnabled",
            because: "each item has an enable/disable toggle wired to the isEnabled field");
    }

    [Fact]
    public void LtoAdminPage_HasEnhanceWithResetFalse()
    {
        _pageContent.Should().Contain("reset: false",
            because: "enhance must use reset: false to prevent form fields clearing after save");
    }

    // ── Homepage server — LTO integration ─────────────────────────────────────

    [Fact]
    public void HomepageServer_CallsFetchLtoSection()
    {
        _homeServerContent.Should().Contain("fetchLtoSection",
            because: "homepage must fetch the LTO section header from the API");
    }

    [Fact]
    public void HomepageServer_CallsFetchEnabledLtoItems()
    {
        _homeServerContent.Should().Contain("fetchEnabledLtoItems",
            because: "homepage must fetch only enabled LTO items to display in the carousel");
    }

    [Fact]
    public void HomepageServer_ReturnsLtoDataInPageLoad()
    {
        _homeServerContent.Should().Contain("ltoSection",
            because: "homepage load must return ltoSection so +page.svelte can render it");
        _homeServerContent.Should().Contain("ltoItems",
            because: "homepage load must return ltoItems so +page.svelte can render the food cards");
    }
}
