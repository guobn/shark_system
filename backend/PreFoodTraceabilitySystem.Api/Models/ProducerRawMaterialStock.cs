using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class ProducerRawMaterialStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProducerUserId { get; set; }
    public string ProducerAccount { get; set; } = string.Empty;
    public Guid SourceRawMaterialBatchId { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Variety { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string OriginPlace { get; set; } = string.Empty;
    public string Specification { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public RawMaterialStatus Status { get; set; } = RawMaterialStatus.QualifiedInStock;
    public string? PesticideTestReport { get; set; }
    public string? StorageCondition { get; set; }
    public string? ShelfLife { get; set; }
    public string? Description { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
