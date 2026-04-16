namespace PFChangs.Core.Entities;

public class Page
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string HeroJson { get; set; } = string.Empty;
    public string SectionsJson { get; set; } = string.Empty;
    public bool IsPublished { get; set; }

    // CMS-editable hero fields (video slide overlay)
    public string? HeroHeadline { get; set; }
    public string? HeroSubheading { get; set; }
    public string? HeroCTAPrimaryText { get; set; }
    public string? HeroCTAPrimaryUrl { get; set; }
    public string? HeroCTASecondaryText { get; set; }
    public string? HeroCTASecondaryUrl { get; set; }
}
