namespace PFChangs.Core.DTOs;

public record SeedCategoryStatus(string Category, string Status, int Count);

public record SeedStatusDto(
    SeedCategoryStatus HomePage,
    SeedCategoryStatus Promotions,
    bool IsProductionEnvironment
);
