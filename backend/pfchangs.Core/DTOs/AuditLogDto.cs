namespace PFChangs.Core.DTOs;

public record AuditLogDto(
    int Id,
    string Action,
    string EntityType,
    string? EntityId,
    string? PerformedBy,
    string? Detail,
    DateTime PerformedAt
);
