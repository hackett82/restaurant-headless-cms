using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public record UpdateLtoSectionRequest(bool IsEnabled, string ImagePosition, string Title, string SubheadLine1, string SubheadLine2);
public record UpdateLtoItemRequest(bool IsEnabled, string? Name, string? ImageUrl, string? OrderNowUrl, string? SeeDetailsUrl);

public interface ILtoRepository
{
    Task<LtoSection> GetSectionAsync();
    Task<LtoSection> UpdateSectionAsync(UpdateLtoSectionRequest fields);
    Task<IReadOnlyList<LtoItem>> GetAllItemsAsync();
    Task<IReadOnlyList<LtoItem>> GetEnabledItemsAsync();
    Task<LtoItem?> UpdateItemAsync(int id, UpdateLtoItemRequest fields);
    Task<(LtoItem item, int totalCount)> AddItemAsync();
    Task<(bool deleted, int totalCount, string? error)> DeleteItemAsync(int id);
}
