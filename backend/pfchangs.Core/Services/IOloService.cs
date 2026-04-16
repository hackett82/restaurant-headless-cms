namespace PFChangs.Core.Services;

public record OloRestaurant(int OloId, string Name, string Slug);

public interface IOloService
{
    Task<IReadOnlyList<OloRestaurant>> GetRestaurantsAsync();
}
