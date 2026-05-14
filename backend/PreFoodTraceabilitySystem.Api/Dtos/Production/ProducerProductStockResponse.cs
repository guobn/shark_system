using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Production;

public class ProducerProductStockResponse
{
    public Guid Id { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ProductStatus Status { get; set; }
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
    public string? ProcessFlow { get; set; }
    public string? QualityInspectionReport { get; set; }
    public DateTime InboundTime { get; set; }
}
