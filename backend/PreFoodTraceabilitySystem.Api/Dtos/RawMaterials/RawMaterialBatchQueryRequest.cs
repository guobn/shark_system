using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.RawMaterials;

public class RawMaterialBatchQueryRequest
{
    public string? Keyword { get; set; }
    public RawMaterialStatus? Status { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}
