using PreFoodTraceabilitySystem.Api.Services;

namespace PreFoodTraceabilitySystem.Api.Interfaces;

public interface IBlockchainService
{
    Task<AnchoredRecord> AnchorAsync(
        string businessType,
        string businessId,
        string eventType,
        string payloadJson,
        string dataHash,
        CancellationToken cancellationToken = default);
}
