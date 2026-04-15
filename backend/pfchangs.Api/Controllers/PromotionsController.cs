using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.Repositories;

namespace PFChangs.Api.Controllers;

[ApiController]
[Route("api/promotions")]
public class PromotionsController : ControllerBase
{
    private readonly IPromotionRepository _promotions;

    public PromotionsController(IPromotionRepository promotions) => _promotions = promotions;

    [HttpGet]
    public async Task<IActionResult> GetByDomain(
        [FromQuery] string domain = "",
        [FromQuery] bool active = true)
    {
        if (string.IsNullOrWhiteSpace(domain))
            return BadRequest(ApiResponse<object>.Fail("domain query parameter is required."));

        var promos = await _promotions.GetActiveByDomainAsync(domain);
        var dtos = promos.Select(p => new PromotionDto(
            p.Id, p.Title, p.Body, p.ImageUrl, p.Domain, p.IsActive, p.StartsAt, p.EndsAt
        )).ToArray();

        return Ok(ApiResponse<PromotionDto[]>.Ok(dtos));
    }
}

public record PromotionDto(
    int Id,
    string Title,
    string Body,
    string ImageUrl,
    string Domain,
    bool IsActive,
    DateTime? StartsAt,
    DateTime? EndsAt);
