using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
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
    private readonly IAuthConfigService _authConfig = Substitute.For<IAuthConfigService>();
    private readonly AuthController _sut;

    private static readonly AuthConfigDto LocalOnlyConfig = new(
        LocalAuthEnabled: true,
        Provider: "Local",
        Entra: null);

    private static readonly AuthConfigDto EntraConfig = new(
        LocalAuthEnabled: false,
        Provider: "Entra",
        Entra: new EntraConfigDto("client-id", "tenant-id", "http://localhost/callback", ["openid"]));

    public AuthControllerTests()
    {
        _authConfig.GetConfig().Returns(LocalOnlyConfig);
        _jwt.GenerateToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns("jwt-token-value");
        _sut = new AuthController(_jwt, _email, _authConfig, NullLogger<AuthController>.Instance);
    }

    // ── GET /api/auth/config ──────────────────────────────────────────────────

    [Fact]
    public void GetConfig_Returns200WithProviderShape()
    {
        var result = _sut.GetConfig() as OkObjectResult;

        result.Should().NotBeNull();
        var body = result!.Value as ApiResponse<AuthConfigDto>;
        body!.Success.Should().BeTrue();
        body.Data!.Provider.Should().Be("Local");
    }

    [Fact]
    public void GetConfig_EntraConfigured_ReturnsEntraShape()
    {
        _authConfig.GetConfig().Returns(EntraConfig);

        var result = _sut.GetConfig() as OkObjectResult;
        var body = (result!.Value as ApiResponse<AuthConfigDto>)!;

        body.Data!.Provider.Should().Be("Entra");
        body.Data.Entra.Should().NotBeNull();
    }

    // ── POST /api/auth/login ──────────────────────────────────────────────────

    [Fact]
    public void Login_ValidCredentials_Returns200()
    {
        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Login_ReturnsFullSessionShape()
    {
        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LocalSessionDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.Token.Should().Be("jwt-token-value");
        body.Data.User.Email.Should().Be("admin@pfchangs.com");
        body.Data.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Login_ReturnsLocalAuthProvider()
    {
        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LocalSessionDto>>().Subject;
        body.Data!.User.AuthProvider.Should().Be("Local");
    }

    [Fact]
    public void Login_LocalAuthDisabled_Returns403()
    {
        _authConfig.GetConfig().Returns(EntraConfig);

        var result = _sut.Login(new LoginRequest("admin@pfchangs.com", "password123"));

        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(403);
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

    // ── POST /api/auth/forgot-password ────────────────────────────────────────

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

    // ── POST /api/auth/aad-callback ───────────────────────────────────────────

    [Fact]
    public void AadCallback_EntraNotConfigured_Returns503()
    {
        var result = _sut.AadCallback(new AadCallbackRequest("some.jwt.token"));

        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(503);
    }

    [Fact]
    public void AadCallback_EntraConfigured_Returns200WithSession()
    {
        _authConfig.GetConfig().Returns(EntraConfig);

        var result = _sut.AadCallback(new AadCallbackRequest("header.e30.sig"));

        result.Should().BeOfType<OkObjectResult>();
        var body = (result as OkObjectResult)!.Value as ApiResponse<LocalSessionDto>;
        body!.Success.Should().BeTrue();
        body.Data!.User.AuthProvider.Should().Be("Entra");
    }

    [Fact]
    public void AadCallback_EmptyToken_Returns400()
    {
        _authConfig.GetConfig().Returns(EntraConfig);

        var result = _sut.AadCallback(new AadCallbackRequest(""));

        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
