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
        // Stub: accept any well-formed credentials for PoC.
        // Replace with real user lookup before production.
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(ApiResponse<object>.Fail("Email and password are required."));

        var token = _jwt.GenerateToken("1", request.Email, "Admin");
        return Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse(token, request.Email, "Admin")));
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
