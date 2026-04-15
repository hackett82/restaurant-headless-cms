using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Repositories;

public class PromotionRepository : IPromotionRepository
{
    private readonly AppDbContext _db;

    public PromotionRepository(AppDbContext db) => _db = db;

    public Task<IReadOnlyList<Promotion>> GetActiveByDomainAsync(string domain)
    {
        var now = DateTime.UtcNow;
        return _db.Promotions
            .Where(p => p.IsActive
                && p.Domain == domain
                && (p.StartsAt == null || p.StartsAt <= now)
                && (p.EndsAt == null || p.EndsAt >= now))
            .ToListAsync()
            .ContinueWith(t => (IReadOnlyList<Promotion>)t.Result);
    }
}
