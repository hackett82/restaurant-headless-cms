using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Core.Services;
using Xunit;

namespace PFChangs.Tests.Controllers;

public class SearchControllerTests
{
    private readonly ISearchService _search;
    private readonly ISearchConfigRepository _configRepo;
    private readonly SearchController _sut;

    private readonly SearchConfig _defaultConfig = new()
    {
        PagesEnabled = true,
        PromotionsEnabled = true,
        LocationsEnabled = true,
        MaxResultsPerCategory = 10,
        MinQueryLength = 2
    };

    public SearchControllerTests()
    {
        _search = Substitute.For<ISearchService>();
        _configRepo = Substitute.For<ISearchConfigRepository>();
        _sut = new SearchController(_search, _configRepo);
        _configRepo.GetAsync().Returns(_defaultConfig);
    }

    // ── Public search ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Search_NullQuery_Returns400()
    {
        var result = await _sut.Search(null) as BadRequestObjectResult;
        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Search_EmptyQuery_Returns400()
    {
        var result = await _sut.Search("   ") as BadRequestObjectResult;
        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Search_QueryTooShort_Returns400()
    {
        var result = await _sut.Search("a") as BadRequestObjectResult;
        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
        var envelope = result.Value as ApiResponse<object>;
        envelope!.Errors!["general"][0].Should().Contain("2 characters");
    }

    [Fact]
    public async Task Search_ValidQuery_Returns200WithResults()
    {
        var results = new SearchResultsDto(
            Locations: new List<LocationSearchResultDto>(),
            Pages: [new(1, "Home", "home")],
            Promotions: [],
            Meta: new("chicken", 1));
        _search.SearchAsync("chicken").Returns(results);

        var result = await _sut.Search("chicken") as OkObjectResult;

        result.Should().NotBeNull();
        var envelope = result!.Value as ApiResponse<SearchResultsDto>;
        envelope!.Success.Should().BeTrue();
        envelope.Data!.Pages.Should().HaveCount(1);
    }

    [Fact]
    public async Task Search_TrimsWhitespace_BeforePassingToService()
    {
        var results = new SearchResultsDto([], [], [], new("chicken", 0));
        _search.SearchAsync("chicken").Returns(results);

        await _sut.Search("  chicken  ");

        await _search.Received(1).SearchAsync("chicken");
    }

    // ── Admin config ───────────────────────────────────────────────────────────

    [Fact]
    public async Task GetConfig_ReturnsCurrentConfig()
    {
        var result = await _sut.GetConfig() as OkObjectResult;

        result.Should().NotBeNull();
        var envelope = result!.Value as ApiResponse<SearchConfig>;
        envelope!.Success.Should().BeTrue();
        envelope.Data!.MaxResultsPerCategory.Should().Be(10);
    }

    [Fact]
    public async Task UpdateConfig_ValidRequest_Saves()
    {
        var request = new Core.Requests.UpdateSearchConfigRequest(
            PagesEnabled: true,
            PromotionsEnabled: false,
            LocationsEnabled: false,
            MaxResultsPerCategory: 5,
            MinQueryLength: 3);

        var result = await _sut.UpdateConfig(request) as OkObjectResult;

        result.Should().NotBeNull();
        await _configRepo.Received(1).UpdateAsync(Arg.Any<SearchConfig>());
    }

    [Fact]
    public async Task UpdateConfig_InvalidMaxResults_Returns400()
    {
        var request = new Core.Requests.UpdateSearchConfigRequest(
            PagesEnabled: true,
            PromotionsEnabled: true,
            LocationsEnabled: true,
            MaxResultsPerCategory: 999,
            MinQueryLength: 2);

        var result = await _sut.UpdateConfig(request) as BadRequestObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
    }
}
