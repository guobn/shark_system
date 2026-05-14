namespace PreFoodTraceabilitySystem.Api.Models;

public class RawMaterialExtraInfo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RawMaterialBatchId { get; set; }
    public string? PesticideTestReport { get; set; }
    public string? StorageCondition { get; set; }
    public string? ShelfLife { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public RawMaterialBatch RawMaterialBatch { get; set; } = null!;
}
