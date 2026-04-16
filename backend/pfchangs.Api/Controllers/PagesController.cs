using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.Repositories;

namespace PFChangs.Api.Controllers;

[ApiController]
[Route("api/pages")]
public class PagesController : ControllerBase
{
    private readonly IPageRepository _pages;

    public PagesController(IPageRepository pages) => _pages = pages;

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var page = await _pages.GetBySlugAsync(slug);
        if (page is null)
            return NotFound(ApiResponse<object>.Fail($"Page '{slug}' not found."));

        var dto = new PageDto(
            page.Id, page.Slug, page.Title, page.HeroJson, page.SectionsJson,
            page.HeroHeadline, page.HeroSubheading,
            page.HeroCTAPrimaryText, page.HeroCTAPrimaryUrl,
            page.HeroCTASecondaryText, page.HeroCTASecondaryUrl
        );
        return Ok(ApiResponse<PageDto>.Ok(dto));
    }

    [HttpPut("{slug}")]
    public async Task<IActionResult> UpdateHero(string slug, [FromBody] UpdateHeroRequest body)
    {
        var fields = new UpdateHeroFieldsRequest(
            body.HeroHeadline,
            body.HeroSubheading,
            body.HeroCTAPrimaryText,
            body.HeroCTAPrimaryUrl,
            body.HeroCTASecondaryText,
            body.HeroCTASecondaryUrl
        );

        var page = await _pages.UpdateHeroAsync(slug, fields);
        if (page is null)
            return NotFound(ApiResponse<object>.Fail($"Page '{slug}' not found."));

        var dto = new PageDto(
            page.Id, page.Slug, page.Title, page.HeroJson, page.SectionsJson,
            page.HeroHeadline, page.HeroSubheading,
            page.HeroCTAPrimaryText, page.HeroCTAPrimaryUrl,
            page.HeroCTASecondaryText, page.HeroCTASecondaryUrl
        );
        return Ok(ApiResponse<PageDto>.Ok(dto));
    }
}

public record PageDto(
    int Id,
    string Slug,
    string Title,
    string HeroJson,
    string SectionsJson,
    string? HeroHeadline,
    string? HeroSubheading,
    string? HeroCTAPrimaryText,
    string? HeroCTAPrimaryUrl,
    string? HeroCTASecondaryText,
    string? HeroCTASecondaryUrl
);

public record UpdateHeroRequest(
    string? HeroHeadline,
    string? HeroSubheading,
    string? HeroCTAPrimaryText,
    string? HeroCTAPrimaryUrl,
    string? HeroCTASecondaryText,
    string? HeroCTASecondaryUrl
);
