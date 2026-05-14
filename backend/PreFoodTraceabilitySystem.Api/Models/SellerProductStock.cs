using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class SellerProductStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SellerUserId { get; set; }
    public string SellerAccount { get; set; } = string.Empty;
    public Guid SourceProductBatchId { get; set; }
    public Guid ProductSalesOrderId { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.QualifiedInbound;
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
