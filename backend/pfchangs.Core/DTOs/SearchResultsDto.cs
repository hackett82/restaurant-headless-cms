namespace PFChangs.Core.DTOs;

public record PageSearchResultDto(int Id, string Title, string Slug);

public record PromotionSearchResultDto(int Id, string Title, string? ImageUrl, string Domain);

public record LocationSearchResultDto(
    int Id, string Name, string Slug,
    string Address, string City, string State, string Phone);

public record SearchMeta(string Query, int TotalResults);

public record SearchResultsDto(
    IReadOnlyList<LocationSearchResultDto> Locations,
    IReadOnlyList<PageSearchResultDto> Pages,
    IReadOnlyList<PromotionSearchResultDto> Promotions,
    SearchMeta Meta);
