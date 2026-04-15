using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public interface IPageRepository
{
    Task<Page?> GetBySlugAsync(string slug);
}
