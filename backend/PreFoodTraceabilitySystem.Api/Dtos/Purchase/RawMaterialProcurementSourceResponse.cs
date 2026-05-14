using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Purchase;

public class RawMaterialProcurementSourceResponse
{
    public Guid RawMaterialBatchId { get; set; }
    public Guid SupplierUserId { get; set; }
    public string SupplierAccount { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Specification { get; set; } = string.Empty;
    public string Variety { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public DateTime InboundDate { get; set; }
    public DateTime HarvestDate { get; set; }
    public string? ShelfLife { get; set; }
    public RawMaterialStatus Status { get; set; }
}
