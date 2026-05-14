using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class ProductBatch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProducerUserId { get; set; }
    public string ProducerAccount { get; set; } = string.Empty;
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public DateTime ProductionDate { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.PendingProduction;
    public decimal ProductionQuantity { get; set; }
    public Guid SourceStockId { get; set; }
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
    public string? DataHash { get; set; }
    public string? TxHash { get; set; }
    public DateTime LastUpdateTime { get; set; } = DateTime.UtcNow;
    public OnChainStatus OnChainStatus { get; set; } = OnChainStatus.NotAnchored;
    public DateTime? OnChainTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ProductProcessInfo? ProcessInfo { get; set; }
}
