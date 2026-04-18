using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using PFChangs.Core.DTOs;
using PFChangs.Core.Services;
using PFChangs.Infrastructure.Data;

namespace PFChangs.Infrastructure.Services;

public class SeedValidationService : ISeedValidationService
{
    private readonly AppDbContext _db;
    private readonly IHostEnvironment _env;

    public SeedValidationService(AppDbContext db, IHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<SeedStatusDto> GetStatusAsync()
    {
        var homePage = await _db.Pages.FirstOrDefaultAsync(p => p.Slug == "home");
        bool homeHasContent = homePage is not null && !string.IsNullOrEmpty(homePage.HeroCTAPrimaryText);
        int homeCount = homePage is not null ? 1 : 0;

        int promoCount = await _db.Promotions.CountAsync();
        bool isProd = _env.IsProduction();

        string homeStatus = isProd ? "locked" : homeHasContent ? "seeded" : "empty";
        string promoStatus = isProd ? "locked" : promoCount > 0 ? "seeded" : "empty";

        return new SeedStatusDto(
            HomePage: new SeedCategoryStatus("Home Page", homeStatus, homeCount),
            Promotions: new SeedCategoryStatus("Promotions", promoStatus, promoCount),
            IsProductionEnvironment: isProd
        );
    }

    public async Task<SeedStatusDto> FillMissingAsync()
    {
        await DataSeeder.SeedAsync(_db, isProduction: false);
        return await GetStatusAsync();
    }
}
