using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;

namespace PreFoodTraceabilitySystem.Api.Dtos.RawMaterials;

public class RawMaterialBatchDetailResponse
{
    public Guid Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Variety { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal CurrentQuantity { get; set; }
    public RawMaterialStatus Status { get; set; }
    public string OriginPlace { get; set; } = string.Empty;
    public DateTime HarvestDate { get; set; }
    public DateTime InboundDate { get; set; }
    public decimal InboundQuantity { get; set; }
    public decimal OutboundQuantity { get; set; }
    public string Specification { get; set; } = string.Empty;
    public string? PesticideTestReport { get; set; }
    public string? StorageCondition { get; set; }
    public string? ShelfLife { get; set; }
    public string? Description { get; set; }
    public string? DataHash { get; set; }
    public string? TxHash { get; set; }
    public DateTime LastUpdateTime { get; set; }
    public string SupplierAccount { get; set; } = string.Empty;
    public OnChainRecordResponse? LatestOnChainRecord { get; set; }
}
