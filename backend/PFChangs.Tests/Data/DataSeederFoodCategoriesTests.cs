using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Tests.Data;

public class DataSeederFoodCategoriesTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;

    public DataSeederFoodCategoriesTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private Task RunSeedAsync() => DataSeeder.SeedAsync(_db, isProduction: false);

    private async Task<List<Core.Entities.FoodItem>> GetAppetizersItemsAsync()
    {
        var catId = (await _db.FoodCategories.FirstAsync(c => c.Slug == "appetizers")).Id;
        return await _db.FoodItems
            .Where(i => i.FoodCategoryId == catId)
            .OrderBy(i => i.SortOrder)
            .ToListAsync();
    }

    // ── Category metadata ─────────────────────────────────────────────────────

    [Fact]
    public async Task SeedAsync_CreatesAppetizersCategory()
    {
        await RunSeedAsync();

        var exists = await _db.FoodCategories.AnyAsync(c => c.Slug == "appetizers");
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_Appetizers_HasCorrectName()
    {
        await RunSeedAsync();

        var cat = await _db.FoodCategories.FirstAsync(c => c.Slug == "appetizers");
        cat.Name.Should().Be("Appetizers");
    }

    [Fact]
    public async Task SeedAsync_Appetizers_IsVisible()
    {
        await RunSeedAsync();

        var cat = await _db.FoodCategories.FirstAsync(c => c.Slug == "appetizers");
        cat.IsVisible.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_Appetizers_HasSortOrder1()
    {
        await RunSeedAsync();

        var cat = await _db.FoodCategories.FirstAsync(c => c.Slug == "appetizers");
        cat.SortOrder.Should().Be(1);
    }

    [Fact]
    public async Task SeedAsync_Appetizers_HasNonEmptyDescription()
    {
        await RunSeedAsync();

        var cat = await _db.FoodCategories.FirstAsync(c => c.Slug == "appetizers");
        cat.Description.Should().NotBeNullOrWhiteSpace();
    }

    // ── Item count and ordering ───────────────────────────────────────────────

    [Fact]
    public async Task SeedAsync_Appetizers_Seeds13Items()
    {
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        items.Should().HaveCount(13);
    }

    [Fact]
    public async Task SeedAsync_Appetizers_ItemsHaveConsecutiveSortOrders1Through13()
    {
        await RunSeedAsync();

        var sortOrders = (await GetAppetizersItemsAsync()).Select(i => i.SortOrder);
        sortOrders.Should().Equal(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13);
    }

    [Fact]
    public async Task SeedAsync_Appetizers_AllItemsAreVisible()
    {
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        items.Should().AllSatisfy(i => i.IsVisible.Should().BeTrue());
    }

    [Fact]
    public async Task SeedAsync_Appetizers_AllItemsHaveNames()
    {
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        items.Should().AllSatisfy(i => i.Name.Should().NotBeNullOrWhiteSpace());
    }

    [Fact]
    public async Task SeedAsync_Appetizers_AllItemsHaveSlugs()
    {
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        items.Should().AllSatisfy(i => i.Slug.Should().NotBeNullOrWhiteSpace());
    }

    // ── Dietary flags ─────────────────────────────────────────────────────────

    [Fact]
    public async Task SeedAsync_MisoLobsterDumplings_IsMarkedNew()
    {
        await RunSeedAsync();

        var item = await GetItemAsync("miso-lobster-dumplings");
        item.IsNew.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_ButternutSquashDumplings_IsMarkedNew()
    {
        await RunSeedAsync();

        var item = await GetItemAsync("butternut-squash-dumplings");
        item.IsNew.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_ChangsLettuceWraps_IsVegetarian()
    {
        await RunSeedAsync();

        var item = await GetItemAsync("changs-lettuce-wraps");
        item.IsVegetarian.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_ChangsLettuceWraps_HasGlutenFreeOption()
    {
        await RunSeedAsync();

        var item = await GetItemAsync("changs-lettuce-wraps");
        item.HasGlutenFreeOption.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_Edamame_IsVegetarian()
    {
        await RunSeedAsync();

        var item = await GetItemAsync("edamame");
        item.IsVegetarian.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_DynamiteShrimp_IsSpicy()
    {
        await RunSeedAsync();

        var item = await GetItemAsync("dynamite-shrimp");
        item.IsSpicy.Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_NonSpicyItems_AreNotMarkedSpicy()
    {
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        var nonSpicySlugs = items
            .Where(i => i.Slug != "dynamite-shrimp")
            .Select(i => i.Slug);

        foreach (var slug in nonSpicySlugs)
        {
            var item = await GetItemAsync(slug!);
            item.IsSpicy.Should().BeFalse(because: $"{slug} should not be spicy");
        }
    }

    // ── Image and Olo URLs ────────────────────────────────────────────────────

    [Fact]
    public async Task SeedAsync_Appetizers_AllItemsHaveLocalImageUrls()
    {
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        items.Should().AllSatisfy(i =>
            i.ImageUrl.Should().StartWith("/images/live/"));
    }

    [Fact]
    public async Task SeedAsync_Appetizers_AllItemsHaveOloUrl()
    {
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        items.Should().AllSatisfy(i => i.OloUrl.Should().NotBeNullOrWhiteSpace());
    }

    // ── Idempotency ───────────────────────────────────────────────────────────

    [Fact]
    public async Task SeedAsync_CalledTwice_DoesNotDuplicateAppetizersCategory()
    {
        await RunSeedAsync();
        await RunSeedAsync();

        var count = await _db.FoodCategories.CountAsync(c => c.Slug == "appetizers");
        count.Should().Be(1);
    }

    [Fact]
    public async Task SeedAsync_CalledTwice_DoesNotDuplicateItems()
    {
        await RunSeedAsync();
        await RunSeedAsync();

        var items = await GetAppetizersItemsAsync();
        items.Should().HaveCount(13);
    }

    // ── Production guard ──────────────────────────────────────────────────────

    [Fact]
    public async Task SeedAsync_Production_DoesNotCreateAppetizersCategory()
    {
        await DataSeeder.SeedAsync(_db, isProduction: true);

        var exists = await _db.FoodCategories.AnyAsync(c => c.Slug == "appetizers");
        exists.Should().BeFalse();
    }

    // ── Helper ────────────────────────────────────────────────────────────────

    private async Task<Core.Entities.FoodItem> GetItemAsync(string slug)
    {
        var catId = (await _db.FoodCategories.FirstAsync(c => c.Slug == "appetizers")).Id;
        return await _db.FoodItems.FirstAsync(i => i.Slug == slug && i.FoodCategoryId == catId);
    }
}
