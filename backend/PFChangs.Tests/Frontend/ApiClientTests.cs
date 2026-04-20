using Xunit;
using FluentAssertions;

namespace PFChangs.Tests.Frontend;

public class ApiClientTests
{
    private readonly string _apiTsPath;
    private readonly string _content;

    public ApiClientTests()
    {
        var root = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", ".."));
        _apiTsPath = Path.Combine(
            root, "frontend", "src", "lib", "server", "api.ts");
        _content = File.Exists(_apiTsPath)
            ? File.ReadAllText(_apiTsPath)
            : string.Empty;
    }

    // ── File structure ────────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_FileExistsInServerDirectory()
    {
        File.Exists(_apiTsPath).Should().BeTrue(
            because: "api.ts must be in src/lib/server/ to be enforced as server-only");
    }

    [Fact]
    public void ApiClient_ImportsFromEnvNotHardcoded()
    {
        _content.Should().Contain("PUBLIC_API_URL",
            because: "Base URL must come from env variable, not be hardcoded");
    }

    [Fact]
    public void ApiClient_ImportsAuthTypesFromAuthTs()
    {
        _content.Should().Contain("from '$lib/types/auth'",
            because: "Auth DTOs live in auth.ts not api.ts — import must be correct");
        _content.Should().Contain("AuthConfigDto",
            because: "fetchAuthConfig return type must be imported from auth.ts");
        _content.Should().Contain("LocalSessionDto",
            because: "login() return type must be imported from auth.ts");
        _content.Should().Contain("AadSessionDto",
            because: "exchangeAadToken() return type must be imported from auth.ts");
    }

    [Fact]
    public void ApiClient_ImportsApiErrorFromApiTs()
    {
        _content.Should().Contain("from '$lib/types/api'",
            because: "ApiError and DTO types live in api.ts");
        _content.Should().Contain("ApiError",
            because: "ApiError must be imported to throw typed errors");
    }

    // ── Core fetch helper ─────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_InjectsAuthorizationHeader()
    {
        _content.Should().Contain("Authorization")
            .And.Contain("Bearer",
                because: "JWT must be forwarded as Bearer token when provided");
    }

    [Fact]
    public void ApiClient_ThrowsApiError_OnFailure()
    {
        _content.Should().Contain("throw new ApiError",
            because: "Must throw typed ApiError when envelope success is false");
    }

    [Fact]
    public void ApiClient_Handles204NoContent()
    {
        _content.Should().Contain("204",
            because: "204 No Content responses have no body — must not call .json()");
    }

    // ── Auth config ───────────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_ExportsFetchAuthConfig()
    {
        _content.Should().Contain("export async function fetchAuthConfig",
            because: "Login page reads this to decide which auth UI to show");
    }

    [Fact]
    public void ApiClient_FetchAuthConfig_CallsCorrectEndpoint()
    {
        _content.Should().Contain("/api/auth/config",
            because: "Auth config endpoint must match the .NET AuthController route");
    }

    // ── Local auth ────────────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_ExportsLogin_ForLocalAuth()
    {
        _content.Should().Contain("export async function login(",
            because: "login() is required for local dev/test auth path");
    }

    [Fact]
    public void ApiClient_Login_UsesPOST()
    {
        _content.Should().Contain("method: 'POST'",
            because: "Login must use POST to avoid credentials in URL");
    }

    [Fact]
    public void ApiClient_ExportsRotateRefreshToken()
    {
        _content.Should().Contain("export async function rotateRefreshToken",
            because: "Local auth uses refresh token rotation — Entra handles its own refresh");
    }

    // ── Entra auth ────────────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_ExportsExchangeAadToken()
    {
        _content.Should().Contain("export async function exchangeAadToken",
            because: "AAD callback page must exchange Microsoft token for our session");
    }

    [Fact]
    public void ApiClient_ExchangeAadToken_CallsCorrectEndpoint()
    {
        _content.Should().Contain("/api/auth/aad-callback",
            because: "Endpoint must match the .NET AuthController AAD callback route");
    }

    // ── Shared auth ───────────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_ExportsForgotPassword()
    {
        _content.Should().Contain("export async function forgotPassword",
            because: "Password reset is available for local auth accounts");
    }

    // ── Content functions ─────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_ExportsFetchPage()
    {
        _content.Should().Contain("export async function fetchPage");
    }

    [Fact]
    public void ApiClient_FetchPage_SupportsPreviewParams()
    {
        _content.Should().Contain("preview")
            .And.Contain("previewSecret",
                because: "fetchPage must support preview mode bypass for content editors");
    }

    [Fact]
    public void ApiClient_ExportsUpdatePage_WithPutMethod()
    {
        _content.Should().Contain("export async function updatePage")
            .And.Contain("method: 'PUT'",
                because: "updatePage must use PUT to match PagesController.UpdatePage");
    }

    [Fact]
    public void ApiClient_ExportsFetchPromotions()
    {
        _content.Should().Contain("export async function fetchPromotions");
    }

    [Fact]
    public void ApiClient_ExportsFetchLocations()
    {
        _content.Should().Contain("export async function fetchLocations");
    }

    [Fact]
    public void ApiClient_ExportsFetchLocation()
    {
        _content.Should().Contain("export async function fetchLocation");
    }

