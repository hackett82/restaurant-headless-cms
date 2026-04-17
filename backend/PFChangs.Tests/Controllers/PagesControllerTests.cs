using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;

namespace PFChangs.Tests.Controllers;

public class PagesControllerTests
{
    private readonly IPageRepository _repo = Substitute.For<IPageRepository>();
    private readonly PagesController _sut;

    public PagesControllerTests() => _sut = new PagesController(_repo);

    // --- GetBySlug ---

    [Fact]
    public async Task GetBySlug_ExistingPage_Returns200WithDto()
    {
        var page = new Page
        {
            Id = 1, Slug = "home", Title = "Home",
            HeroJson = "{}", SectionsJson = "{}",
            HeroHeadline = "Handcrafted Food.", HeroCTAPrimaryText = "Reserve"
        };
        _repo.GetBySlugAsync("home").Returns(page);

        var result = await _sut.GetBySlug("home");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<PageDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.Slug.Should().Be("home");
        body.Data.HeroHeadline.Should().Be("Handcrafted Food.");
        body.Data.HeroCTAPrimaryText.Should().Be("Reserve");
    }

    [Fact]
    public async Task GetBySlug_MissingPage_Returns404()
    {
        _repo.GetBySlugAsync("missing").Returns((Page?)null);

        var result = await _sut.GetBySlug("missing");

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var body = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
        body.Errors.Should().NotBeNull();
        body.Errors!["general"][0].Should().Contain("missing");
    }

    // --- UpdateHero ---

    [Fact]
    public async Task UpdateHero_ExistingPage_Returns200WithUpdatedDto()
    {
        var updatedPage = new Page
        {
            Id = 1, Slug = "home", Title = "Home",
            HeroJson = "{}", SectionsJson = "{}",
            HeroHeadline = "New Headline",
            HeroCTAPrimaryText = "Book Now",
            HeroCTAPrimaryUrl = "/reservations"
        };
        _repo.UpdateHeroAsync("home", Arg.Any<UpdateHeroFieldsRequest>()).Returns(updatedPage);

        var body = new UpdateHeroRequest(
            "New Headline", null, "Book Now", "/reservations", null, null);

        var result = await _sut.UpdateHero("home", body);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponse<PageDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.HeroHeadline.Should().Be("New Headline");
        response.Data.HeroCTAPrimaryText.Should().Be("Book Now");
    }

    [Fact]
    public async Task UpdateHero_MissingPage_Returns404()
    {
        _repo.UpdateHeroAsync("ghost", Arg.Any<UpdateHeroFieldsRequest>()).Returns((Page?)null);

        var result = await _sut.UpdateHero("ghost", new UpdateHeroRequest(null, null, null, null, null, null));

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        response.Success.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateHero_PassesAllSixFieldsToRepository()
    {
        var page = new Page { Id = 1, Slug = "home", Title = "Home", HeroJson = "{}", SectionsJson = "{}" };
        _repo.UpdateHeroAsync(Arg.Any<string>(), Arg.Any<UpdateHeroFieldsRequest>()).Returns(page);

        var request = new UpdateHeroRequest(
            "Headline", "Sub", "Primary CTA", "/primary", "Secondary CTA", "/secondary");
        await _sut.UpdateHero("home", request);

        await _repo.Received(1).UpdateHeroAsync("home", Arg.Is<UpdateHeroFieldsRequest>(r =>
            r.HeroHeadline == "Headline" &&
            r.HeroSubheading == "Sub" &&
            r.HeroCTAPrimaryText == "Primary CTA" &&
            r.HeroCTAPrimaryUrl == "/primary" &&
            r.HeroCTASecondaryText == "Secondary CTA" &&
            r.HeroCTASecondaryUrl == "/secondary"));
    }

    [Fact]
    public async Task GetBySlug_AllHeroFieldsNullable_DoesNotThrow()
    {
        var page = new Page
        {
            Id = 2, Slug = "about", Title = "About",
            HeroJson = "{}", SectionsJson = "{}"
            // All hero fields null
        };
        _repo.GetBySlugAsync("about").Returns(page);

        var result = await _sut.GetBySlug("about");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<PageDto>>().Subject;
        body.Data!.HeroHeadline.Should().BeNull();
        body.Data.HeroCTAPrimaryText.Should().BeNull();
    }
}
