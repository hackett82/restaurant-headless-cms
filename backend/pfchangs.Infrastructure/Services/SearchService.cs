using Microsoft.EntityFrameworkCore;
using PFChangs.Core.DTOs;
using PFChangs.Core.Repositories;
using PFChangs.Core.Services;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Services;

public class SearchService : ISearchService
{
    private readonly AppDbContext _db;
    private readonly ISearchConfigRepository _configRepo;

    public SearchService(AppDbContext db, ISearchConfigRepository configRepo)
    {
        _db = db;
        _configRepo = configRepo;
    }

    public async Task<SearchResultsDto> SearchAsync(string query)
    {
        var config = await _configRepo.GetAsync();
        var q = query.Trim();

        var pages = new List<PageSearchResultDto>();
        var promotions = new List<PromotionSearchResultDto>();

        if (config.PagesEnabled)
        {
            pages = await _db.Pages
                .Where(p => p.IsPublished &&
                    (p.Title.Contains(q) || p.Slug.Contains(q)))
                .OrderBy(p => p.Title)
                .Take(config.MaxResultsPerCategory)
                .Select(p => new PageSearchResultDto(p.Id, p.Title, p.Slug))
                .ToListAsync();
        }

        if (config.PromotionsEnabled)
        {
            var now = DateTime.UtcNow;
            promotions = await _db.Promotions
                .Where(p => p.IsActive &&
                    (p.StartsAt == null || p.StartsAt <= now) &&
                    (p.EndsAt == null || p.EndsAt >= now) &&
                    (p.Title.Contains(q) || p.Body.Contains(q)))
                .OrderBy(p => p.Title)
                .Take(config.MaxResultsPerCategory)
                .Select(p => new PromotionSearchResultDto(p.Id, p.Title, p.ImageUrl, p.Domain))
                .ToListAsync();
        }

        return new SearchResultsDto(
            Locations: new List<LocationSearchResultDto>(),
            Pages: pages,
            Promotions: promotions,
            Meta: new SearchMeta(query, pages.Count + promotions.Count));
    }
}
