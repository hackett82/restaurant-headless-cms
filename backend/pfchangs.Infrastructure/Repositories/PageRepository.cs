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
}
