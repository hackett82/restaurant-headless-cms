namespace PFChangs.Core.Services;

public record PunchhMember(
    string Email,
    string FirstName,
    string LastName,
    int Points,
    string Tier);

public record PunchhOffer(
    string OfferId,
    string Title,
    DateTime? ExpiresAt);

public interface IPunchhService
{
    Task<PunchhMember?> GetMemberAsync(string email);
    Task<IReadOnlyList<PunchhOffer>> GetOffersAsync(string email);
}
