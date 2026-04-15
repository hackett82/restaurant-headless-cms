using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;

namespace PFChangs.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Pages.AnyAsync())
            return;

        var heroJson = """
            {
              "headline": "It's a Great Day for P.F. Chang's",
              "subheading": "Asian-inspired dishes made from scratch every day using bold ingredients"
            }
            """;

        db.Pages.Add(new Page
        {
            Slug = "home",
            Title = "P.F. Chang's | Asian Inspired | Chinese Food Restaurant",
            HeroJson = heroJson,
            SectionsJson = "[]",
            IsPublished = true
        });

        db.Promotions.AddRange(
            new Promotion
            {
                Title = "Happy Hour",
                Body = "Join us Monday–Friday from 3–6 PM for half-price appetizers and drink specials.",
                ImageUrl = "/images/promos/happy-hour.jpg",
                Domain = "homepage",
                IsActive = true
            },
            new Promotion
            {
                Title = "Lunar New Year",
                Body = "Celebrate the Year of the Snake with our limited-time Lunar New Year menu.",
                ImageUrl = "/images/promos/lunar-new-year.jpg",
                Domain = "homepage",
                IsActive = true
            },
            new Promotion
            {
                Title = "P.F. Chang's For Two",
                Body = "Treat someone special to a two-course dinner built for sharing.",
                ImageUrl = "/images/promos/for-two.jpg",
                Domain = "homepage",
                IsActive = true
            }
        );

        await db.SaveChangesAsync();
    }
}
