using PFChangs.Core.DTOs;
using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLogEntry entry);
    Task<IReadOnlyList<AuditLogDto>> GetAllAsync(int page, int pageSize);
}
