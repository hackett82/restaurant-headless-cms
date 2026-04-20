using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Repositories;

public class LtoRepository : ILtoRepository
{
    private readonly AppDbContext _db;
    public LtoRepository(AppDbContext db) => _db = db;

    public async Task<LtoSection> GetSectionAsync()
    {
        var section = await _db.LtoSections.FirstOrDefaultAsync();
        if (section is null)
        {
            section = new LtoSection();
            _db.LtoSections.Add(section);
            await _db.SaveChangesAsync();
        }
        return section;
    }

    public async Task<LtoSection> UpdateSectionAsync(UpdateLtoSectionRequest fields)
    {
        var section = await GetSectionAsync();
        section.IsEnabled = fields.IsEnabled;
        section.ImagePosition = fields.ImagePosition;
        section.Title = fields.Title;
        section.SubheadLine1 = fields.SubheadLine1;
        section.SubheadLine2 = fields.SubheadLine2;
        section.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return section;
    }

    public async Task<IReadOnlyList<LtoItem>> GetAllItemsAsync() =>
        await _db.LtoItems.OrderBy(i => i.SortOrder).ToListAsync();

    public async Task<IReadOnlyList<LtoItem>> GetEnabledItemsAsync() =>
        await _db.LtoItems.Where(i => i.IsEnabled).OrderBy(i => i.SortOrder).ToListAsync();

    public async Task<LtoItem?> UpdateItemAsync(int id, UpdateLtoItemRequest fields)
    {
        var item = await _db.LtoItems.FindAsync(id);
        if (item is null) return null;
        item.IsEnabled = fields.IsEnabled;
        item.Name = fields.Name;
        item.ImageUrl = fields.ImageUrl;
        item.OrderNowUrl = fields.OrderNowUrl;
        item.SeeDetailsUrl = fields.SeeDetailsUrl;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<(LtoItem item, int totalCount)> AddItemAsync()
    {
        var maxOrder = await _db.LtoItems.MaxAsync(i => (int?)i.SortOrder) ?? 0;
        var newItem = new LtoItem
        {
            SortOrder = maxOrder + 1,
            IsEnabled = true,
            UpdatedAt = DateTime.UtcNow
        };
        _db.LtoItems.Add(newItem);
        await _db.SaveChangesAsync();
        var total = await _db.LtoItems.CountAsync();
        return (newItem, total);
    }

    public async Task<(bool deleted, int totalCount, string? error)> DeleteItemAsync(int id)
    {
        var total = await _db.LtoItems.CountAsync();
        if (total <= 3)
            return (false, total, "Cannot remove item: minimum of 3 items required.");

        var item = await _db.LtoItems.FindAsync(id);
        if (item is null)
            return (false, total, $"LTO item {id} not found.");

        _db.LtoItems.Remove(item);
        await _db.SaveChangesAsync();
        return (true, total - 1, null);
    }
}
