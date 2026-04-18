using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public interface ISearchConfigRepository
{
    Task<SearchConfig> GetAsync();
    Task UpdateAsync(SearchConfig config);
}
