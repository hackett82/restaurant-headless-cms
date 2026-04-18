using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Core.Requests;

namespace PFChangs.Api.Controllers;

[ApiController]
[Route("api/admin/audit")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class AuditController : ControllerBase
{
    private readonly IAuditLogRepository _repo;

    public AuditController(IAuditLogRepository repo) => _repo = repo;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAuditLogRequest request)
    {
        var validation = new CreateAuditLogRequestValidator().Validate(request);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(ApiResponse<object>.Fail(errors));
        }

        var performedBy = User.FindFirstValue(ClaimTypes.Email)
                       ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                       ?? "unknown";

        var entry = new AuditLogEntry
        {
            Action = request.Action,
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            Detail = request.Detail,
            PerformedBy = performedBy,
            PerformedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(entry);
        return Ok(ApiResponse<object>.Ok(new { entry.Id }));
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 200) pageSize = 50;

        var entries = await _repo.GetAllAsync(page, pageSize);
        return Ok(ApiResponse<IReadOnlyList<AuditLogDto>>.Ok(entries));
    }
}
