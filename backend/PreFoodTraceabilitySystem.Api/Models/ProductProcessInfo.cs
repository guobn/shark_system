namespace PreFoodTraceabilitySystem.Api.Models;

public class ProductProcessInfo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductBatchId { get; set; }
    public string ProcessFlow { get; set; } = string.Empty;
    public string EquipmentInfo { get; set; } = string.Empty;
    public string ProductionEnvironment { get; set; } = string.Empty;
    public string ShelfLife { get; set; } = string.Empty;
    public DateTime ProcessTime { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string QualityInspectionReport { get; set; } = string.Empty;
    public decimal ActualInboundQuantity { get; set; }
    public DateTime InboundTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ProductBatch ProductBatch { get; set; } = null!;
}
