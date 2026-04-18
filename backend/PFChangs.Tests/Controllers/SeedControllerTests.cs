using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.DTOs;
using PFChangs.Core.Services;
using Xunit;

namespace PFChangs.Tests.Controllers;

public class SeedControllerTests
{
    private readonly ISeedValidationService _seedValidation;
    private readonly IHostEnvironment _env;
    private readonly SeedController _sut;

    private readonly SeedStatusDto _devStatus = new(
        HomePage: new SeedCategoryStatus("Home Page", "seeded", 1),
        Promotions: new SeedCategoryStatus("Promotions", "seeded", 3),
        IsProductionEnvironment: false
    );

    private readonly SeedStatusDto _emptyStatus = new(
        HomePage: new SeedCategoryStatus("Home Page", "empty", 0),
        Promotions: new SeedCategoryStatus("Promotions", "empty", 0),
        IsProductionEnvironment: false
    );

    private readonly SeedStatusDto _prodStatus = new(
        HomePage: new SeedCategoryStatus("Home Page", "locked", 1),
        Promotions: new SeedCategoryStatus("Promotions", "locked", 5),
        IsProductionEnvironment: true
    );

    public SeedControllerTests()
    {
        _seedValidation = Substitute.For<ISeedValidationService>();
        _env = Substitute.For<IHostEnvironment>();
        _sut = new SeedController(_seedValidation, _env);
    }

    // ── GetStatus ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetStatus_Returns200()
    {
        _seedValidation.GetStatusAsync().Returns(_devStatus);

        var result = await _sut.GetStatus() as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetStatus_ReturnsHomePage_StatusInEnvelope()
    {
        _seedValidation.GetStatusAsync().Returns(_devStatus);

        var result = await _sut.GetStatus() as OkObjectResult;
        var envelope = result!.Value as ApiResponse<SeedStatusDto>;

        envelope!.Success.Should().BeTrue();
        envelope.Data!.HomePage.Status.Should().Be("seeded");
    }

    [Fact]
    public async Task GetStatus_ReturnsPromotions_StatusInEnvelope()
    {
        _seedValidation.GetStatusAsync().Returns(_devStatus);

        var result = await _sut.GetStatus() as OkObjectResult;
        var envelope = result!.Value as ApiResponse<SeedStatusDto>;

        envelope!.Data!.Promotions.Count.Should().Be(3);
    }

    [Fact]
    public async Task GetStatus_Production_ReturnsIsProductionTrue()
    {
        _seedValidation.GetStatusAsync().Returns(_prodStatus);

        var result = await _sut.GetStatus() as OkObjectResult;
        var envelope = result!.Value as ApiResponse<SeedStatusDto>;

        envelope!.Data!.IsProductionEnvironment.Should().BeTrue();
    }

    // ── Fill ──────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Fill_InDevelopment_Returns200()
    {
        _env.EnvironmentName.Returns("Development");
        _seedValidation.FillMissingAsync().Returns(_devStatus);

        var result = await _sut.Fill() as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task Fill_InDevelopment_ReturnsUpdatedStatus()
    {
        _env.EnvironmentName.Returns("Development");
        _seedValidation.FillMissingAsync().Returns(_devStatus);

        var result = await _sut.Fill() as OkObjectResult;
        var envelope = result!.Value as ApiResponse<SeedStatusDto>;

        envelope!.Success.Should().BeTrue();
        envelope.Data!.HomePage.Status.Should().Be("seeded");
    }

    [Fact]
    public async Task Fill_InProduction_Returns400()
    {
        _env.EnvironmentName.Returns("Production");

        var result = await _sut.Fill() as BadRequestObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Fill_InProduction_DoesNotCallFillMissing()
    {
        _env.EnvironmentName.Returns("Production");

        await _sut.Fill();

        await _seedValidation.DidNotReceive().FillMissingAsync();
    }
}
