using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Blockchain;

public class DataIntegrityCheckResponse
{
    public string BusinessType { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
    public string StoredDataHash { get; set; } = string.Empty;
    public string RecalculatedDataHash { get; set; } = string.Empty;
    public bool IsMatched { get; set; }
    public string TxHash { get; set; } = string.Empty;
    public OnChainStatus OnChainStatus { get; set; } = OnChainStatus.NotAnchored;
    public DateTime? OnChainTime { get; set; }
    public DateTime CheckedAt { get; set; }
    public string Message { get; set; } = string.Empty;
}
