using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;

namespace PFChangs.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db, bool isProduction = false)
    {
        if (isProduction)
            return;

        await SeedHomePageAsync(db);
        await SeedPromotionsAsync(db);
        await SeedCarouselSlidesAsync(db);
        await SeedLtoAsync(db);
        await SeedFoodCategoriesAsync(db);
    }

    private static async Task SeedHomePageAsync(AppDbContext db)
    {
        var homePage = await db.Pages.FirstOrDefaultAsync(p => p.Slug == "home");

        if (homePage is null)
        {
            homePage = new Page
            {
                Slug = "home",
                Title = "P.F. Chang's | Handcrafted Food | Dine-In, To Go & Catering",
                HeroJson = """{"backgroundImage": "/images/live/wine-wed-web.jpg"}""",
                SectionsJson = BuildSectionsJson(),
                IsPublished = true
            };
            db.Pages.Add(homePage);
        }

        // Backfill CMS hero fields whether page is new or already existed
        if (string.IsNullOrEmpty(homePage.HeroCTAPrimaryText))
        {
            // Content sourced verbatim from recon/content.md (Wine Wednesday slide — primary text slide)
            homePage.HeroHeadline = "Join Us For Wine Wednesday";
            homePage.HeroSubheading = "Every Wednesday*, enjoy half-price bottles of wine and champagne all day long. Reserve a table today!";
            homePage.HeroCTAPrimaryText = "Make a Reservation";
            homePage.HeroCTAPrimaryUrl = "/reservations";
            homePage.HeroCTASecondaryText = "Learn More";
            homePage.HeroCTASecondaryUrl = "/offers/wine-wednesday";
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedPromotionsAsync(AppDbContext db)
    {
        if (await db.Promotions.AnyAsync())
            return;

        db.Promotions.AddRange(
            new Promotion
            {
                Title = "Flavor in Bloom",
                Body = "Celebrate the season with P.F. Chang's limited-time Flavor in Bloom menu — fresh, vibrant dishes inspired by cherry blossom season.",
                ImageUrl = "/images/live/wine-wed-home.jpg",
                Domain = "homepage",
                IsActive = true
            },
            new Promotion
            {
                Title = "Wine Wednesday",
                Body = "Every Wednesday*, enjoy half-price bottles of wine and champagne all day long. Bring your friends or coworkers and unwind with your favorite pours.",
                ImageUrl = "/images/live/wine-wed-home.jpg",
                Domain = "homepage",
                IsActive = true
            },
            new Promotion
            {
                Title = "Lunch Specials",
                Body = "Enjoy lunch specials starting at $13.99*. Available Monday–Friday during lunch hours at participating locations.",
                ImageUrl = "/images/live/lunch_specials_web.jpg",
                Domain = "homepage",
                IsActive = true
            }
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedCarouselSlidesAsync(AppDbContext db)
    {
        if (await db.CarouselSlides.AnyAsync())
            return;

        db.CarouselSlides.AddRange(
            new Core.Entities.CarouselSlide
            {
                SlotIndex = 1,
                IsEnabled = true,
                HeroHeadline = "Flavor in Bloom",
                HeroSubheading = "Celebrate the season with our limited-time spring menu — fresh, vibrant dishes inspired by cherry blossom season.",
                PrimaryCTAText = "Make a Reservation",
                PrimaryCTAUrl = "/reservations",
                SecondaryCTAText = null,
                SecondaryCTAUrl = null,
                BackgroundVideoUrl = "https://www.pfchangs.com/videos/default-source/home/pfc-bloom-web.mp4"
            },
            new Core.Entities.CarouselSlide
            {
                SlotIndex = 2,
                IsEnabled = true,
                HeroHeadline = "Join Us For Wine Wednesday",
                HeroSubheading = "Every Wednesday*, enjoy half-price bottles of wine and champagne all day long. Reserve a table today!",
                PrimaryCTAText = "Learn More",
                PrimaryCTAUrl = "/offers/wine-wednesday",
                SecondaryCTAText = null,
                SecondaryCTAUrl = null,
                BackgroundImageUrl = "/images/live/wine-wed-web.jpg"
            },
            new Core.Entities.CarouselSlide
            {
                SlotIndex = 3,
                IsEnabled = true,
                HeroHeadline = "Lunch Specials Starting at $13.99*",
                HeroSubheading = "Individual portions of our most popular entrees each served with soup or salad, plus your choice of rice.",
                PrimaryCTAText = "Make a Reservation",
                PrimaryCTAUrl = "/reservations",
                SecondaryCTAText = null,
                SecondaryCTAUrl = null,
                BackgroundImageUrl = "/images/live/lunch_specials_web.jpg"
            },
            new Core.Entities.CarouselSlide { SlotIndex = 4, IsEnabled = false },
            new Core.Entities.CarouselSlide { SlotIndex = 5, IsEnabled = false },
            new Core.Entities.CarouselSlide { SlotIndex = 6, IsEnabled = false },
            new Core.Entities.CarouselSlide { SlotIndex = 7, IsEnabled = false },
            new Core.Entities.CarouselSlide { SlotIndex = 8, IsEnabled = false }
        );

        await db.SaveChangesAsync();
    }

    private static string BuildSectionsJson() => """
        [
          {
            "type": "menu-card-carousel",
            "heading": "Flavor in Bloom Menu",
            "items": [
              { "name": "Miso Lobster Dumplings",     "imageUrl": "/images/live/miso-lobster-dumpling-new.jpg" },
              { "name": "Butternut Squash Dumplings", "imageUrl": "/images/live/butternut-squash-dumpling.jpg" },
              { "name": "Mandarin Crunch Salad",      "imageUrl": "/images/live/mandarincrunchsalad.jpg" },
              { "name": "Firecracker Shrimp",         "imageUrl": "/images/live/firecracker_shrimp_1200x800.jpg" },
              { "name": "Miso Glazed Salmon",         "imageUrl": "/images/live/misoglazedsalmon-1200x800213e2546-2aaf-40c0-a743-d6611637abf5.jpg" },
              { "name": "Chicken With Broccoli",      "imageUrl": "/images/live/chicken_w_broccoli_1200x800.jpg" },
              { "name": "Banana Spring Rolls",        "imageUrl": "/images/live/banana-spring-rolls9a697d9f-ddc7-4685-ba6c-9d6e3678109c.jpg" },
              { "name": "New York-Style Cheesecake",  "imageUrl": "/images/live/new-york-style-cheesecake34eab6d6-30a8-4153-b273-1cc4fbdea528.jpg" }
            ]
          },
          {
            "type": "editorial-promo",
            "heading": "Join Us For Wine Wednesday",
            "body": "Every Wednesday*, enjoy half-price bottles of wine and champagne all day long. Reserve a table today!",
            "cta": { "label": "LEARN MORE", "href": "/offers/wine-wednesday", "variant": "red" },
            "imageUrl": "/images/live/wine-wed-home.jpg",
            "imageAlt": "Friends toasting with wine glasses at P.F. Chang's"
          },
          {
            "type": "rewards-signup",
            "heading": "More Flavors. More Rewards.",
            "body": "Sign up for 10% back in Chang's Ca$h\u00ae on all eligible purchases, free edamame every time you dine-in, a birthday reward, & exclusive VIP surprises!",
            "finePrint": "*Terms & conditions apply.",
            "cta": { "label": "SIGN UP NOW", "href": "/rewards", "variant": "red" },
            "badgeImageUrl": "/images/live/rewards-homepageimage-oct2025-250kb.jpg"
          }
        ]
        """;

    private static async Task SeedLtoAsync(AppDbContext db)
    {
        // ── Section (singleton row) ───────────────────────────────────────────
        var section = await db.LtoSections.FirstOrDefaultAsync();
        if (section is null)
        {
            db.LtoSections.Add(new LtoSection
            {
                IsEnabled = true,
                ImagePosition = "above",
                Title = "Flavor in Bloom Menu",
                SubheadLine1 = "Celebrate the season with P.F. Chang's, a limited-time menu inspired by cherry blossom season",
                SubheadLine2 = "Fresh, vibrant flavors and delicate seasonal touches capture the spirit of renewal delivering a bright taste of spring in every bite.",
                UpdatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        // ── Items (8 default rows, seeded independently of the section) ───────
        if (await db.LtoItems.AnyAsync())
            return;

        db.LtoItems.AddRange(
            new LtoItem { SortOrder = 1, IsEnabled = true, Name = "Miso Lobster Dumplings",     ImageUrl = "/images/live/miso-lobster-dumpling-new.jpg",                                                                    OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" },
            new LtoItem { SortOrder = 2, IsEnabled = true, Name = "Butternut Squash Dumplings", ImageUrl = "/images/live/butternut-squash-dumpling.jpg",                                                                    OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" },
            new LtoItem { SortOrder = 3, IsEnabled = true, Name = "Mandarin Crunch Salad",      ImageUrl = "/images/live/mandarincrunchsalad.jpg",                                                                          OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" },
            new LtoItem { SortOrder = 4, IsEnabled = true, Name = "Firecracker Shrimp",         ImageUrl = "/images/live/firecracker_shrimp_1200x800.jpg",                                                                 OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" },
            new LtoItem { SortOrder = 5, IsEnabled = true, Name = "Miso Glazed Salmon",         ImageUrl = "/images/live/misoglazedsalmon-1200x800213e2546-2aaf-40c0-a743-d6611637abf5.jpg",                               OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" },
            new LtoItem { SortOrder = 6, IsEnabled = true, Name = "Chicken With Broccoli",      ImageUrl = "/images/live/chicken_w_broccoli_1200x800.jpg",                                                                 OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" },
            new LtoItem { SortOrder = 7, IsEnabled = true, Name = "Banana Spring Rolls",        ImageUrl = "/images/live/banana-spring-rolls9a697d9f-ddc7-4685-ba6c-9d6e3678109c.jpg",                                    OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" },
            new LtoItem { SortOrder = 8, IsEnabled = true, Name = "New York-Style Cheesecake",  ImageUrl = "/images/live/new-york-style-cheesecake34eab6d6-30a8-4153-b273-1cc4fbdea528.jpg",                               OrderNowUrl = "https://order.pfchangs.com/", SeeDetailsUrl = "/menu" }
        );
        await db.SaveChangesAsync();
    }

    private static async Task SeedFoodCategoriesAsync(AppDbContext db)
    {
        // ── Appetizers ────────────────────────────────────────────────────────
        // Content sourced from recon/appetizers-page-notes.md (live site, 2026-04-27).
        // Items 1-2 are also LTO items; they belong to Appetizers as their canonical FoodCategory.
        if (await db.FoodCategories.AnyAsync(c => c.Slug == "appetizers"))
            return;

        var appetizers = new FoodCategory
        {
            Name = "Appetizers",
            Slug = "appetizers",
            Description = "The perfect start to every meal at P.F. Chang's. Try our famous Chang's Chicken Lettuce Wraps or add a little spice to your meal with the Dynamite Shrimp.",
            IsVisible = true,
            SortOrder = 1,
            UpdatedAt = DateTime.UtcNow,
            Items = new List<FoodItem>
            {
                new() { SortOrder = 1,  IsVisible = true, IsNew = true,  IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Miso Lobster Dumplings",       Slug = "miso-lobster-dumplings",
                    ImageUrl = "/images/live/miso-lobster-dumpling-new.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 2,  IsVisible = true, IsNew = true,  IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Butternut Squash Dumplings",   Slug = "butternut-squash-dumplings",
                    ImageUrl = "/images/live/butternut-squash-dumpling.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 3,  IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Veggie Spring Rolls",          Slug = "veggie-spring-rolls",
                    ImageUrl = "/images/live/vegetable_spring_rolls_1200x800.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 4,  IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = true,  HasGlutenFreeOption = true,  IsRawItem = false,
                    Name = "Chang's Lettuce Wraps",        Slug = "changs-lettuce-wraps",
                    ImageUrl = "/images/live/chicken-lettuce-wraps-new.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 5,  IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = true,  HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Edamame",                      Slug = "edamame",
                    ImageUrl = "/images/live/edamame-1200x800dbef9f14-40fc-4cdc-a6ad-ea230154975d.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 6,  IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Crispy Green Beans",           Slug = "crispy-green-beans",
                    ImageUrl = "/images/live/crispygreenbeans-1200x800f57761e2-2fa2-4583-8d5e-c048e2c811c1.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 7,  IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Pork Egg Rolls",               Slug = "pork-egg-rolls",
                    ImageUrl = "/images/live/pork_egg_rolls_1200x800.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 8,  IsVisible = true, IsNew = false, IsSpicy = true,  IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Dynamite Shrimp",              Slug = "dynamite-shrimp",
                    ImageUrl = "/images/live/dynamiteshrimp-1200x800471afeff-6d74-45fa-9d79-c2c69b320326.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 9,  IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Pork Dumplings",               Slug = "pork-dumplings",
                    ImageUrl = "/images/live/pork_dumplings_1200x800.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 10, IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Shrimp Dumplings",             Slug = "shrimp-dumplings",
                    ImageUrl = "/images/live/shrimp_dumplings_1200x800.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 11, IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Crab Wontons",                 Slug = "crab-wontons",
                    ImageUrl = "/images/live/crab_wontons_1200x800.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 12, IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "BBQ Pork Spare Ribs",          Slug = "bbq-pork-spare-ribs",
                    ImageUrl = "/images/live/bbq_pork_spare_ribs_1200x800.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },

                new() { SortOrder = 13, IsVisible = true, IsNew = false, IsSpicy = false, IsVegetarian = false, HasGlutenFreeOption = false, IsRawItem = false,
                    Name = "Northern-Style Pork Spare Ribs", Slug = "northern-style-pork-spare-ribs",
                    ImageUrl = "/images/live/northernstylespareribs-1200x8004171133c-9df6-48ae-8155-71eaf43ec282.jpg",
                    OloUrl = "https://pfchangsmenu.olo.com/", UpdatedAt = DateTime.UtcNow },
            }
        };

        db.FoodCategories.Add(appetizers);
        await db.SaveChangesAsync();
    }
}
