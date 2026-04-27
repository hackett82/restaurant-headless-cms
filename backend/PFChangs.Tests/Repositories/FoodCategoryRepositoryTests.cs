using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;
using PFChangs.Core.Repositories;
using PFChangs.Infrastructure.Data;
using PFChangs.Infrastructure.Repositories;

namespace PFChangs.Tests.Repositories;

// SQLite in-memory is used because the EF in-memory provider does not support
// filtered includes (.Include(c => c.Items.Where(...))) or ordered includes.
public class FoodCategoryRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly FoodCategoryRepository _sut;

    public FoodCategoryRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _sut = new FoodCategoryRepository(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private FoodCategory SeedCategory(string name = "Flavor in Bloom", string slug = "flavor-in-bloom-menu",
        bool isVisible = true, int sortOrder = 1)
    {
        var cat = new FoodCategory
        {
            Name = name,
            Slug = slug,
            Description = "Celebrate the season.",
            IsVisible = isVisible,
            SortOrder = sortOrder,
            UpdatedAt = DateTime.UtcNow
        };
        _db.FoodCategories.Add(cat);
        _db.SaveChanges();
        // Clear tracker so repository queries hit SQLite rather than the identity map.
        // Without this, EF navigation fix-up bypasses filtered/ordered includes.
        _db.ChangeTracker.Clear();
        return cat;
    }

    private FoodItem SeedItem(int categoryId, string name = "Dish", int sortOrder = 1, bool isVisible = true)
    {
        var item = new FoodItem
        {
            FoodCategoryId = categoryId,
            Name = name,
            Slug = name.ToLower().Replace(' ', '-'),
            IsSpicy = false,
            IsVegetarian = false,
            HasGlutenFreeOption = false,
            IsNew = false,
            IsRawItem = false,
            OloUrl = null,
            SortOrder = sortOrder,
            IsVisible = isVisible,
            UpdatedAt = DateTime.UtcNow
        };
        _db.FoodItems.Add(item);
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
        return item;
    }

    // ── GetAll ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ReturnsAllCategories()
    {
        SeedCategory("Lunch", "lunch-menu");
        SeedCategory("Dinner", "dinner-menu");

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoCategoriesExist()
    {
        var result = await _sut.GetAllAsync();

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_OrdersBySortOrderThenName()
    {
        SeedCategory("Beverages", "beverages-menu", sortOrder: 2);
        SeedCategory("Appetizers", "appetizers-menu", sortOrder: 1);
        SeedCategory("Desserts", "desserts-menu", sortOrder: 2);

        var result = await _sut.GetAllAsync();

        result.Select(c => c.Name).Should().Equal("Appetizers", "Beverages", "Desserts");
    }

    // ── GetById ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ReturnsCategoryWithItems()
    {
        var cat = SeedCategory();
        SeedItem(cat.Id, "Miso Soup", sortOrder: 1);
        SeedItem(cat.Id, "Dumplings", sortOrder: 2);

        var result = await _sut.GetByIdAsync(cat.Id);

        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenCategoryNotFound()
    {
        var result = await _sut.GetByIdAsync(999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetById_IncludesHiddenItems()
    {
        var cat = SeedCategory();
        SeedItem(cat.Id, "Visible Dish", isVisible: true);
        SeedItem(cat.Id, "Hidden Dish", isVisible: false);

        var result = await _sut.GetByIdAsync(cat.Id);

        result!.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_OrdersItemsBySortOrder()
    {
        var cat = SeedCategory();
        SeedItem(cat.Id, "Second", sortOrder: 2);
        SeedItem(cat.Id, "First", sortOrder: 1);

        var result = await _sut.GetByIdAsync(cat.Id);

        result!.Items.Select(i => i.Name).Should().Equal("First", "Second");
    }

    // ── GetBySlug ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetBySlug_ReturnsCategory_WhenVisibleAndSlugMatches()
    {
        SeedCategory("Flavor in Bloom", "flavor-in-bloom-menu", isVisible: true);

        var result = await _sut.GetBySlugAsync("flavor-in-bloom-menu");

        result.Should().NotBeNull();
        result!.Name.Should().Be("Flavor in Bloom");
    }

    [Fact]
    public async Task GetBySlug_ReturnsNull_WhenCategoryIsHidden()
    {
        SeedCategory(isVisible: false);

        var result = await _sut.GetBySlugAsync("flavor-in-bloom-menu");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetBySlug_ReturnsNull_WhenSlugNotFound()
    {
        var result = await _sut.GetBySlugAsync("nonexistent-menu");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetBySlug_ExcludesHiddenItems()
    {
        var cat = SeedCategory();
        SeedItem(cat.Id, "Visible Dish", isVisible: true);
        SeedItem(cat.Id, "Hidden Dish", isVisible: false);

        var result = await _sut.GetBySlugAsync(cat.Slug);

        result!.Items.Should().HaveCount(1);
        result.Items.First().Name.Should().Be("Visible Dish");
    }

    [Fact]
    public async Task GetBySlug_OrdersVisibleItemsBySortOrder()
    {
        var cat = SeedCategory();
        SeedItem(cat.Id, "Second", sortOrder: 2);
        SeedItem(cat.Id, "First", sortOrder: 1);

        var result = await _sut.GetBySlugAsync(cat.Slug);

        result!.Items.Select(i => i.Name).Should().Equal("First", "Second");
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_PersistsCategory()
    {
        var request = new CreateFoodCategoryRequest("Summer Rolls", "summer-rolls-menu", "Fresh summer dishes.", true, 3);

        var result = await _sut.CreateAsync(request);

        var stored = await _db.FoodCategories.FindAsync(result.Id);
        stored.Should().NotBeNull();
        stored!.Name.Should().Be("Summer Rolls");
        stored.Slug.Should().Be("summer-rolls-menu");
        stored.Description.Should().Be("Fresh summer dishes.");
        stored.IsVisible.Should().BeTrue();
        stored.SortOrder.Should().Be(3);
    }

    [Fact]
    public async Task Create_ReturnsPersistedCategory_WithAssignedId()
    {
        var request = new CreateFoodCategoryRequest("New Category", "new-category-menu", null, true, 0);

        var result = await _sut.CreateAsync(request);

        result.Id.Should().BeGreaterThan(0);
    }

    // ── Update ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ModifiesAllFields()
    {
        var cat = SeedCategory();
        var request = new UpdateFoodCategoryRequest("New Name", "new-name-menu", "New desc.", false, 9);

        var result = await _sut.UpdateAsync(cat.Id, request);

        result.Should().NotBeNull();
        result!.Name.Should().Be("New Name");
        result.Slug.Should().Be("new-name-menu");
        result.Description.Should().Be("New desc.");
        result.IsVisible.Should().BeFalse();
        result.SortOrder.Should().Be(9);
    }

    [Fact]
    public async Task Update_PersistsChangesToDatabase()
    {
        var cat = SeedCategory();
        var request = new UpdateFoodCategoryRequest("Updated", "updated-menu", null, false, 5);

        await _sut.UpdateAsync(cat.Id, request);

        var stored = await _db.FoodCategories.AsNoTracking().FirstAsync(c => c.Id == cat.Id);
        stored.Name.Should().Be("Updated");
        stored.IsVisible.Should().BeFalse();
    }

    [Fact]
    public async Task Update_ReturnsNull_WhenCategoryNotFound()
    {
        var request = new UpdateFoodCategoryRequest("X", "x-menu", null, true, 0);

        var result = await _sut.UpdateAsync(999, request);

        result.Should().BeNull();
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_RemovesCategory_ReturnsTrue()
    {
        var cat = SeedCategory();

        var result = await _sut.DeleteAsync(cat.Id);

        result.Should().BeTrue();
        _db.FoodCategories.Any(c => c.Id == cat.Id).Should().BeFalse();
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenCategoryNotFound()
    {
        var result = await _sut.DeleteAsync(999);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task Delete_CascadesItems()
    {
        var cat = SeedCategory();
        SeedItem(cat.Id, "Dish 1");
        SeedItem(cat.Id, "Dish 2");

        await _sut.DeleteAsync(cat.Id);

        _db.FoodItems.Any(i => i.FoodCategoryId == cat.Id).Should().BeFalse();
    }

    // ── AddItem ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task AddItem_PersistsItem()
    {
        var cat = SeedCategory();
        var request = new CreateFoodItemRequest("Miso Dumplings", "miso-dumplings", null, "/img.jpg",
            true, false, true, false, false, null, 1, true);

        var result = await _sut.AddItemAsync(cat.Id, request);

        var stored = await _db.FoodItems.FindAsync(result.Id);
        stored.Should().NotBeNull();
        stored!.Name.Should().Be("Miso Dumplings");
        stored.FoodCategoryId.Should().Be(cat.Id);
        stored.IsSpicy.Should().BeTrue();
        stored.HasGlutenFreeOption.Should().BeTrue();
    }

    [Fact]
    public async Task AddItem_ReturnsItemWithAssignedId()
    {
        var cat = SeedCategory();
        var request = new CreateFoodItemRequest("Dish", null, null, null, false, false, false, false, false, null, 0, true);

        var result = await _sut.AddItemAsync(cat.Id, request);

        result.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task AddItem_SetsAllFlags()
    {
        var cat = SeedCategory();
        var request = new CreateFoodItemRequest("Dish", "dish", null, null, true, true, true, true, true, "https://olo.com/", 5, false);

        var result = await _sut.AddItemAsync(cat.Id, request);

        result.IsSpicy.Should().BeTrue();
        result.IsVegetarian.Should().BeTrue();
        result.HasGlutenFreeOption.Should().BeTrue();
        result.IsNew.Should().BeTrue();
        result.IsRawItem.Should().BeTrue();
        result.OloUrl.Should().Be("https://olo.com/");
        result.SortOrder.Should().Be(5);
        result.IsVisible.Should().BeFalse();
    }

    [Fact]
    public async Task AddItem_PersistsDescription()
    {
        var cat = SeedCategory();
        var request = new CreateFoodItemRequest("Dish", null, "Rich umami broth.", null,
            false, false, false, false, false, null, 0, true);

        var result = await _sut.AddItemAsync(cat.Id, request);

        var stored = await _db.FoodItems.FindAsync(result.Id);
        stored!.Description.Should().Be("Rich umami broth.");
    }

    // ── UpdateItem ────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateItem_ModifiesAllFields()
    {
        var cat = SeedCategory();
        var item = SeedItem(cat.Id);
        var request = new UpdateFoodItemRequest("Updated Dish", "updated-dish", null, "/new.jpg",
            true, true, true, true, true, "https://olo.com/", 7, false);

        var result = await _sut.UpdateItemAsync(item.Id, request);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Updated Dish");
        result.Slug.Should().Be("updated-dish");
        result.ImageUrl.Should().Be("/new.jpg");
        result.IsSpicy.Should().BeTrue();
        result.IsVegetarian.Should().BeTrue();
        result.HasGlutenFreeOption.Should().BeTrue();
        result.IsNew.Should().BeTrue();
        result.IsRawItem.Should().BeTrue();
        result.OloUrl.Should().Be("https://olo.com/");
        result.SortOrder.Should().Be(7);
        result.IsVisible.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateItem_PersistsChangesToDatabase()
    {
        var cat = SeedCategory();
        var item = SeedItem(cat.Id, "Original");
        var request = new UpdateFoodItemRequest("Renamed", null, null, null, false, false, false, false, false, null, 0, true);

        await _sut.UpdateItemAsync(item.Id, request);

        var stored = await _db.FoodItems.AsNoTracking().FirstAsync(i => i.Id == item.Id);
        stored.Name.Should().Be("Renamed");
    }

    [Fact]
    public async Task UpdateItem_PersistsDescription()
    {
        var cat = SeedCategory();
        var item = SeedItem(cat.Id);
        var request = new UpdateFoodItemRequest("Dish", null, "Updated description.", null,
            false, false, false, false, false, null, 0, true);

        await _sut.UpdateItemAsync(item.Id, request);

        var stored = await _db.FoodItems.AsNoTracking().FirstAsync(i => i.Id == item.Id);
        stored.Description.Should().Be("Updated description.");
    }

    [Fact]
    public async Task UpdateItem_ReturnsNull_WhenItemNotFound()
    {
        var request = new UpdateFoodItemRequest("X", null, null, null, false, false, false, false, false, null, 0, true);

        var result = await _sut.UpdateItemAsync(999, request);

        result.Should().BeNull();
    }

    // ── DeleteItem ────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteItem_RemovesItem_ReturnsTrue()
    {
        var cat = SeedCategory();
        var item = SeedItem(cat.Id);

        var result = await _sut.DeleteItemAsync(item.Id);

        result.Should().BeTrue();
        _db.FoodItems.Any(i => i.Id == item.Id).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteItem_ReturnsFalse_WhenItemNotFound()
    {
        var result = await _sut.DeleteItemAsync(999);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteItem_DoesNotRemoveSiblingItems()
    {
        var cat = SeedCategory();
        var item1 = SeedItem(cat.Id, "Keep Me");
        var item2 = SeedItem(cat.Id, "Delete Me");

        await _sut.DeleteItemAsync(item2.Id);

        _db.FoodItems.Any(i => i.Id == item1.Id).Should().BeTrue();
    }

    [Fact]
    public async Task DeleteItem_DoesNotRemoveCategory()
    {
        var cat = SeedCategory();
        var item = SeedItem(cat.Id);

        await _sut.DeleteItemAsync(item.Id);

        _db.FoodCategories.Any(c => c.Id == cat.Id).Should().BeTrue();
    }
}
