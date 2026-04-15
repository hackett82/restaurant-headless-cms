using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public interface IPromotionRepository
{
    Task<IReadOnlyList<Promotion>> GetActiveByDomainAsync(string domain);
}
