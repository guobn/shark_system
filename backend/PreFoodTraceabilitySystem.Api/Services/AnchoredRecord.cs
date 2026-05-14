using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Services;

public class AnchoredRecord
{
    public string BusinessType { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public string DataHash { get; set; } = string.Empty;
    public string TxHash { get; set; } = string.Empty;
    public OnChainStatus OnChainStatus { get; set; } = OnChainStatus.NotAnchored;
    public DateTime? OnChainTime { get; set; }
}
