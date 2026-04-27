using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.Repositories;

namespace PFChangs.Api.Controllers;

[ApiController]
[Route("api/food-categories")]
public class FoodCategoriesController : ControllerBase
{
    private readonly IFoodCategoryRepository _repo;

    public FoodCategoriesController(IFoodCategoryRepository repo) => _repo = repo;

    // Public: list all categories as summaries (used by dropdowns, navigation)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _repo.GetAllAsync();
        var dtos = categories
            .Select(c => new FoodCategorySummaryDto(c.Id, c.Name, c.Slug, c.IsVisible, c.SortOrder))
            .ToList();
        return Ok(ApiResponse<IReadOnlyList<FoodCategorySummaryDto>>.Ok(dtos));
    }

    // Public: get one visible category with its visible items — drives /menu/[slug]
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var category = await _repo.GetBySlugAsync(slug);
        if (category is null)
            return NotFound(ApiResponse<object>.Fail($"Food category '{slug}' not found."));

        return Ok(ApiResponse<FoodCategoryDto>.Ok(MapToDto(category)));
    }

    // Admin: get by id — includes hidden items for editing
    [HttpGet("by-id/{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null)
            return NotFound(ApiResponse<object>.Fail($"Food category {id} not found."));

        return Ok(ApiResponse<FoodCategoryDto>.Ok(MapToDto(category)));
    }

    // Admin: create a new food category
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] WriteFoodCategoryRequest body)
    {
        var request = new CreateFoodCategoryRequest(
            body.Name, body.Slug, body.Description, body.IsVisible, body.SortOrder);
        var category = await _repo.CreateAsync(request);
        var dto = new FoodCategorySummaryDto(
            category.Id, category.Name, category.Slug, category.IsVisible, category.SortOrder);
        return CreatedAtAction(nameof(GetBySlug), new { slug = category.Slug },
            ApiResponse<FoodCategorySummaryDto>.Ok(dto));
    }

    // Admin: update category metadata
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] WriteFoodCategoryRequest body)
    {
        var request = new UpdateFoodCategoryRequest(
            body.Name, body.Slug, body.Description, body.IsVisible, body.SortOrder);
        var category = await _repo.UpdateAsync(id, request);
        if (category is null)
            return NotFound(ApiResponse<object>.Fail($"Food category {id} not found."));

        return Ok(ApiResponse<FoodCategorySummaryDto>.Ok(
            new FoodCategorySummaryDto(
                category.Id, category.Name, category.Slug, category.IsVisible, category.SortOrder)));
    }

    // Admin: delete category — cascades to all its items
    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repo.DeleteAsync(id);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail($"Food category {id} not found."));

        return NoContent();
    }

    // Admin: add an item to a category
    [HttpPost("{id:int}/items")]
    [Authorize]
    public async Task<IActionResult> AddItem(int id, [FromBody] WriteFoodItemRequest body)
    {
        var request = new CreateFoodItemRequest(
            body.Name, body.Slug, body.Description, body.ImageUrl,
            body.IsSpicy, body.IsVegetarian, body.HasGlutenFreeOption,
            body.IsNew, body.IsRawItem, body.OloUrl, body.SortOrder, body.IsVisible);
        var item = await _repo.AddItemAsync(id, request);
        return Ok(ApiResponse<FoodItemDto>.Ok(MapItemToDto(item)));
    }

    // Admin: update an item
    [HttpPut("{id:int}/items/{itemId:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateItem(int id, int itemId, [FromBody] WriteFoodItemRequest body)
    {
        var request = new UpdateFoodItemRequest(
            body.Name, body.Slug, body.Description, body.ImageUrl,
            body.IsSpicy, body.IsVegetarian, body.HasGlutenFreeOption,
            body.IsNew, body.IsRawItem, body.OloUrl, body.SortOrder, body.IsVisible);
        var item = await _repo.UpdateItemAsync(itemId, request);
        if (item is null)
            return NotFound(ApiResponse<object>.Fail($"Food item {itemId} not found."));

        return Ok(ApiResponse<FoodItemDto>.Ok(MapItemToDto(item)));
    }

    // Admin: delete an item
    [HttpDelete("{id:int}/items/{itemId:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteItem(int id, int itemId)
    {
        var deleted = await _repo.DeleteItemAsync(itemId);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail($"Food item {itemId} not found."));

        return NoContent();
    }

    private static FoodCategoryDto MapToDto(Core.Entities.FoodCategory c) => new(
        c.Id, c.Name, c.Slug, c.Description, c.IsVisible, c.SortOrder,
        c.Items.Select(MapItemToDto).ToList());

    private static FoodItemDto MapItemToDto(Core.Entities.FoodItem i) => new(
        i.Id, i.FoodCategoryId, i.Name, i.Slug, i.Description, i.ImageUrl,
        i.IsSpicy, i.IsVegetarian, i.HasGlutenFreeOption, i.IsNew, i.IsRawItem,
        i.OloUrl, i.SortOrder, i.IsVisible, i.UpdatedAt.ToString("O"));
}

public record FoodCategorySummaryDto(int Id, string Name, string Slug, bool IsVisible, int SortOrder);

public record FoodCategoryDto(
    int Id,
    string Name,
    string Slug,
    string? Description,
    bool IsVisible,
    int SortOrder,
    IReadOnlyList<FoodItemDto> Items);

public record FoodItemDto(
    int Id,
    int FoodCategoryId,
    string Name,
    string? Slug,
    string? Description,
    string? ImageUrl,
    bool IsSpicy,
    bool IsVegetarian,
    bool HasGlutenFreeOption,
    bool IsNew,
    bool IsRawItem,
    string? OloUrl,
    int SortOrder,
    bool IsVisible,
    string UpdatedAt);

public record WriteFoodCategoryRequest(
    string Name,
    string Slug,
    string? Description,
    bool IsVisible,
    int SortOrder);

public record WriteFoodItemRequest(
    string Name,
    string? Slug,
    string? Description,
    string? ImageUrl,
    bool IsSpicy,
    bool IsVegetarian,
    bool HasGlutenFreeOption,
    bool IsNew,
    bool IsRawItem,
    string? OloUrl,
    int SortOrder,
    bool IsVisible);
