using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.RawMaterials;

public class RawMaterialBatchListItemResponse
{
    public Guid Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Variety { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal CurrentQuantity { get; set; }
    public RawMaterialStatus Status { get; set; }
    public DateTime InboundDate { get; set; }
    public DateTime LastUpdateTime { get; set; }
}
