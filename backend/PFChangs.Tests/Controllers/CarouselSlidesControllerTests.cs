using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;

namespace PFChangs.Tests.Controllers;

public class CarouselSlidesControllerTests
{
    private readonly ICarouselSlideRepository _repo = Substitute.For<ICarouselSlideRepository>();
    private readonly CarouselSlidesController _sut;

    public CarouselSlidesControllerTests() => _sut = new CarouselSlidesController(_repo);

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static CarouselSlide MakeSlide(int slotIndex, bool isEnabled = true) => new()
    {
        Id = slotIndex,
        SlotIndex = slotIndex,
        IsEnabled = isEnabled,
        HeroHeadline = $"Headline {slotIndex}",
        HeroSubheading = $"Subheading {slotIndex}",
        PrimaryCTAText = "Reserve",
        PrimaryCTAUrl = "/reservations",
        SecondaryCTAText = null,
        SecondaryCTAUrl = null,
        BackgroundImageUrl = "/images/slide.jpg",
        BackgroundVideoUrl = null,
        TextPlacement = "TopCenter",
        ButtonPlacement = "Center",
        UpdatedAt = DateTime.UtcNow
    };

    private static UpdateCarouselSlideRequest ValidBody(
        string textPlacement = "TopCenter",
        string buttonPlacement = "Center") => new(
            IsEnabled: true,
            HeroHeadline: "Test Headline",
            HeroSubheading: "Test Sub",
            PrimaryCTAText: "Reserve",
            PrimaryCTAUrl: "/reservations",
            SecondaryCTAText: null,
            SecondaryCTAUrl: null,
            BackgroundImageUrl: "/images/slide.jpg",
            BackgroundVideoUrl: null,
            TextPlacement: textPlacement,
            ButtonPlacement: buttonPlacement);

    // ── GetAll ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_Returns200_WithAllSlides()
    {
        var slides = Enumerable.Range(1, 8).Select(i => MakeSlide(i)).ToList();
        _repo.GetAllAsync().Returns(slides);

        var result = await _sut.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<List<CarouselSlideDto>>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.Should().HaveCount(8);
    }

    [Fact]
    public async Task GetAll_MapsAllDtoFields()
    {
        var slide = MakeSlide(1);
        _repo.GetAllAsync().Returns(new List<CarouselSlide> { slide });

        var result = await _sut.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = ((ApiResponse<List<CarouselSlideDto>>)ok.Value!).Data![0];
        dto.SlotIndex.Should().Be(1);
        dto.HeroHeadline.Should().Be("Headline 1");
        dto.TextPlacement.Should().Be("TopCenter");
        dto.ButtonPlacement.Should().Be("Center");
    }

    [Fact]
    public async Task GetAll_EmptyRepository_ReturnsEmptyList()
    {
        _repo.GetAllAsync().Returns(new List<CarouselSlide>());

        var result = await _sut.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<List<CarouselSlideDto>>>().Subject;
        body.Data!.Should().BeEmpty();
    }

    // ── GetEnabled ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetEnabled_ReturnsOnlyEnabledSlides()
    {
        var enabled = new List<CarouselSlide>
        {
            MakeSlide(1, isEnabled: true),
            MakeSlide(2, isEnabled: true),
            MakeSlide(3, isEnabled: true)
        };
        _repo.GetEnabledAsync().Returns(enabled);

        var result = await _sut.GetEnabled();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<List<CarouselSlideDto>>>().Subject;
        body.Data!.Should().HaveCount(3);
        body.Data.Should().OnlyContain(d => d.IsEnabled);
    }

    [Fact]
    public async Task GetEnabled_Returns200_WithEmptyList_WhenNoSlidesEnabled()
    {
        _repo.GetEnabledAsync().Returns(new List<CarouselSlide>());

        var result = await _sut.GetEnabled();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<List<CarouselSlideDto>>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.Should().BeEmpty();
    }

    // ── Update — slot validation ───────────────────────────────────────────────

    [Fact]
    public async Task Update_SlotIndex0_Returns400()
    {
        var result = await _sut.Update(0, ValidBody());

        var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var body = bad.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
    }

