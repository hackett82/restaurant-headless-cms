using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Services;

namespace PFChangs.Tests.Controllers;

public class AuthControllerTests
{
    private readonly IJwtService _jwt = Substitute.For<IJwtService>();
    private readonly IEmailService _email = Substitute.For<IEmailService>();
    private readonly AuthController _sut;

    public AuthControllerTests() => _sut = new AuthController(_jwt, _email);

    [Fact]
    public void Login_ValidCredentials_Returns200()
    {
        _jwt.GenerateToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns("jwt-token-value");

        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Login_ValidCredentials_ReturnsFullSessionShape()
    {
        _jwt.GenerateToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns("jwt-token-value");

        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LocalSessionDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.Token.Should().Be("jwt-token-value");
        body.Data.User.Email.Should().Be("admin@pfchangs.com");
        body.Data.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Login_ReturnsTokenWithLocalAuthProvider()
    {
        _jwt.GenerateToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns("jwt-token-value");

        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LocalSessionDto>>().Subject;
        body.Data!.User.AuthProvider.Should().Be("Local");
    }

    [Fact]
    public void Login_ReturnsRefreshToken()
    {
        _jwt.GenerateToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns("jwt-token-value");

        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LocalSessionDto>>().Subject;
        body.Data!.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Login_EmptyEmail_Returns400()
    {
        var result = _sut.Login(new LoginRequest("", "password123"));

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void Login_EmptyPassword_Returns400()
    {
        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", ""));

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ForgotPassword_ValidEmail_Returns200()
    {
        var result = await _sut.ForgotPassword(new ForgotPasswordRequest("user@pfchangs.com"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeTrue();
        await _email.Received(1).SendAsync(
            "user@pfchangs.com", Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public async Task ForgotPassword_EmptyEmail_Returns400()
    {
        var result = await _sut.ForgotPassword(new ForgotPasswordRequest(""));

        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
