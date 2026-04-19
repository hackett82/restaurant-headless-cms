using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public record UpdateCarouselSlideRequest(
    bool IsEnabled,
    string? HeroHeadline,
    string? HeroSubheading,
    string? PrimaryCTAText,
    string? PrimaryCTAUrl,
    string? SecondaryCTAText,
    string? SecondaryCTAUrl,
    string? BackgroundImageUrl,
    string? BackgroundVideoUrl,
    string TextPlacement,
    string ButtonPlacement
);

public interface ICarouselSlideRepository
{
    Task<IReadOnlyList<CarouselSlide>> GetAllAsync();
    Task<IReadOnlyList<CarouselSlide>> GetEnabledAsync();
    Task<CarouselSlide?> UpdateAsync(int slotIndex, UpdateCarouselSlideRequest fields);
}
