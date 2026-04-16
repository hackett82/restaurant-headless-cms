using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Repositories;

public class PageRepository : IPageRepository
{
    private readonly AppDbContext _db;

    public PageRepository(AppDbContext db) => _db = db;

    public Task<Page?> GetBySlugAsync(string slug) =>
        _db.Pages.FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished);

    public async Task<Page?> UpdateHeroAsync(string slug, UpdateHeroFieldsRequest fields)
    {
        var page = await _db.Pages.FirstOrDefaultAsync(p => p.Slug == slug);
        if (page is null)
            return null;

        page.HeroHeadline = fields.HeroHeadline;
        page.HeroSubheading = fields.HeroSubheading;
        page.HeroCTAPrimaryText = fields.HeroCTAPrimaryText;
        page.HeroCTAPrimaryUrl = fields.HeroCTAPrimaryUrl;
        page.HeroCTASecondaryText = fields.HeroCTASecondaryText;
        page.HeroCTASecondaryUrl = fields.HeroCTASecondaryUrl;
        await _db.SaveChangesAsync();
        return page;
    }
}
