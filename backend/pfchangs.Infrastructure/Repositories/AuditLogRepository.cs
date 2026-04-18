using Microsoft.EntityFrameworkCore;
using PFChangs.Core.DTOs;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly AppDbContext _db;

    public AuditLogRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(AuditLogEntry entry)
    {
        _db.AuditLog.Add(entry);
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetAllAsync(int page, int pageSize)
    {
        return await _db.AuditLog
            .OrderByDescending(e => e.PerformedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new AuditLogDto(
                e.Id, e.Action, e.EntityType, e.EntityId,
                e.PerformedBy, e.Detail, e.PerformedAt))
            .ToListAsync();
    }
}
