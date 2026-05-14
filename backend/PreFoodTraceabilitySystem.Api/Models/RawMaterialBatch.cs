using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class RawMaterialBatch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SupplierUserId { get; set; }
    public string SupplierAccount { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Variety { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal CurrentQuantity { get; set; }
    public RawMaterialStatus Status { get; set; } = RawMaterialStatus.PendingInspection;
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
    public DateTime LastUpdateTime { get; set; } = DateTime.UtcNow;
    public OnChainStatus OnChainStatus { get; set; } = OnChainStatus.NotAnchored;
    public DateTime? OnChainTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public RawMaterialExtraInfo? ExtraInfo { get; set; }
}
