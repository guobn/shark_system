using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Services;

namespace PreFoodTraceabilitySystem.Api.Dtos.Blockchain;

public class OnChainRecordResponse
{
    public string BusinessType { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public string DataHash { get; set; } = string.Empty;
    public string TxHash { get; set; } = string.Empty;
    public OnChainStatus OnChainStatus { get; set; }
    public DateTime? OnChainTime { get; set; }

    public static OnChainRecordResponse From(AnchoredRecord record)
    {
        return new OnChainRecordResponse
        {
            BusinessType = record.BusinessType,
            BusinessId = record.BusinessId,
            EventType = record.EventType,
            PayloadJson = record.PayloadJson,
            DataHash = record.DataHash,
            TxHash = record.TxHash,
            OnChainStatus = record.OnChainStatus,
            OnChainTime = record.OnChainTime
        };
    }
}
