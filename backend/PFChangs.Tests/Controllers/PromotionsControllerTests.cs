using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;

namespace PFChangs.Tests.Controllers;

public class PromotionsControllerTests
{
    private readonly IPromotionRepository _repo = Substitute.For<IPromotionRepository>();
    private readonly PromotionsController _sut;

    public PromotionsControllerTests() => _sut = new PromotionsController(_repo);

    [Fact]
    public async Task GetByDomain_ValidDomain_Returns200WithDtos()
    {
        var promos = new List<Promotion>
        {
            new()
            {
                Id = 1, Title = "Wine Wednesday", Body = "Half-price wine",
                ImageUrl = "/images/wine-wed.jpg", Domain = "homepage",
                IsActive = true
            },
            new()
            {
                Id = 2, Title = "Lunch Special", Body = "3-course lunch",
                ImageUrl = "/images/lunch.jpg", Domain = "homepage",
                IsActive = true
            }
        };
        _repo.GetActiveByDomainAsync("homepage").Returns(promos);

        var result = await _sut.GetByDomain("homepage");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<PromotionDto[]>>().Subject;
        body.Success.Should().BeTrue();
        body.Data.Should().HaveCount(2);
        body.Data![0].Title.Should().Be("Wine Wednesday");
        body.Data[1].Domain.Should().Be("homepage");
    }

    [Fact]
    public async Task GetByDomain_EmptyDomain_Returns400()
    {
        var result = await _sut.GetByDomain("");

        var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var body = bad.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
        body.Errors.Should().NotBeNull();
        body.Errors!["general"][0].Should().Contain("domain");
    }
}
