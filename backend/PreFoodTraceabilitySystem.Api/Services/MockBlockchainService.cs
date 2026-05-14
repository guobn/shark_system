using System.Text.Json;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Interfaces;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Services;

public class MockBlockchainService : IBlockchainService
{
    public Task<AnchoredRecord> AnchorAsync(
        string businessType,
        string businessId,
        string eventType,
        string payloadJson,
        string dataHash,
        CancellationToken cancellationToken = default)
    {
        var onChainTime = DateTime.UtcNow;
        var txSource = JsonSerializer.Serialize(new
        {
            businessType,
            businessId,
            eventType,
            payloadJson,
            dataHash,
            onChainTime
        });

        return Task.FromResult(new AnchoredRecord
        {
            BusinessType = businessType,
            BusinessId = businessId,
            EventType = eventType,
            PayloadJson = payloadJson,
            DataHash = dataHash,
            TxHash = $"MOCK-{Hashing.ToSha256(txSource)}",
            OnChainStatus = OnChainStatus.Anchored,
            OnChainTime = onChainTime
        });
    }
}
