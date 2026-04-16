using PFChangs.Core.Entities;

namespace PFChangs.Core.Repositories;

public record UpdateHeroFieldsRequest(
    string? HeroHeadline,
    string? HeroSubheading,
    string? HeroCTAPrimaryText,
    string? HeroCTAPrimaryUrl,
    string? HeroCTASecondaryText,
    string? HeroCTASecondaryUrl
);

public interface IPageRepository
{
    Task<Page?> GetBySlugAsync(string slug);
    Task<Page?> UpdateHeroAsync(string slug, UpdateHeroFieldsRequest fields);
}
