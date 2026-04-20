using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;

namespace PFChangs.Tests.Controllers;

public class LtoControllerTests
{
    private readonly ILtoRepository _repo = Substitute.For<ILtoRepository>();
    private readonly LtoController _sut;

    public LtoControllerTests() => _sut = new LtoController(_repo);

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static LtoSection MakeSection() => new()
    {
        Id = 1,
        Title = "Flavor in Bloom Menu",
        SubheadLine1 = "Celebrate the season with P.F. Chang's.",
        SubheadLine2 = "Fresh, vibrant flavors.",
        UpdatedAt = DateTime.UtcNow
    };

    private static LtoItem MakeItem(int id, int sortOrder, bool isEnabled = true) => new()
    {
        Id = id,
        SortOrder = sortOrder,
        IsEnabled = isEnabled,
        Name = $"Dish {sortOrder}",
        ImageUrl = $"/images/dish-{sortOrder}.jpg",
        OrderNowUrl = "https://order.pfchangs.com/",
        SeeDetailsUrl = "/menu",
        UpdatedAt = DateTime.UtcNow
    };

    // ── GetSection ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetSection_Returns200_WithSectionDto()
    {
        _repo.GetSectionAsync().Returns(MakeSection());

        var result = await _sut.GetSection();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LtoSectionDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
        body.Data!.Title.Should().Be("Flavor in Bloom Menu");
        body.Data.SubheadLine1.Should().Be("Celebrate the season with P.F. Chang's.");
    }

    [Fact]
    public async Task GetSection_MapsAllFields()
    {
        var section = MakeSection();
        _repo.GetSectionAsync().Returns(section);

        var result = await _sut.GetSection();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LtoSectionDto>>().Subject;
        body.Data!.Id.Should().Be(1);
        body.Data.IsEnabled.Should().BeTrue();
        body.Data.SubheadLine2.Should().Be("Fresh, vibrant flavors.");
    }

    // ── UpdateSection ─────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateSection_Returns200_WithUpdatedDto()
    {
        var req = new UpdateLtoSectionRequest(true, "above", "New Title", "Line 1", "Line 2");
        var updated = MakeSection();
        updated.Title = "New Title";
        _repo.UpdateSectionAsync(req).Returns(updated);

        var result = await _sut.UpdateSection(req);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LtoSectionDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.Title.Should().Be("New Title");
    }

    [Fact]
    public async Task UpdateSection_ForwardsRequestToRepository()
    {
        var req = new UpdateLtoSectionRequest(true, "above", "Title", "Sub 1", "Sub 2");
        _repo.UpdateSectionAsync(req).Returns(MakeSection());

        await _sut.UpdateSection(req);

        await _repo.Received(1).UpdateSectionAsync(req);
    }

    // ── GetItems ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetItems_Returns200_WithAllEightItems()
    {
        var items = Enumerable.Range(1, 8).Select(i => MakeItem(i, i)).ToList();
        _repo.GetAllItemsAsync().Returns(items);

        var result = await _sut.GetItems();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<List<LtoItemDto>>>().Subject;
        body.Success.Should().BeTrue();
        body.Data.Should().HaveCount(8);
    }

    [Fact]
    public async Task GetItems_MapsAllFields()
    {
        var item = MakeItem(3, 3, isEnabled: false);
        _repo.GetAllItemsAsync().Returns(new List<LtoItem> { item });

        var result = await _sut.GetItems();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<List<LtoItemDto>>>().Subject;
        var dto = body.Data![0];
        dto.Id.Should().Be(3);
        dto.SortOrder.Should().Be(3);
        dto.IsEnabled.Should().BeFalse();
        dto.Name.Should().Be("Dish 3");
        dto.ImageUrl.Should().Be("/images/dish-3.jpg");
        dto.OrderNowUrl.Should().Be("https://order.pfchangs.com/");
        dto.SeeDetailsUrl.Should().Be("/menu");
    }

    // ── GetEnabledItems ───────────────────────────────────────────────────────

    [Fact]
    public async Task GetEnabledItems_Returns200_WithOnlyEnabledItems()
    {
        var enabled = new List<LtoItem> { MakeItem(1, 1), MakeItem(3, 3) };
        _repo.GetEnabledItemsAsync().Returns(enabled);

        var result = await _sut.GetEnabledItems();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<List<LtoItemDto>>>().Subject;
        body.Success.Should().BeTrue();
        body.Data.Should().HaveCount(2);
        body.Data!.Should().OnlyContain(i => i.IsEnabled);
    }

    [Fact]
    public async Task GetEnabledItems_CallsCorrectRepositoryMethod()
    {
        _repo.GetEnabledItemsAsync().Returns(new List<LtoItem>());

        await _sut.GetEnabledItems();

        await _repo.Received(1).GetEnabledItemsAsync();
        await _repo.DidNotReceive().GetAllItemsAsync();
    }

    // ── UpdateItem ────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateItem_Returns200_WhenItemExists()
    {
        var req = new UpdateLtoItemRequest(true, "Updated Dish", "/images/new.jpg", "https://order.pfchangs.com/", "/menu");
        _repo.UpdateItemAsync(2, req).Returns(MakeItem(2, 2));

        var result = await _sut.UpdateItem(2, req);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LtoItemDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateItem_Returns404_WhenItemNotFound()
    {
        var req = new UpdateLtoItemRequest(true, null, null, null, null);
        _repo.UpdateItemAsync(99, req).Returns((LtoItem?)null);

        var result = await _sut.UpdateItem(99, req);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var body = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
        body.Errors.Should().ContainKey("general");
    }

    [Fact]
    public async Task UpdateItem_ForwardsIdAndRequestToRepository()
    {
        var req = new UpdateLtoItemRequest(false, "Dish", null, null, null);
        _repo.UpdateItemAsync(5, req).Returns(MakeItem(5, 5, isEnabled: false));

        await _sut.UpdateItem(5, req);

        await _repo.Received(1).UpdateItemAsync(5, req);
    }

    // ── AddItem ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task AddItem_Returns200_WithNewItemDto()
    {
        var existingItems = Enumerable.Range(1, 5).Select(i => MakeItem(i, i)).ToList();
        _repo.GetAllItemsAsync().Returns(existingItems);
        var newItem = MakeItem(6, 6);
        _repo.AddItemAsync().Returns((newItem, 6));

        var result = await _sut.AddItem();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<LtoItemDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.SortOrder.Should().Be(6);
    }

    [Fact]
    public async Task AddItem_Returns400_WhenAtMaximum()
    {
        var maxItems = Enumerable.Range(1, 15).Select(i => MakeItem(i, i)).ToList();
        _repo.GetAllItemsAsync().Returns(maxItems);

        var result = await _sut.AddItem();

        var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var body = bad.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
    }

    // ── DeleteItem ────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteItem_Returns200_WhenDeleted()
    {
        _repo.DeleteItemAsync(3).Returns((true, 7, (string?)null));

        var result = await _sut.DeleteItem(3);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task DeleteItem_Returns400_WhenAtMinimum()
    {
        _repo.DeleteItemAsync(1).Returns((false, 3, "Cannot remove item: minimum of 3 items required."));

        var result = await _sut.DeleteItem(1);

        var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var body = bad.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteItem_Returns400_WhenNotFound()
    {
        _repo.DeleteItemAsync(99).Returns((false, 5, "LTO item 99 not found."));

        var result = await _sut.DeleteItem(99);

        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
