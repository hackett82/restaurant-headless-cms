namespace PFChangs.Core.Entities;

public class SearchConfig
{
    public int Id { get; set; }
    public bool PagesEnabled { get; set; } = true;
    public bool PromotionsEnabled { get; set; } = true;
    public bool LocationsEnabled { get; set; } = true;
    public bool FoodCategoriesEnabled { get; set; } = true;
    public int MaxResultsPerCategory { get; set; } = 10;
    public int MinQueryLength { get; set; } = 2;
}
