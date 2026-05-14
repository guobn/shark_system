using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Admin;

public class AdminProductListItemResponse
{
    public Guid Id { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public string ProducerAccount { get; set; } = string.Empty;
    public decimal ProductionQuantity { get; set; }
    public DateTime ProductionDate { get; set; }
    public ProductStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
