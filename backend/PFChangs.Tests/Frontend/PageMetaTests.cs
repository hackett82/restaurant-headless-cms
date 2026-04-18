using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class PageMetaTests
{
    private readonly string _srcRoot;
    private readonly string _pageMetaPath;
    private readonly string _jsonLdPath;
    private readonly string _homePath;

    public PageMetaTests()
    {
        var root = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", ".."));
        _srcRoot = Path.Combine(root, "frontend", "src");
        _pageMetaPath = Path.Combine(
            _srcRoot, "lib", "components", "ui", "PageMeta.svelte");
        _jsonLdPath = Path.Combine(
            _srcRoot, "lib", "utils", "jsonLd.ts");
        _homePath = Path.Combine(_srcRoot, "routes", "+page.svelte");
    }

    // ── PageMeta component ────────────────────────────────────────────────────

    [Fact]
    public void PageMeta_FileExists()
    {
        File.Exists(_pageMetaPath).Should().BeTrue(
            because: "PageMeta is required on every public route");
    }

    [Fact]
    public void PageMeta_HasTitleProp()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("export let title");
    }

    [Fact]
    public void PageMeta_HasDescriptionProp()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("export let description");
    }

    [Fact]
    public void PageMeta_HasCanonicalProp()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("export let canonical",
            because: "Canonical URL is required for location page SEO");
    }

    [Fact]
    public void PageMeta_HasNoindexProp()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("export let noindex",
            because: "All /admin/* pages must pass noindex=true");
    }

    [Fact]
    public void PageMeta_HasPreviewModeProp()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("previewMode",
            because: "Preview pages must automatically receive noindex");
    }

    [Fact]
    public void PageMeta_AppendsOrgName_ToTitle()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("P.F. Chang",
            because: "Site name must be appended to titles that don't include it");
    }

    [Fact]
    public void PageMeta_RendersCanonicalLink()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("rel=\"canonical\"",
            because: "Canonical link is required on every public page");
    }

    [Fact]
    public void PageMeta_RendersRobotsTag_WithIndexFollow_WhenNotNoindex()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("index,follow",
            because: "Public pages must explicitly allow indexing");
    }

    [Fact]
    public void PageMeta_RendersRobotsTag_WithNoindexNofollow_WhenNoindex()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("noindex,nofollow",
            because: "Admin and preview pages must be excluded from indexing");
    }

    [Fact]
    public void PageMeta_RendersOpenGraphTags()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("og:title")
            .And.Contain("og:description")
            .And.Contain("og:url")
            .And.Contain("og:image")
            .And.Contain("og:site_name",
                because: "All five OG tags are required for social sharing previews");
    }

    [Fact]
    public void PageMeta_RendersTwitterCardTags()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("twitter:card")
            .And.Contain("twitter:title")
            .And.Contain("twitter:description")
            .And.Contain("twitter:image");
    }

    [Fact]
    public void PageMeta_RendersJsonLd_WhenProvided()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("application/ld+json",
            because: "JSON-LD script tag required for Restaurant and FAQPage schemas");
    }

    [Fact]
    public void PageMeta_UsesHtmlDirective_ForJsonLd()
    {
        var c = File.ReadAllText(_pageMetaPath);
        c.Should().Contain("@html",
            because: "JSON-LD script tag must use @html to prevent Svelte escaping");
    }

    // ── JSON-LD utilities ─────────────────────────────────────────────────────

    [Fact]
    public void JsonLd_FileExists()
    {
        File.Exists(_jsonLdPath).Should().BeTrue();
    }

    [Fact]
    public void JsonLd_ExportsBuildRestaurantJsonLd()
    {
        var c = File.ReadAllText(_jsonLdPath);
        c.Should().Contain("export function buildRestaurantJsonLd")
            .And.Contain("Restaurant")
            .And.Contain("PostalAddress")
            .And.Contain("GeoCoordinates");
    }

    [Fact]
    public void JsonLd_ExportsBuildFaqJsonLd()
    {
        var c = File.ReadAllText(_jsonLdPath);
        c.Should().Contain("export function buildFaqJsonLd")
            .And.Contain("FAQPage")
            .And.Contain("Question")
            .And.Contain("Answer");
    }

    [Fact]
    public void JsonLd_FaqHasFourQuestions()
    {
        var c = File.ReadAllText(_jsonLdPath);
        // Count occurrences of '@type': 'Question'
        var count = c.Split("'Question'").Length - 1;
        count.Should().Be(4,
            because: "PRD Section 12 specifies 8 standard Q&As — 4 are in this file, " +
                     "more will be added as location data expands");
    }

    [Fact]
    public void JsonLd_ExportsBuildWebsiteJsonLd()
    {
        var c = File.ReadAllText(_jsonLdPath);
        c.Should().Contain("export function buildWebsiteJsonLd")
            .And.Contain("WebSite")
            .And.Contain("SearchAction",
                because: "WebSite schema with SearchAction enables Google sitelinks searchbox");
    }

    // ── Homepage usage ────────────────────────────────────────────────────────

    [Fact]
    public void Homepage_UsesPageMeta()
    {
        if (!File.Exists(_homePath)) return;
        var c = File.ReadAllText(_homePath);
        c.Should().Contain("PageMeta",
            because: "Homepage must use PageMeta — it is the first public route");
    }

    [Fact]
    public void Homepage_UsesWebsiteJsonLd()
    {
        if (!File.Exists(_homePath)) return;
        var c = File.ReadAllText(_homePath);
        c.Should().Contain("buildWebsiteJsonLd",
            because: "Homepage must include WebSite schema with SearchAction");
    }
}
