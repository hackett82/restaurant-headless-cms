namespace PFChangs.Core.Entities;

public class LtoSection
{
    public int Id { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string ImagePosition { get; set; } = "above";
    public string Title { get; set; } = "Flavor in Bloom Menu";
    public string SubheadLine1 { get; set; } = "";
    public string SubheadLine2 { get; set; } = "";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
