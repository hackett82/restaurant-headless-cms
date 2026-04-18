using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Core.Requests;
using Xunit;

namespace PFChangs.Tests.Controllers;

public class AuditControllerTests
{
    private readonly IAuditLogRepository _repo;
    private readonly AuditController _sut;

    public AuditControllerTests()
    {
        _repo = Substitute.For<IAuditLogRepository>();
        _sut = new AuditController(_repo);

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Email, "admin@pfchangs.com"),
            new Claim(ClaimTypes.Role, "Admin")
        ], "Test");
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }

    [Fact]
    public async Task Create_ValidRequest_Returns200WithId()
    {
        var request = new CreateAuditLogRequest("DELETE_PAGE", "Page", "42", "Deleted home page");
        _repo.AddAsync(Arg.Any<AuditLogEntry>()).Returns(Task.CompletedTask);

        var result = await _sut.Create(request) as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
        await _repo.Received(1).AddAsync(Arg.Any<AuditLogEntry>());
    }

    [Fact]
    public async Task Create_EmptyAction_Returns400()
    {
        var request = new CreateAuditLogRequest("", "Page", null, null);

        var result = await _sut.Create(request) as BadRequestObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
        var envelope = result.Value as ApiResponse<object>;
        envelope!.Success.Should().BeFalse();
    }

    [Fact]
    public async Task Create_EmptyEntityType_Returns400()
    {
        var request = new CreateAuditLogRequest("DELETE_PAGE", "", null, null);

        var result = await _sut.Create(request) as BadRequestObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Create_SetsPerformedByFromJwtEmail()
    {
        AuditLogEntry? captured = null;
        await _repo.AddAsync(Arg.Do<AuditLogEntry>(e => captured = e));

        var request = new CreateAuditLogRequest("DELETE_PAGE", "Page", "1", null);
        await _sut.Create(request);

        captured!.PerformedBy.Should().Be("admin@pfchangs.com");
    }

    [Fact]
    public async Task GetAll_ReturnsPagedResults()
    {
        var entries = new List<AuditLogDto>
        {
            new(1, "DELETE_PAGE", "Page", "1", "admin@pfchangs.com", null, DateTime.UtcNow)
        };
        _repo.GetAllAsync(1, 50).Returns(entries);

        var result = await _sut.GetAll() as OkObjectResult;

        result.Should().NotBeNull();
        var envelope = result!.Value as ApiResponse<IReadOnlyList<AuditLogDto>>;
        envelope!.Success.Should().BeTrue();
        envelope.Data.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAll_NormalizesOutOfRangePageSize()
    {
        _repo.GetAllAsync(1, 50).Returns(new List<AuditLogDto>());

        await _sut.GetAll(page: 0, pageSize: 9999);

        await _repo.Received(1).GetAllAsync(1, 50);
    }

    [Fact]
    public async Task Create_DetailExceedsMaxLength_Returns400()
    {
        var longDetail = new string('x', 1001);
        var request = new CreateAuditLogRequest("DELETE_PAGE", "Page", null, longDetail);

        var result = await _sut.Create(request) as BadRequestObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
    }
}