    [Fact]
    public void ApiClient_ExportsFetchRewardsTiers()
    {
        _content.Should().Contain("export async function fetchRewardsTiers");
    }

    [Fact]
    public void ApiClient_ExportsFetchSearch()
    {
        _content.Should().Contain("export async function fetchSearch");
    }

    [Fact]
    public void ApiClient_FetchSearch_ValidatesMinimumLength()
    {
        _content.Should().Contain("length < 2",
            because: "2-character minimum must match backend SearchController validation");
    }

    [Fact]
    public void ApiClient_ExportsFetchMenu()
    {
        _content.Should().Contain("export async function fetchMenu");
    }

    // ── Carousel slides ───────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_ExportsFetchCarouselSlides()
    {
        _content.Should().Contain("export async function fetchCarouselSlides",
            because: "admin carousel page calls fetchCarouselSlides to load all 8 slots");
    }

    [Fact]
    public void ApiClient_ExportsFetchEnabledCarouselSlides()
    {
        _content.Should().Contain("export async function fetchEnabledCarouselSlides",
            because: "homepage server calls fetchEnabledCarouselSlides to get only visible slides");
    }

    [Fact]
    public void ApiClient_ExportsUpdateCarouselSlide()
    {
        _content.Should().Contain("export async function updateCarouselSlide",
            because: "admin saveSlide action calls updateCarouselSlide to persist changes");
    }

    [Fact]
    public void ApiClient_UpdateCarouselSlide_UsesPUT()
    {
        _content.Should().Contain("updateCarouselSlide")
            .And.Contain("method: 'PUT'",
                because: "updating a slide slot must use PUT to match CarouselSlidesController.Update");
    }

    [Fact]
    public void ApiClient_FetchEnabledCarouselSlides_CallsEnabledEndpoint()
    {
        _content.Should().Contain("/api/carousel/enabled",
            because: "homepage only needs enabled slides — the /enabled endpoint filters server-side");
    }

    [Fact]
    public void ApiClient_UpdateCarouselSlide_IncludesPlacementFields()
    {
        _content.Should().Contain("textPlacement")
            .And.Contain("buttonPlacement",
                because: "both placement fields must be forwarded in the PUT body");
    }

    // ── Safety checks ─────────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_DoesNotImportSvelteStore()
    {
        _content.Should().NotContain("from 'svelte/store'",
            because: "api.ts is server-only — Svelte stores are client-side");
    }

    [Fact]
    public void ApiClient_DoesNotImportFromAppNavigation()
    {
        _content.Should().NotContain("from '$app/navigation'",
            because: "api.ts is server-only — navigation is a client-side concern");
    }

    [Fact]
    public void ApiClient_DoesNotHardcodeLocalhostAsOnlyUrl()
    {
        // localhost should only appear as a fallback default, not as the primary value
        var localhostCount = _content
            .Split("localhost")
            .Length - 1;
        localhostCount.Should().BeLessOrEqualTo(2,
            because: "localhost must only appear as a fallback in the null coalescing, " +
                     "not hardcoded as the primary base URL");
    }

    // ── LTO section ───────────────────────────────────────────────────────────

    [Fact]
    public void ApiClient_ExportsFetchLtoSection()
    {
        _content.Should().Contain("export async function fetchLtoSection",
            because: "homepage server and admin LTO page both fetch the singleton section header");
    }

    [Fact]
    public void ApiClient_FetchLtoSection_CallsCorrectEndpoint()
    {
        _content.Should().Contain("/api/lto/section",
            because: "endpoint must match LtoController GET /api/lto/section");
    }

    [Fact]
    public void ApiClient_ExportsUpdateLtoSection()
    {
        _content.Should().Contain("export async function updateLtoSection",
            because: "admin saveSection action calls updateLtoSection to persist header changes");
    }

    [Fact]
    public void ApiClient_UpdateLtoSection_UsesPut()
    {
        _content.Should().Contain("updateLtoSection")
            .And.Contain("method: 'PUT'",
                because: "updating the section header must use PUT to match LtoController.UpdateSection");
    }

    [Fact]
    public void ApiClient_ExportsFetchLtoItems()
    {
        _content.Should().Contain("export async function fetchLtoItems",
            because: "admin LTO page calls fetchLtoItems to load all 8 items for editing");
    }

    [Fact]
    public void ApiClient_ExportsFetchEnabledLtoItems()
    {
        _content.Should().Contain("export async function fetchEnabledLtoItems",
            because: "homepage server calls fetchEnabledLtoItems to get only visible food cards");
    }

    [Fact]
    public void ApiClient_FetchEnabledLtoItems_CallsEnabledEndpoint()
    {
        _content.Should().Contain("/api/lto/items/enabled",
            because: "homepage only needs enabled items — the /enabled endpoint filters server-side");
    }

    [Fact]
    public void ApiClient_ExportsUpdateLtoItem()
    {
        _content.Should().Contain("export async function updateLtoItem",
            because: "admin saveItem action calls updateLtoItem to persist per-item changes");
    }

    [Fact]
    public void ApiClient_UpdateLtoItem_UsesPut()
    {
        _content.Should().Contain("updateLtoItem")
            .And.Contain("method: 'PUT'",
                because: "updating an item must use PUT to match LtoController.UpdateItem");
    }
}
