using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class AuditRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string BusinessType { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
    public AuditStatus Status { get; set; } = AuditStatus.Pending;
    public string SubmittedByAccount { get; set; } = string.Empty;
    public string? ReviewedByAccount { get; set; }
    public string? ReviewComment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
}
