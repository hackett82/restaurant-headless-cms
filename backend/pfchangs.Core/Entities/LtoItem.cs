namespace PFChangs.Core.Entities;

public class LtoItem
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string? Name { get; set; }
    public string? ImageUrl { get; set; }
    public string? OrderNowUrl { get; set; }
    public string? SeeDetailsUrl { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
