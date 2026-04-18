using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Services;

namespace PFChangs.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin,SuperAdmin")]
public class SeedController : ControllerBase
{
    private readonly ISeedValidationService _seedValidation;
    private readonly IHostEnvironment _env;

    public SeedController(ISeedValidationService seedValidation, IHostEnvironment env)
    {
        _seedValidation = seedValidation;
        _env = env;
    }

    [HttpGet("api/admin/seed/status")]
    public async Task<IActionResult> GetStatus()
    {
        var status = await _seedValidation.GetStatusAsync();
        return Ok(ApiResponse<SeedStatusDto>.Ok(status));
    }

    [HttpPost("api/admin/seed/fill")]
    public async Task<IActionResult> Fill()
    {
        if (_env.IsProduction())
            return BadRequest(ApiResponse<object>.Fail("Seed fill is disabled in production."));

        var status = await _seedValidation.FillMissingAsync();
        return Ok(ApiResponse<SeedStatusDto>.Ok(status));
    }
}
