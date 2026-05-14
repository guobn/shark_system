using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Options;

namespace PreFoodTraceabilitySystem.Api.Services;

public class FabricBlockchainService(
    HttpClient httpClient,
    IOptions<BlockchainOptions> blockchainOptions,
    ILogger<FabricBlockchainService> logger,
    MockBlockchainService mockBlockchainService)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly BlockchainOptions _blockchainOptions = blockchainOptions.Value;

    public async Task<AnchoredRecord> AnchorAsync(
        string businessType,
        string businessId,
        string eventType,
        string payloadJson,
        string dataHash,
        CancellationToken cancellationToken = default)
    {
        var gatewayOptions = _blockchainOptions.FabricHttpGateway;
        if (string.IsNullOrWhiteSpace(gatewayOptions.BaseUrl))
        {
            throw new InvalidOperationException("区块链提供者已切换为 FabricHttpGateway，但未配置 Blockchain:FabricHttpGateway:BaseUrl。");
        }

        var requestPayload = new FabricAnchorRequest
        {
            BusinessType = businessType,
            BusinessId = businessId,
            EventType = eventType,
            PayloadJson = payloadJson,
            DataHash = dataHash,
            ChannelName = gatewayOptions.ChannelName,
            ChaincodeName = gatewayOptions.ChaincodeName,
            FunctionName = gatewayOptions.FunctionName
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, BuildRequestUri(gatewayOptions))
        {
            Content = new StringContent(JsonSerializer.Serialize(requestPayload, JsonOptions), Encoding.UTF8, "application/json")
        };

        if (!string.IsNullOrWhiteSpace(gatewayOptions.ApiKey))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gatewayOptions.ApiKey);
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, gatewayOptions.TimeoutSeconds)));

        try
        {
            using var response = await httpClient.SendAsync(request, timeoutCts.Token);
            var responseBody = await response.Content.ReadAsStringAsync(timeoutCts.Token);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Fabric 网关调用失败，HTTP {(int)response.StatusCode} {response.ReasonPhrase}，响应：{responseBody}");
            }

            var gatewayResponse = JsonSerializer.Deserialize<FabricAnchorResponse>(responseBody, JsonOptions)
                ?? throw new InvalidOperationException("Fabric 网关返回了空响应。");

            if (string.IsNullOrWhiteSpace(gatewayResponse.TxHash))
            {
                throw new InvalidOperationException("Fabric 网关返回成功，但未包含 txHash。");
            }

            return new AnchoredRecord
            {
                BusinessType = businessType,
                BusinessId = businessId,
                EventType = eventType,
                PayloadJson = payloadJson,
                DataHash = dataHash,
                TxHash = gatewayResponse.TxHash,
                OnChainStatus = gatewayResponse.OnChainStatus ?? OnChainStatus.Anchored,
                OnChainTime = gatewayResponse.OnChainTime ?? DateTime.UtcNow
            };
        }
        catch (Exception ex) when (gatewayOptions.FallbackToMockOnFailure)
        {
            logger.LogWarning(ex, "Fabric 网关调用失败，已回退到 Mock 上链。BusinessType={BusinessType}, BusinessId={BusinessId}, EventType={EventType}", businessType, businessId, eventType);
            return await mockBlockchainService.AnchorAsync(businessType, businessId, eventType, payloadJson, dataHash, cancellationToken);
        }
    }

    private static string BuildRequestUri(FabricGatewayOptions options)
    {
        var baseUrl = options.BaseUrl.TrimEnd('/');
        var anchorPath = string.IsNullOrWhiteSpace(options.AnchorPath) ? string.Empty : options.AnchorPath.Trim();

        if (string.IsNullOrWhiteSpace(anchorPath))
        {
            return baseUrl;
        }

        return anchorPath.StartsWith('/')
            ? $"{baseUrl}{anchorPath}"
            : $"{baseUrl}/{anchorPath}";
    }

    private sealed class FabricAnchorRequest
    {
        public string BusinessType { get; set; } = string.Empty;
        public string BusinessId { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public string PayloadJson { get; set; } = string.Empty;
        public string DataHash { get; set; } = string.Empty;
        public string ChannelName { get; set; } = string.Empty;
        public string ChaincodeName { get; set; } = string.Empty;
        public string FunctionName { get; set; } = string.Empty;
    }

    private sealed class FabricAnchorResponse
    {
        public string TxHash { get; set; } = string.Empty;
        public OnChainStatus? OnChainStatus { get; set; }
        public DateTime? OnChainTime { get; set; }
    }
}