    [Fact]
    public async Task Update_SlotIndex9_Returns400()
    {
        var result = await _sut.Update(9, ValidBody());

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Update_SlotIndex1_IsValid()
    {
        _repo.UpdateAsync(1, Arg.Any<UpdateCarouselSlideRequest>()).Returns(MakeSlide(1));

        var result = await _sut.Update(1, ValidBody());

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Update_SlotIndex8_IsValid()
    {
        _repo.UpdateAsync(8, Arg.Any<UpdateCarouselSlideRequest>()).Returns(MakeSlide(8));

        var result = await _sut.Update(8, ValidBody());

        result.Should().BeOfType<OkObjectResult>();
    }

    // ── Update — not found ────────────────────────────────────────────────────

    [Fact]
    public async Task Update_SlideNotFound_Returns404()
    {
        _repo.UpdateAsync(5, Arg.Any<UpdateCarouselSlideRequest>()).Returns((CarouselSlide?)null);

        var result = await _sut.Update(5, ValidBody());

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var body = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
    }

    // ── Update — placement validation ─────────────────────────────────────────

    [Theory]
    [InlineData("TopLeft")]
    [InlineData("TopCenter")]
    [InlineData("TopRight")]
    public async Task Update_ValidTextPlacement_PassesThroughToRepository(string placement)
    {
        _repo.UpdateAsync(1, Arg.Any<UpdateCarouselSlideRequest>()).Returns(MakeSlide(1));

        await _sut.Update(1, ValidBody(textPlacement: placement));

        await _repo.Received(1).UpdateAsync(1, Arg.Is<UpdateCarouselSlideRequest>(
            r => r.TextPlacement == placement));
    }

    [Fact]
    public async Task Update_InvalidTextPlacement_DefaultsToTopCenter()
    {
        _repo.UpdateAsync(1, Arg.Any<UpdateCarouselSlideRequest>()).Returns(MakeSlide(1));

        await _sut.Update(1, ValidBody(textPlacement: "BottomLeft"));

        await _repo.Received(1).UpdateAsync(1, Arg.Is<UpdateCarouselSlideRequest>(
            r => r.TextPlacement == "TopCenter"));
    }

    [Theory]
    [InlineData("Left")]
    [InlineData("Center")]
    [InlineData("Right")]
    public async Task Update_ValidButtonPlacement_PassesThroughToRepository(string placement)
    {
        _repo.UpdateAsync(1, Arg.Any<UpdateCarouselSlideRequest>()).Returns(MakeSlide(1));

        await _sut.Update(1, ValidBody(buttonPlacement: placement));

        await _repo.Received(1).UpdateAsync(1, Arg.Is<UpdateCarouselSlideRequest>(
            r => r.ButtonPlacement == placement));
    }

    [Fact]
    public async Task Update_InvalidButtonPlacement_DefaultsToCenter()
    {
        _repo.UpdateAsync(1, Arg.Any<UpdateCarouselSlideRequest>()).Returns(MakeSlide(1));

        await _sut.Update(1, ValidBody(buttonPlacement: "Middle"));

        await _repo.Received(1).UpdateAsync(1, Arg.Is<UpdateCarouselSlideRequest>(
            r => r.ButtonPlacement == "Center"));
    }

    // ── Update — DTO mapping ──────────────────────────────────────────────────

    [Fact]
    public async Task Update_Returns200_WithUpdatedDto()
    {
        var slide = MakeSlide(3);
        slide.HeroHeadline = "Updated Headline";
        slide.TextPlacement = "TopRight";
        slide.ButtonPlacement = "Right";
        _repo.UpdateAsync(3, Arg.Any<UpdateCarouselSlideRequest>()).Returns(slide);

        var result = await _sut.Update(3, ValidBody(textPlacement: "TopRight", buttonPlacement: "Right"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<CarouselSlideDto>>().Subject;
        body.Data!.SlotIndex.Should().Be(3);
        body.Data.HeroHeadline.Should().Be("Updated Headline");
        body.Data.TextPlacement.Should().Be("TopRight");
        body.Data.ButtonPlacement.Should().Be("Right");
    }

    [Fact]
    public async Task Update_SecondaryCTANull_DtoReflectsNull()
    {
        var slide = MakeSlide(2);
        slide.SecondaryCTAText = null;
        _repo.UpdateAsync(2, Arg.Any<UpdateCarouselSlideRequest>()).Returns(slide);

        var result = await _sut.Update(2, ValidBody());

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = ((ApiResponse<CarouselSlideDto>)ok.Value!).Data!;
        dto.SecondaryCTAText.Should().BeNull();
        dto.SecondaryCTAUrl.Should().BeNull();
    }
}
