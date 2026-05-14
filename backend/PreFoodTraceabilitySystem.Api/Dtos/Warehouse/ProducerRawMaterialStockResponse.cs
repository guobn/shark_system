using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Warehouse;

public class ProducerRawMaterialStockResponse
{
    public Guid Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Variety { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string OriginPlace { get; set; } = string.Empty;
    public string Specification { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public RawMaterialStatus Status { get; set; }
    public string? PesticideTestReport { get; set; }
    public string? StorageCondition { get; set; }
    public string? ShelfLife { get; set; }
    public string? Description { get; set; }
    public DateTime ReceivedAt { get; set; }
}
