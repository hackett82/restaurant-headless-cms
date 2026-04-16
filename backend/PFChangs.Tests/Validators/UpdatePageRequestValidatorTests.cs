using FluentAssertions;
using PFChangs.Core.Validators;

namespace PFChangs.Tests.Validators;

public class UpdatePageRequestValidatorTests
{
    private readonly UpdatePageRequestValidator _sut = new();

    [Fact]
    public void Validate_ValidRequest_ReturnsNoErrors()
    {
        var request = new UpdatePageRequest(
            HeroHeadline: "Handcrafted Food. Handcrafted Experiences.",
            HeroSubheading: "Award-winning Asian cuisine.",
            HeroCTAPrimaryText: "Make a Reservation",
            HeroCTAPrimaryUrl: "/reservations",
            HeroCTASecondaryText: "Order Online",
            HeroCTASecondaryUrl: "/order");

        var result = _sut.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_HeadlineTooLong_ReturnsError()
    {
        var request = new UpdatePageRequest(
            HeroHeadline: new string('x', 201),
            HeroSubheading: null,
            HeroCTAPrimaryText: null,
            HeroCTAPrimaryUrl: null,
            HeroCTASecondaryText: null,
            HeroCTASecondaryUrl: null);

        var result = _sut.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "HeroHeadline");
    }
}
