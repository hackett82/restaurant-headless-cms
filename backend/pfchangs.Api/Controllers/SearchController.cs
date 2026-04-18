using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Core.Requests;
using PFChangs.Core.Services;

namespace PFChangs.Api.Controllers;

[ApiController]
public class SearchController : ControllerBase
{
    private readonly ISearchService _search;
    private readonly ISearchConfigRepository _configRepo;

    public SearchController(ISearchService search, ISearchConfigRepository configRepo)
    {
        _search = search;
        _configRepo = configRepo;
    }

    // ── Public search ─────────────────────────────────────────────────────────

    [HttpGet("api/search")]
    public async Task<IActionResult> Search([FromQuery] string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(ApiResponse<object>.Fail("q query parameter is required."));

        var config = await _configRepo.GetAsync();

        if (q.Trim().Length < config.MinQueryLength)
            return BadRequest(ApiResponse<object>.Fail(
                $"Search query must be at least {config.MinQueryLength} characters."));

        var results = await _search.SearchAsync(q.Trim());
        return Ok(ApiResponse<SearchResultsDto>.Ok(results));
    }

    // ── Admin config ──────────────────────────────────────────────────────────

    [HttpGet("api/admin/search-config")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> GetConfig()
    {
        var config = await _configRepo.GetAsync();
        return Ok(ApiResponse<SearchConfig>.Ok(config));
    }

    [HttpPut("api/admin/search-config")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> UpdateConfig([FromBody] UpdateSearchConfigRequest request)
    {
        var validation = new UpdateSearchConfigRequestValidator().Validate(request);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(ApiResponse<object>.Fail(errors));
        }

        var config = new SearchConfig
        {
            Id = 1,
            PagesEnabled = request.PagesEnabled,
            PromotionsEnabled = request.PromotionsEnabled,
            LocationsEnabled = request.LocationsEnabled,
            MaxResultsPerCategory = request.MaxResultsPerCategory,
            MinQueryLength = request.MinQueryLength
        };

        await _configRepo.UpdateAsync(config);
        return Ok(ApiResponse<SearchConfig>.Ok(config));
    }
}
