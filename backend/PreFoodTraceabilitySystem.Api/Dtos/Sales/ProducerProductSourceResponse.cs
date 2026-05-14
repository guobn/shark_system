using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Sales;

public class ProducerProductSourceResponse
{
    public Guid ProductStockId { get; set; }
    public Guid ProducerUserId { get; set; }
    public string ProducerAccount { get; set; } = string.Empty;
    public string ProducerName { get; set; } = string.Empty;
    public Guid ProductBatchId { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public DateTime InboundTime { get; set; }
    public string ShelfLife { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ProductStatus Status { get; set; }
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
}
