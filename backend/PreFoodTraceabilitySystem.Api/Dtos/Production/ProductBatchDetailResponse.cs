using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;

namespace PreFoodTraceabilitySystem.Api.Dtos.Production;

public class ProductBatchDetailResponse
{
    public Guid Id { get; set; }
    public string ProducerAccount { get; set; } = string.Empty;
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public DateTime ProductionDate { get; set; }
    public ProductStatus Status { get; set; }
    public decimal ProductionQuantity { get; set; }
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
    public string? ProcessFlow { get; set; }
    public string? EquipmentInfo { get; set; }
    public string? ProductionEnvironment { get; set; }
    public string? ShelfLife { get; set; }
    public DateTime? ProcessTime { get; set; }
    public string? OperatorName { get; set; }
    public string? QualityInspectionReport { get; set; }
    public decimal? ActualInboundQuantity { get; set; }
    public DateTime? InboundTime { get; set; }
    public string? DataHash { get; set; }
    public string? TxHash { get; set; }
    public DateTime LastUpdateTime { get; set; }
    public OnChainRecordResponse? LatestOnChainRecord { get; set; }
}
