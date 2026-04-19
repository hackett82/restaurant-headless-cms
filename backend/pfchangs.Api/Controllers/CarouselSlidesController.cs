using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.Repositories;

namespace PFChangs.Api.Controllers;

[ApiController]
[Route("api/carousel")]
public class CarouselSlidesController : ControllerBase
{
    private readonly ICarouselSlideRepository _slides;

    public CarouselSlidesController(ICarouselSlideRepository slides) => _slides = slides;

    /// <summary>Returns all 8 carousel slots (admin use). Public endpoint — auth enforced at SvelteKit layer.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var slides = await _slides.GetAllAsync();
        var dtos = slides.Select(ToDto).ToList();
        return Ok(ApiResponse<List<CarouselSlideDto>>.Ok(dtos));
    }

    /// <summary>Returns only enabled slides in slot order (homepage use).</summary>
    [HttpGet("enabled")]
    public async Task<IActionResult> GetEnabled()
    {
        var slides = await _slides.GetEnabledAsync();
        var dtos = slides.Select(ToDto).ToList();
        return Ok(ApiResponse<List<CarouselSlideDto>>.Ok(dtos));
    }

    /// <summary>Updates a single carousel slot by its SlotIndex (1–8).</summary>
    [HttpPut("{slotIndex:int}")]
    public async Task<IActionResult> Update(int slotIndex, [FromBody] UpdateCarouselSlideRequest body)
    {
        if (slotIndex < 1 || slotIndex > 8)
            return BadRequest(ApiResponse<object>.Fail("SlotIndex must be between 1 and 8."));

        var validTextPlacements = new[] { "TopLeft", "TopCenter", "TopRight" };
        var validButtonPlacements = new[] { "Left", "Center", "Right" };
        var textPlacement = validTextPlacements.Contains(body.TextPlacement) ? body.TextPlacement : "TopCenter";
        var buttonPlacement = validButtonPlacements.Contains(body.ButtonPlacement) ? body.ButtonPlacement : "Center";

        var fields = new Core.Repositories.UpdateCarouselSlideRequest(
            body.IsEnabled,
            body.HeroHeadline,
            body.HeroSubheading,
            body.PrimaryCTAText,
            body.PrimaryCTAUrl,
            body.SecondaryCTAText,
            body.SecondaryCTAUrl,
            body.BackgroundImageUrl,
            body.BackgroundVideoUrl,
            textPlacement,
            buttonPlacement
        );

        var slide = await _slides.UpdateAsync(slotIndex, fields);
        if (slide is null)
            return NotFound(ApiResponse<object>.Fail($"Carousel slot {slotIndex} not found."));

        return Ok(ApiResponse<CarouselSlideDto>.Ok(ToDto(slide)));
    }

    private static CarouselSlideDto ToDto(Core.Entities.CarouselSlide s) => new(
        s.Id, s.SlotIndex, s.IsEnabled,
        s.HeroHeadline, s.HeroSubheading,
        s.PrimaryCTAText, s.PrimaryCTAUrl,
        s.SecondaryCTAText, s.SecondaryCTAUrl,
        s.BackgroundImageUrl, s.BackgroundVideoUrl,
        s.TextPlacement, s.ButtonPlacement,
        s.UpdatedAt
    );
}

public record CarouselSlideDto(
    int Id,
    int SlotIndex,
    bool IsEnabled,
    string? HeroHeadline,
    string? HeroSubheading,
    string? PrimaryCTAText,
    string? PrimaryCTAUrl,
    string? SecondaryCTAText,
    string? SecondaryCTAUrl,
    string? BackgroundImageUrl,
    string? BackgroundVideoUrl,
    string TextPlacement,
    string ButtonPlacement,
    DateTime UpdatedAt
);

public record UpdateCarouselSlideRequest(
    bool IsEnabled,
    string? HeroHeadline,
    string? HeroSubheading,
    string? PrimaryCTAText,
    string? PrimaryCTAUrl,
    string? SecondaryCTAText,
    string? SecondaryCTAUrl,
    string? BackgroundImageUrl,
    string? BackgroundVideoUrl,
    string TextPlacement,
    string ButtonPlacement
);
