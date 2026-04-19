using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Repositories;

public class CarouselSlideRepository : ICarouselSlideRepository
{
    private readonly AppDbContext _db;

    public CarouselSlideRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CarouselSlide>> GetAllAsync() =>
        await _db.CarouselSlides.OrderBy(s => s.SlotIndex).ToListAsync();

    public async Task<IReadOnlyList<CarouselSlide>> GetEnabledAsync() =>
        await _db.CarouselSlides
            .Where(s => s.IsEnabled)
            .OrderBy(s => s.SlotIndex)
            .ToListAsync();

    public async Task<CarouselSlide?> UpdateAsync(int slotIndex, UpdateCarouselSlideRequest fields)
    {
        var slide = await _db.CarouselSlides.FirstOrDefaultAsync(s => s.SlotIndex == slotIndex);
        if (slide is null)
            return null;

        slide.IsEnabled = fields.IsEnabled;
        slide.HeroHeadline = fields.HeroHeadline;
        slide.HeroSubheading = fields.HeroSubheading;
        slide.PrimaryCTAText = fields.PrimaryCTAText;
        slide.PrimaryCTAUrl = fields.PrimaryCTAUrl;
        slide.SecondaryCTAText = fields.SecondaryCTAText;
        slide.SecondaryCTAUrl = fields.SecondaryCTAUrl;
        slide.BackgroundImageUrl = fields.BackgroundImageUrl;
        slide.BackgroundVideoUrl = fields.BackgroundVideoUrl;
        slide.TextPlacement = fields.TextPlacement;
        slide.ButtonPlacement = fields.ButtonPlacement;
        slide.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return slide;
    }
}
