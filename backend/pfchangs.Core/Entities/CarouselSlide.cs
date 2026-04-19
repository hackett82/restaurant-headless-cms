namespace PFChangs.Core.Entities;

public class CarouselSlide
{
    public int Id { get; set; }

    /// <summary>Fixed slot position 1–8. Determines display order.</summary>
    public int SlotIndex { get; set; }

    public bool IsEnabled { get; set; }

    public string? HeroHeadline { get; set; }
    public string? HeroSubheading { get; set; }

    public string? PrimaryCTAText { get; set; }
    public string? PrimaryCTAUrl { get; set; }

    /// <summary>When null or empty, the secondary button is not rendered.</summary>
    public string? SecondaryCTAText { get; set; }
    public string? SecondaryCTAUrl { get; set; }

    /// <summary>Full URL or absolute path to a background image. Ignored when BackgroundVideoUrl is set.</summary>
    public string? BackgroundImageUrl { get; set; }

    /// <summary>Full URL or absolute path to a background video (mp4). Takes precedence over BackgroundImageUrl.</summary>
    public string? BackgroundVideoUrl { get; set; }

    /// <summary>Controls where the headline/subheading block is anchored. Values: TopLeft, TopCenter, TopRight. Default: TopCenter.</summary>
    public string TextPlacement { get; set; } = "TopCenter";

    /// <summary>Controls horizontal alignment of the primary CTA button. Values: Left, Center, Right. Default: Center.</summary>
    public string ButtonPlacement { get; set; } = "Center";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
