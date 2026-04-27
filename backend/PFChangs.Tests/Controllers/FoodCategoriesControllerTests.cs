using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PFChangs.Api.Controllers;
using PFChangs.Core.Common;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;

namespace PFChangs.Tests.Controllers;

public class FoodCategoriesControllerTests
{
    private readonly IFoodCategoryRepository _repo = Substitute.For<IFoodCategoryRepository>();
    private readonly FoodCategoriesController _sut;

    public FoodCategoriesControllerTests() => _sut = new FoodCategoriesController(_repo);

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static FoodCategory MakeCategory(int id = 1, bool isVisible = true) => new()
    {
        Id = id,
        Name = "Flavor in Bloom",
        Slug = "flavor-in-bloom-menu",
        Description = "Celebrate the season.",
        IsVisible = isVisible,
        SortOrder = 1,
        UpdatedAt = DateTime.UtcNow,
        Items = new List<FoodItem>()
    };

    private static FoodItem MakeItem(int id, int categoryId = 1) => new()
    {
        Id = id,
        FoodCategoryId = categoryId,
        Name = $"Dish {id}",
        Slug = $"dish-{id}",
        ImageUrl = $"/images/dish-{id}.jpg",
        IsSpicy = id % 2 == 0,
        IsVegetarian = false,
        HasGlutenFreeOption = true,
        IsNew = false,
        IsRawItem = false,
        OloUrl = null,
        SortOrder = id,
        IsVisible = true,
        UpdatedAt = DateTime.UtcNow,
        Category = null!
    };

    private static FoodCategory MakeCategoryWithItems(int itemCount = 3)
    {
        var cat = MakeCategory();
        cat.Items = Enumerable.Range(1, itemCount).Select(i => MakeItem(i)).ToList();
        return cat;
    }

