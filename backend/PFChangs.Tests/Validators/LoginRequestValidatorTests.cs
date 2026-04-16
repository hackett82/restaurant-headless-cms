using FluentAssertions;
using PFChangs.Core.DTOs;
using PFChangs.Core.Validators;

namespace PFChangs.Tests.Validators;

public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _sut = new();

    [Fact]
    public void Validate_ValidCredentials_ReturnsNoErrors()
    {
        var request = new LoginRequest("admin@pfchangs.com", "secureP@ss1");

        var result = _sut.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_InvalidEmail_ReturnsEmailError()
    {
        var request = new LoginRequest("not-an-email", "secureP@ss1");

        var result = _sut.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Email");
    }

    [Fact]
    public void Validate_ShortPassword_ReturnsPasswordError()
    {
        var request = new LoginRequest("admin@pfchangs.com", "short");

        var result = _sut.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Password");
    }
}
