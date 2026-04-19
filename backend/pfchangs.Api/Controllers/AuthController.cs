using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
    private readonly IAuthConfigService _authConfig;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IJwtService jwt,
        IEmailService email,
        IAuthConfigService authConfig,
        ILogger<AuthController> logger)
    {
        _jwt = jwt;
        _email = email;
        _authConfig = authConfig;
        _logger = logger;
    }

    // ── Public config ─────────────────────────────────────────────────────────

    [HttpGet("config")]
    public IActionResult GetConfig()
    {
        return Ok(ApiResponse<AuthConfigDto>.Ok(_authConfig.GetConfig()));
    }

    // ── Local auth ────────────────────────────────────────────────────────────

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(ApiResponse<object>.Fail("Email is required."));

        if (string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(ApiResponse<object>.Fail("Password is required."));

        if (!_authConfig.GetConfig().LocalAuthEnabled)
            return StatusCode(403, ApiResponse<object>.Fail("Local authentication is disabled."));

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

    // ── Entra ID auth ─────────────────────────────────────────────────────────

    [HttpPost("aad-callback")]
    public IActionResult AadCallback([FromBody] AadCallbackRequest request)
    {
        var config = _authConfig.GetConfig();

        if (config.Entra is null)
            return StatusCode(503, ApiResponse<object>.Fail(
                "Entra ID authentication is not configured on this server."));

        if (string.IsNullOrWhiteSpace(request.Token))
            return BadRequest(ApiResponse<object>.Fail("Token is required."));

        // Stub: decodes the token without cryptographic verification.
        // Full Microsoft token validation via Microsoft.Identity.Web requires
        // Auth:Entra:* credentials in appsettings — not available in PoC.
        _logger.LogWarning(
            "AadCallback: token validation is a stub — not production-ready. " +
            "Replace with Microsoft.Identity.Web validation before going live.");

        string email;
        string name;
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var decoded = handler.ReadJwtToken(request.Token);
            email = decoded.Claims.FirstOrDefault(c =>
                c.Type == "preferred_username" || c.Type == "email")?.Value
                ?? "unknown@entra";
            name = decoded.Claims.FirstOrDefault(c => c.Type == "name")?.Value
                ?? email;
        }
        catch
        {
            email = $"entra-user-{Guid.NewGuid():N}@stub";
            name = "Entra User";
        }

        var token = _jwt.GenerateToken("entra-1", email, name, "Viewer");
        var refreshToken = Guid.NewGuid().ToString("N");

        var user = new AuthUserDto(
            Id: "entra-1",
            Email: email,
            Name: name,
            Role: "Viewer",
            PunchhUserId: null,
            AuthProvider: "Entra");

        return Ok(ApiResponse<LocalSessionDto>.Ok(new LocalSessionDto(user, token, refreshToken)));
    }
}
