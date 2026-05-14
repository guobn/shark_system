using Microsoft.Extensions.Options;
using PreFoodTraceabilitySystem.Api.Interfaces;
using PreFoodTraceabilitySystem.Api.Options;

namespace PreFoodTraceabilitySystem.Api.Services;

public class ConfigurableBlockchainService(
    IOptions<BlockchainOptions> blockchainOptions,
    MockBlockchainService mockBlockchainService,
    FabricCliBlockchainService fabricCliBlockchainService,
    FabricBlockchainService fabricBlockchainService) : IBlockchainService
{
    private readonly BlockchainOptions _blockchainOptions = blockchainOptions.Value;

    public Task<AnchoredRecord> AnchorAsync(
        string businessType,
        string businessId,
        string eventType,
        string payloadJson,
        string dataHash,
        CancellationToken cancellationToken = default)
    {
        return _blockchainOptions.Provider switch
        {
            BlockchainProvider.FabricCli => fabricCliBlockchainService.AnchorAsync(
                businessType,
                businessId,
                eventType,
                payloadJson,
                dataHash,
                cancellationToken),
            BlockchainProvider.FabricHttpGateway => fabricBlockchainService.AnchorAsync(
                businessType,
                businessId,
                eventType,
                payloadJson,
                dataHash,
                cancellationToken),
            _ => mockBlockchainService.AnchorAsync(
                businessType,
                businessId,
                eventType,
                payloadJson,
                dataHash,
                cancellationToken)
        };
    }
}
