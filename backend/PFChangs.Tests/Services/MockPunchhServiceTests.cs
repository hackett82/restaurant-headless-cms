using FluentAssertions;
using PFChangs.Infrastructure.Services;

namespace PFChangs.Tests.Services;

public class MockPunchhServiceTests
{
    private readonly MockPunchhService _sut = new();

    [Fact]
    public async Task GetMemberAsync_KnownEmail_ReturnsMember()
    {
        var member = await _sut.GetMemberAsync("demo@pfchangs.com");

        member.Should().NotBeNull();
        member!.Points.Should().Be(1250);
        member.Tier.Should().Be("Gold");
        member.FirstName.Should().Be("Demo");
    }

    [Fact]
    public async Task GetMemberAsync_UnknownEmail_ReturnsNull()
    {
        var member = await _sut.GetMemberAsync("nobody@pfchangs.com");

        member.Should().BeNull();
    }

    [Fact]
    public async Task GetOffersAsync_KnownEmail_ReturnsTwoOffers()
    {
        var offers = await _sut.GetOffersAsync("demo@pfchangs.com");

        offers.Should().HaveCount(2);
        offers.Select(o => o.OfferId).Should().BeEquivalentTo(["offer-001", "offer-002"]);
    }

    [Fact]
    public async Task GetOffersAsync_UnknownEmail_ReturnsEmptyList()
    {
        var offers = await _sut.GetOffersAsync("nobody@pfchangs.com");

        offers.Should().BeEmpty();
    }
}
