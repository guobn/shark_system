using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class TraceEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string BusinessType { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string? OperatorAccount { get; set; }
    public string? EventDataJson { get; set; }
    public string? DataHash { get; set; }
    public string? TxHash { get; set; }
    public DateTime LastUpdateTime { get; set; } = DateTime.UtcNow;
    public OnChainStatus OnChainStatus { get; set; } = OnChainStatus.NotAnchored;
    public DateTime? OnChainTime { get; set; }
}
