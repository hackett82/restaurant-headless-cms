namespace PFChangs.Core.Entities;

public class AuditLogEntry
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? PerformedBy { get; set; }
    public string? Detail { get; set; }
    public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
}
