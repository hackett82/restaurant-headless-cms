using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class SearchPageTests
{
    private readonly string _srcRoot;
    private readonly string _serverPath;
    private readonly string _pagePath;
    private readonly string _groupComponentPath;
    private readonly string _serverContent;
    private readonly string _pageContent;
    private readonly string _groupContent;

    public SearchPageTests()
    {
        _srcRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "frontend", "src"));

        _serverPath = Path.Combine(_srcRoot, "routes", "search", "+page.server.ts");
        _pagePath = Path.Combine(_srcRoot, "routes", "search", "+page.svelte");
        _groupComponentPath = Path.Combine(_srcRoot, "lib", "components", "search",
            "SearchResultGroup.svelte");

        _serverContent = File.Exists(_serverPath) ? File.ReadAllText(_serverPath) : string.Empty;
        _pageContent = File.Exists(_pagePath) ? File.ReadAllText(_pagePath) : string.Empty;
        _groupContent = File.Exists(_groupComponentPath)
            ? File.ReadAllText(_groupComponentPath) : string.Empty;
    }

    // ── File existence ────────────────────────────────────────────────────────

    [Fact]
    public void SearchPage_ServerFileExists()
    {
        File.Exists(_serverPath).Should().BeTrue(
            because: "search/+page.server.ts must load results server-side for SEO");
    }

    [Fact]
    public void SearchPage_SvelteFileExists()
    {
        File.Exists(_pagePath).Should().BeTrue(
            because: "search/+page.svelte must exist");
    }

    [Fact]
    public void SearchResultGroup_ComponentExists()
    {
        File.Exists(_groupComponentPath).Should().BeTrue(
            because: "SearchResultGroup.svelte must be extracted for Vitest");
    }

    // ── Server load ───────────────────────────────────────────────────────────

    [Fact]
    public void SearchPage_Server_ReadsQParam()
    {
        _serverContent.Should().Contain("url.searchParams",
            because: "load reads ?q= from the URL search params");
    }

    [Fact]
    public void SearchPage_Server_CallsFetchSearch()
    {
        _serverContent.Should().Contain("fetchSearch",
            because: "server load must call the typed fetchSearch() API client");
    }

    [Fact]
    public void SearchPage_Server_HandlesEmptyQuery()
    {
        _serverContent.Should().Contain("query",
            because: "load must pass query string to the page data so the form re-populates");
    }

    // ── Page structure ────────────────────────────────────────────────────────

    [Fact]
    public void SearchPage_HasSearchForm()
    {
        _pageContent.Should().Contain("<form",
            because: "search input is a real HTML form so it works without JS (GET method)");
    }

    [Fact]
    public void SearchPage_HasEmptyState()
    {
        _pageContent.Should().Contain("No results found",
            because: "must show a no-results message when the API returns zero matches");
    }

    [Fact]
    public void SearchPage_HasPageMeta()
    {
        _pageContent.Should().Contain("PageMeta",
            because: "every public route must include PageMeta for canonical/OG/title");
    }

    // ── SearchResultGroup component ───────────────────────────────────────────

    [Fact]
    public void SearchResultGroup_HasHeadingProp()
    {
        _groupContent.Should().Contain("heading",
            because: "heading prop labels the group (Pages, Promotions, etc.)");
    }

    [Fact]
    public void SearchResultGroup_HasItemsProp()
    {
        _groupContent.Should().Contain("items",
            because: "items prop receives the array of search results for the group");
    }
}
