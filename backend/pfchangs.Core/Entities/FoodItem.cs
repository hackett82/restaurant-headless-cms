namespace PFChangs.Core.Entities;

public class FoodItem
{
    public int Id { get; set; }
    public int FoodCategoryId { get; set; }
    public FoodCategory Category { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsSpicy { get; set; }
    public bool IsVegetarian { get; set; }
    public bool HasGlutenFreeOption { get; set; }
    public bool IsNew { get; set; }
    public bool IsRawItem { get; set; }
    public string? OloUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
