using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class ProducerProductStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProducerUserId { get; set; }
    public string ProducerAccount { get; set; } = string.Empty;
    public Guid ProductBatchId { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.QualifiedInbound;
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
    public string? ProcessFlow { get; set; }
    public string? QualityInspectionReport { get; set; }
    public DateTime InboundTime { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
