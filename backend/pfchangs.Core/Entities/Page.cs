namespace PFChangs.Core.Entities;

public class Page
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string HeroJson { get; set; } = string.Empty;
    public string SectionsJson { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
}
