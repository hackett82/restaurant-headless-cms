using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.Repositories;

namespace PFChangs.Api.Controllers;

[ApiController]
[Route("api/lto")]
public class LtoController : ControllerBase
{
    private readonly ILtoRepository _lto;
    public LtoController(ILtoRepository lto) => _lto = lto;

    [HttpGet("section")]
    public async Task<IActionResult> GetSection()
    {
        var s = await _lto.GetSectionAsync();
        return Ok(ApiResponse<LtoSectionDto>.Ok(ToSectionDto(s)));
    }

    [HttpPut("section")]
    public async Task<IActionResult> UpdateSection([FromBody] UpdateLtoSectionRequest body)
    {
        var s = await _lto.UpdateSectionAsync(body);
        return Ok(ApiResponse<LtoSectionDto>.Ok(ToSectionDto(s)));
    }

    [HttpGet("items")]
    public async Task<IActionResult> GetItems()
    {
        var items = await _lto.GetAllItemsAsync();
        return Ok(ApiResponse<List<LtoItemDto>>.Ok(items.Select(ToItemDto).ToList()));
    }

    [HttpGet("items/enabled")]
    public async Task<IActionResult> GetEnabledItems()
    {
        var items = await _lto.GetEnabledItemsAsync();
        return Ok(ApiResponse<List<LtoItemDto>>.Ok(items.Select(ToItemDto).ToList()));
    }

    [HttpPut("items/{id:int}")]
    public async Task<IActionResult> UpdateItem(int id, [FromBody] UpdateLtoItemRequest body)
    {
        var item = await _lto.UpdateItemAsync(id, body);
        if (item is null)
            return NotFound(ApiResponse<object>.Fail($"LTO item {id} not found."));
        return Ok(ApiResponse<LtoItemDto>.Ok(ToItemDto(item)));
    }

    private static LtoSectionDto ToSectionDto(Core.Entities.LtoSection s) =>
        new(s.Id, s.Title, s.SubheadLine1, s.SubheadLine2, s.UpdatedAt);

    private static LtoItemDto ToItemDto(Core.Entities.LtoItem i) =>
        new(i.Id, i.SortOrder, i.IsEnabled, i.Name, i.ImageUrl, i.OrderNowUrl, i.SeeDetailsUrl, i.UpdatedAt);
}

public record LtoSectionDto(int Id, string Title, string SubheadLine1, string SubheadLine2, DateTime UpdatedAt);
public record LtoItemDto(int Id, int SortOrder, bool IsEnabled, string? Name, string? ImageUrl, string? OrderNowUrl, string? SeeDetailsUrl, DateTime UpdatedAt);
