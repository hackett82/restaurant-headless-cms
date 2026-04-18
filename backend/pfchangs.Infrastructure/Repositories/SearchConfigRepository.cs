using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Repositories;

public class SearchConfigRepository : ISearchConfigRepository
{
    private readonly AppDbContext _db;

    public SearchConfigRepository(AppDbContext db) => _db = db;

    public async Task<SearchConfig> GetAsync()
    {
        var config = await _db.SearchConfig.FirstOrDefaultAsync();
        if (config is not null)
            return config;

        // Seed default on first access
        config = new SearchConfig { Id = 1 };
        _db.SearchConfig.Add(config);
        await _db.SaveChangesAsync();
        return config;
    }

    public async Task UpdateAsync(SearchConfig updated)
    {
        var existing = await _db.SearchConfig.FirstOrDefaultAsync()
            ?? new SearchConfig { Id = 1 };

        existing.PagesEnabled = updated.PagesEnabled;
        existing.PromotionsEnabled = updated.PromotionsEnabled;
        existing.LocationsEnabled = updated.LocationsEnabled;
        existing.MaxResultsPerCategory = updated.MaxResultsPerCategory;
        existing.MinQueryLength = updated.MinQueryLength;

        if (_db.Entry(existing).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
            _db.SearchConfig.Add(existing);

        await _db.SaveChangesAsync();
    }
}
