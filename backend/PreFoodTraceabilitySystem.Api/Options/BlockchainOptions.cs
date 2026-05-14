namespace PreFoodTraceabilitySystem.Api.Options;

public class BlockchainOptions
{
    public const string SectionName = "Blockchain";

    public string Provider { get; set; } = BlockchainProvider.Mock;
    public FabricCliOptions FabricCli { get; set; } = new();
    public FabricGatewayOptions FabricHttpGateway { get; set; } = new();
}

public static class BlockchainProvider
{
    public const string Mock = "Mock";
    public const string FabricCli = "FabricCli";
    public const string FabricHttpGateway = "FabricHttpGateway";
}

public class FabricCliOptions
{
    public string WslDistroName { get; set; } = "Ubuntu-22.04";
    public string TestNetworkPath { get; set; } = "/home/hst/fabric/fabric-samples/test-network";
    public string ChannelName { get; set; } = "mychannel";
    public string ChaincodeName { get; set; } = "prepcook_trace";
    public string OrdererEndpoint { get; set; } = "localhost:7050";
    public bool FallbackToMockOnFailure { get; set; }
    public bool FallbackToMockOnUnsupportedBusinessType { get; set; } = true;
}

public class FabricGatewayOptions
{
    public string BaseUrl { get; set; } = string.Empty;
    public string AnchorPath { get; set; } = "/api/blockchain/anchor";
    public string ChannelName { get; set; } = "traceability-channel";
    public string ChaincodeName { get; set; } = "traceability";
    public string FunctionName { get; set; } = "AnchorRecord";
    public string? ApiKey { get; set; }
    public int TimeoutSeconds { get; set; } = 30;
    public bool FallbackToMockOnFailure { get; set; }
}
