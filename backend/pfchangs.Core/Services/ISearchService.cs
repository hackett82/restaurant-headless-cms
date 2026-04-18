using PFChangs.Core.DTOs;

namespace PFChangs.Core.Services;

public interface ISearchService
{
    Task<SearchResultsDto> SearchAsync(string query);
}
