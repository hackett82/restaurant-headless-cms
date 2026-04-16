using PFChangs.Core.Services;

namespace PFChangs.Infrastructure.Services;

/// <summary>
/// In-memory mock for Punchh loyalty. Registered when Punchh:BaseUrl is empty.
/// Returns a single hard-coded Gold member with two offers for PoC demos.
/// </summary>
public class MockPunchhService : IPunchhService
{
    private static readonly PunchhMember _member = new(
        Email: "demo@pfchangs.com",
        FirstName: "Demo",
        LastName: "User",
        Points: 1250,
        Tier: "Gold");

    private static readonly IReadOnlyList<PunchhOffer> _offers =
    [
        new PunchhOffer("offer-001", "Free Appetizer", DateTime.UtcNow.AddDays(30)),
        new PunchhOffer("offer-002", "10% Off Next Visit", DateTime.UtcNow.AddDays(14)),
    ];

    public Task<PunchhMember?> GetMemberAsync(string email)
    {
        var result = email.Equals(_member.Email, StringComparison.OrdinalIgnoreCase)
            ? _member
            : null;
        return Task.FromResult<PunchhMember?>(result);
    }

    public Task<IReadOnlyList<PunchhOffer>> GetOffersAsync(string email)
    {
        var result = email.Equals(_member.Email, StringComparison.OrdinalIgnoreCase)
            ? _offers
            : (IReadOnlyList<PunchhOffer>)[];
        return Task.FromResult(result);
    }
}
