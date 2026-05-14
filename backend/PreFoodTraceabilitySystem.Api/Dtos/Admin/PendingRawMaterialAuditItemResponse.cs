using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Admin;

public class PendingRawMaterialAuditItemResponse
{
    public Guid RawMaterialBatchId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SupplierAccount { get; set; } = string.Empty;
    public RawMaterialStatus Status { get; set; }
    public AuditStatus AuditStatus { get; set; }
    public DateTime SubmittedAt { get; set; }
}