    // ── GetAll ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_Returns200_WithSummaryList()
    {
        _repo.GetAllAsync().Returns(new List<FoodCategory> { MakeCategory(1), MakeCategory(2) });

        var result = await _sut.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<IReadOnlyList<FoodCategorySummaryDto>>>().Subject;
        body.Success.Should().BeTrue();
        body.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_Returns200_WithEmptyList_WhenNoCategories()
    {
        _repo.GetAllAsync().Returns(new List<FoodCategory>());

        var result = await _sut.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<IReadOnlyList<FoodCategorySummaryDto>>>().Subject;
        body.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_MapsSummaryFieldsCorrectly()
    {
        _repo.GetAllAsync().Returns(new List<FoodCategory> { MakeCategory(7) });

        var result = await _sut.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<IReadOnlyList<FoodCategorySummaryDto>>>().Subject;
        var dto = body.Data![0];
        dto.Id.Should().Be(7);
        dto.Name.Should().Be("Flavor in Bloom");
        dto.Slug.Should().Be("flavor-in-bloom-menu");
        dto.IsVisible.Should().BeTrue();
        dto.SortOrder.Should().Be(1);
    }

    // ── GetBySlug ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetBySlug_Returns200_WhenCategoryExists()
    {
        _repo.GetBySlugAsync("flavor-in-bloom-menu").Returns(MakeCategoryWithItems());

        var result = await _sut.GetBySlug("flavor-in-bloom-menu");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<FoodCategoryDto>>().Subject;
        body.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
    }

    [Fact]
    public async Task GetBySlug_Returns404_WhenCategoryNotFound()
    {
        _repo.GetBySlugAsync("nonexistent").Returns((FoodCategory?)null);

        var result = await _sut.GetBySlug("nonexistent");

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var body = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeFalse();
        body.Errors.Should().ContainKey("general");
    }

    [Fact]
    public async Task GetBySlug_MapsAllCategoryFields()
    {
        var cat = MakeCategoryWithItems(2);
        _repo.GetBySlugAsync("flavor-in-bloom-menu").Returns(cat);

        var result = await _sut.GetBySlug("flavor-in-bloom-menu");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<FoodCategoryDto>>().Subject;
        var dto = body.Data!;
        dto.Id.Should().Be(1);
        dto.Name.Should().Be("Flavor in Bloom");
        dto.Slug.Should().Be("flavor-in-bloom-menu");
        dto.Description.Should().Be("Celebrate the season.");
        dto.IsVisible.Should().BeTrue();
        dto.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetBySlug_MapsItemFieldsCorrectly()
    {
        var cat = MakeCategory();
        cat.Items = new List<FoodItem> { MakeItem(5) };
        _repo.GetBySlugAsync("flavor-in-bloom-menu").Returns(cat);

        var result = await _sut.GetBySlug("flavor-in-bloom-menu");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<FoodCategoryDto>>().Subject;
        var item = body.Data!.Items[0];
        item.Id.Should().Be(5);
        item.Name.Should().Be("Dish 5");
        item.Slug.Should().Be("dish-5");
        item.ImageUrl.Should().Be("/images/dish-5.jpg");
        item.HasGlutenFreeOption.Should().BeTrue();
    }

    // ── GetById ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Returns200_WhenCategoryExists()
    {
        _repo.GetByIdAsync(1).Returns(MakeCategoryWithItems());

        var result = await _sut.GetById(1);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<FoodCategoryDto>>().Subject;
        body.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetById_Returns404_WhenCategoryNotFound()
    {
        _repo.GetByIdAsync(99).Returns((FoodCategory?)null);

        var result = await _sut.GetById(99);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Returns201_WithNewCategorySummary()
    {
        var body = new WriteFoodCategoryRequest("Flavor in Bloom", "flavor-in-bloom-menu", "Desc", true, 1);
        var created = MakeCategory();
        _repo.CreateAsync(Arg.Any<CreateFoodCategoryRequest>()).Returns(created);

        var result = await _sut.Create(body);

        var createdAt = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var response = createdAt.Value.Should().BeOfType<ApiResponse<FoodCategorySummaryDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Slug.Should().Be("flavor-in-bloom-menu");
    }

    [Fact]
    public async Task Create_ForwardsRequestToRepository()
    {
        var body = new WriteFoodCategoryRequest("Flavor in Bloom", "flavor-in-bloom-menu", null, true, 0);
        _repo.CreateAsync(Arg.Any<CreateFoodCategoryRequest>()).Returns(MakeCategory());

        await _sut.Create(body);

        await _repo.Received(1).CreateAsync(Arg.Is<CreateFoodCategoryRequest>(r =>
            r.Name == "Flavor in Bloom" &&
            r.Slug == "flavor-in-bloom-menu" &&
            r.IsVisible == true));
    }

    // ── Update ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_Returns200_WhenCategoryExists()
    {
        var body = new WriteFoodCategoryRequest("Updated Name", "updated-menu", null, false, 2);
        var updated = MakeCategory();
        updated.Name = "Updated Name";
        updated.IsVisible = false;
        _repo.UpdateAsync(1, Arg.Any<UpdateFoodCategoryRequest>()).Returns(updated);

        var result = await _sut.Update(1, body);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponse<FoodCategorySummaryDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Name.Should().Be("Updated Name");
        response.Data.IsVisible.Should().BeFalse();
    }

    [Fact]
    public async Task Update_Returns404_WhenCategoryNotFound()
    {
        var body = new WriteFoodCategoryRequest("X", "x-menu", null, true, 0);
        _repo.UpdateAsync(99, Arg.Any<UpdateFoodCategoryRequest>()).Returns((FoodCategory?)null);

        var result = await _sut.Update(99, body);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        response.Success.Should().BeFalse();
    }

    [Fact]
    public async Task Update_ForwardsIdAndRequestToRepository()
    {
        var body = new WriteFoodCategoryRequest("Name", "name-menu", "Desc", false, 3);
        _repo.UpdateAsync(5, Arg.Any<UpdateFoodCategoryRequest>()).Returns(MakeCategory());

        await _sut.Update(5, body);

        await _repo.Received(1).UpdateAsync(5, Arg.Is<UpdateFoodCategoryRequest>(r =>
            r.Name == "Name" &&
            r.Slug == "name-menu" &&
            r.SortOrder == 3));
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_Returns204_WhenDeleted()
    {
        _repo.DeleteAsync(1).Returns(true);

        var result = await _sut.Delete(1);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_Returns404_WhenCategoryNotFound()
    {
        _repo.DeleteAsync(99).Returns(false);

        var result = await _sut.Delete(99);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        response.Success.Should().BeFalse();
    }

    // ── AddItem ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task AddItem_Returns200_WithNewItemDto()
    {
        var body = new WriteFoodItemRequest("Miso Dumplings", "miso-dumplings", null, "/img.jpg", true, false, false, true, false, null, 1, true);
        var newItem = MakeItem(10);
        _repo.AddItemAsync(1, Arg.Any<CreateFoodItemRequest>()).Returns(newItem);

        var result = await _sut.AddItem(1, body);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponse<FoodItemDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Id.Should().Be(10);
    }

    [Fact]
    public async Task AddItem_ForwardsAllFlagsToRepository()
    {
        var body = new WriteFoodItemRequest("Dish", "dish", null, null, true, false, true, false, true, "https://olo.com/", 2, false);
        _repo.AddItemAsync(3, Arg.Any<CreateFoodItemRequest>()).Returns(MakeItem(1, 3));

        await _sut.AddItem(3, body);

        await _repo.Received(1).AddItemAsync(3, Arg.Is<CreateFoodItemRequest>(r =>
            r.Name == "Dish" &&
            r.IsSpicy == true &&
            r.HasGlutenFreeOption == true &&
            r.IsRawItem == true &&
            r.OloUrl == "https://olo.com/" &&
            r.IsVisible == false));
    }

    [Fact]
    public async Task AddItem_ForwardsDescriptionToRepository()
    {
        var body = new WriteFoodItemRequest("Dish", null, "Great with noodles.", null, false, false, false, false, false, null, 0, true);
        _repo.AddItemAsync(1, Arg.Any<CreateFoodItemRequest>()).Returns(MakeItem(1));

        await _sut.AddItem(1, body);

        await _repo.Received(1).AddItemAsync(1, Arg.Is<CreateFoodItemRequest>(r =>
            r.Description == "Great with noodles."));
    }

    // ── UpdateItem ────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateItem_Returns200_WhenItemExists()
    {
        var body = new WriteFoodItemRequest("Updated Dish", null, null, null, false, false, false, false, false, null, 1, true);
        var updated = MakeItem(5);
        updated.Name = "Updated Dish";
        _repo.UpdateItemAsync(5, Arg.Any<UpdateFoodItemRequest>()).Returns(updated);

        var result = await _sut.UpdateItem(1, 5, body);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponse<FoodItemDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Name.Should().Be("Updated Dish");
    }

    [Fact]
    public async Task UpdateItem_Returns404_WhenItemNotFound()
    {
        var body = new WriteFoodItemRequest("X", null, null, null, false, false, false, false, false, null, 0, true);
        _repo.UpdateItemAsync(99, Arg.Any<UpdateFoodItemRequest>()).Returns((FoodItem?)null);

        var result = await _sut.UpdateItem(1, 99, body);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task UpdateItem_ForwardsItemIdToRepository()
    {
        var body = new WriteFoodItemRequest("Dish", null, null, null, false, false, false, false, false, null, 0, true);
        _repo.UpdateItemAsync(7, Arg.Any<UpdateFoodItemRequest>()).Returns(MakeItem(7));

        await _sut.UpdateItem(1, 7, body);

        await _repo.Received(1).UpdateItemAsync(7, Arg.Any<UpdateFoodItemRequest>());
    }

    [Fact]
    public async Task UpdateItem_ForwardsDescriptionToRepository()
    {
        var body = new WriteFoodItemRequest("Dish", null, "Updated description.", null, false, false, false, false, false, null, 0, true);
        _repo.UpdateItemAsync(5, Arg.Any<UpdateFoodItemRequest>()).Returns(MakeItem(5));

        await _sut.UpdateItem(1, 5, body);

        await _repo.Received(1).UpdateItemAsync(5, Arg.Is<UpdateFoodItemRequest>(r =>
            r.Description == "Updated description."));
    }

    // ── DeleteItem ────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteItem_Returns204_WhenDeleted()
    {
        _repo.DeleteItemAsync(3).Returns(true);

        var result = await _sut.DeleteItem(1, 3);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteItem_Returns404_WhenItemNotFound()
    {
        _repo.DeleteItemAsync(99).Returns(false);

        var result = await _sut.DeleteItem(1, 99);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        response.Success.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteItem_ForwardsItemIdToRepository()
    {
        _repo.DeleteItemAsync(4).Returns(true);

        await _sut.DeleteItem(1, 4);

        await _repo.Received(1).DeleteItemAsync(4);
        await _repo.DidNotReceive().DeleteItemAsync(1);
    }
}
