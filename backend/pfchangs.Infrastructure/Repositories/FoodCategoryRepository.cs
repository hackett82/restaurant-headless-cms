using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Repositories;

public class FoodCategoryRepository : IFoodCategoryRepository
{
    private readonly AppDbContext _db;

    public FoodCategoryRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<FoodCategory>> GetAllAsync() =>
        await _db.FoodCategories
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

    public Task<FoodCategory?> GetByIdAsync(int id) =>
        _db.FoodCategories
            .Include(c => c.Items.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(c => c.Id == id);

    public Task<FoodCategory?> GetBySlugAsync(string slug) =>
        _db.FoodCategories
            .Include(c => c.Items.Where(i => i.IsVisible).OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(c => c.Slug == slug && c.IsVisible);

    public async Task<FoodCategory> CreateAsync(CreateFoodCategoryRequest request)
    {
        var category = new FoodCategory
        {
            Name = request.Name,
            Slug = request.Slug,
            Description = request.Description,
            IsVisible = request.IsVisible,
            SortOrder = request.SortOrder,
            UpdatedAt = DateTime.UtcNow
        };
        _db.FoodCategories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task<FoodCategory?> UpdateAsync(int id, UpdateFoodCategoryRequest request)
    {
        var category = await _db.FoodCategories.FindAsync(id);
        if (category is null) return null;

        category.Name = request.Name;
        category.Slug = request.Slug;
        category.Description = request.Description;
        category.IsVisible = request.IsVisible;
        category.SortOrder = request.SortOrder;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _db.FoodCategories
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return false;

        _db.FoodCategories.Remove(category);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<FoodItem> AddItemAsync(int categoryId, CreateFoodItemRequest request)
    {
        var item = new FoodItem
        {
            FoodCategoryId = categoryId,
            Name = request.Name,
            Slug = request.Slug,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            IsSpicy = request.IsSpicy,
            IsVegetarian = request.IsVegetarian,
            HasGlutenFreeOption = request.HasGlutenFreeOption,
            IsNew = request.IsNew,
            IsRawItem = request.IsRawItem,
            OloUrl = request.OloUrl,
            SortOrder = request.SortOrder,
            IsVisible = request.IsVisible,
            UpdatedAt = DateTime.UtcNow
        };
        _db.FoodItems.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<FoodItem?> UpdateItemAsync(int itemId, UpdateFoodItemRequest request)
    {
        var item = await _db.FoodItems.FindAsync(itemId);
        if (item is null) return null;

        item.Name = request.Name;
        item.Slug = request.Slug;
        item.Description = request.Description;
        item.ImageUrl = request.ImageUrl;
        item.IsSpicy = request.IsSpicy;
        item.IsVegetarian = request.IsVegetarian;
        item.HasGlutenFreeOption = request.HasGlutenFreeOption;
        item.IsNew = request.IsNew;
        item.IsRawItem = request.IsRawItem;
        item.OloUrl = request.OloUrl;
        item.SortOrder = request.SortOrder;
        item.IsVisible = request.IsVisible;
        item.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteItemAsync(int itemId)
    {
        var item = await _db.FoodItems.FindAsync(itemId);
        if (item is null) return false;

        _db.FoodItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }
}
