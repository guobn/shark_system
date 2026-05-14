using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Production;

public class ProductBatchListItemResponse
{
    public Guid Id { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
    public DateTime ProductionDate { get; set; }
    public ProductStatus Status { get; set; }
    public decimal ProductionQuantity { get; set; }
}
