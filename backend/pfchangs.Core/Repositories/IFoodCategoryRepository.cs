using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public record CreateFoodCategoryRequest(
    string Name,
    string Slug,
    string? Description,
    bool IsVisible,
    int SortOrder
);

public record UpdateFoodCategoryRequest(
    string Name,
    string Slug,
    string? Description,
    bool IsVisible,
    int SortOrder
);

public record CreateFoodItemRequest(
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
    bool IsVisible
);

public record UpdateFoodItemRequest(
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
    bool IsVisible
);

public interface IFoodCategoryRepository
{
    Task<IReadOnlyList<FoodCategory>> GetAllAsync();
    Task<FoodCategory?> GetByIdAsync(int id);
    Task<FoodCategory?> GetBySlugAsync(string slug);
    Task<FoodCategory> CreateAsync(CreateFoodCategoryRequest request);
    Task<FoodCategory?> UpdateAsync(int id, UpdateFoodCategoryRequest request);
    Task<bool> DeleteAsync(int id);
    Task<FoodItem> AddItemAsync(int categoryId, CreateFoodItemRequest request);
    Task<FoodItem?> UpdateItemAsync(int itemId, UpdateFoodItemRequest request);
    Task<bool> DeleteItemAsync(int itemId);
}
