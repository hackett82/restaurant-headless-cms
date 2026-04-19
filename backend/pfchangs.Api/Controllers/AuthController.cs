using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Services;

namespace PFChangs.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwt;
    private readonly IEmailService _email;

    public AuthController(IJwtService jwt, IEmailService email)
    {
        _jwt = jwt;
        _email = email;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(ApiResponse<object>.Fail("Email is required."));

        if (string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(ApiResponse<object>.Fail("Password is required."));

        // Stub: accepts any well-formed credentials for PoC.
        // Replace with real user lookup against the Users table before production.
        const string stubUserId = "1";
        const string stubName = "Admin User";
        const string stubRole = "Admin";

        var token = _jwt.GenerateToken(stubUserId, request.Email, stubName, stubRole);
        var refreshToken = Guid.NewGuid().ToString("N");

        var user = new AuthUserDto(
            Id: stubUserId,
            Email: request.Email,
            Name: stubName,
            Role: stubRole,
            PunchhUserId: null,
            AuthProvider: "Local");

        return Ok(ApiResponse<LocalSessionDto>.Ok(new LocalSessionDto(user, token, refreshToken)));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(ApiResponse<object>.Fail("Email is required."));

        await _email.SendAsync(
            request.Email,
            "Reset your P.F. Chang's password",
            "<p>A password reset was requested for your account.</p>");

        return Ok(ApiResponse<object>.Ok(new { }));
    }
}
