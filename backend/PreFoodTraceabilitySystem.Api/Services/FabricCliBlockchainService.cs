using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Options;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Services;

public sealed class FabricCliBlockchainService(
    IOptions<BlockchainOptions> blockchainOptions,
    ILogger<FabricCliBlockchainService> logger,
    MockBlockchainService mockBlockchainService)
{
    private readonly BlockchainOptions _blockchainOptions = blockchainOptions.Value;

    public async Task<AnchoredRecord> AnchorAsync(
        string businessType,
        string businessId,
        string eventType,
        string payloadJson,
        string dataHash,
        CancellationToken cancellationToken = default)
    {
        var options = _blockchainOptions.FabricCli;
        var normalizedBusinessType = businessType.Trim();
        var onChainTime = DateTime.UtcNow;

        logger.LogInformation(
            "Blockchain anchor started. Provider=FabricCli, BusinessType={BusinessType}, BusinessId={BusinessId}, EventType={EventType}",
            businessType,
            businessId,
            eventType);

        try
        {
            var txHash = normalizedBusinessType switch
            {
                "RawMaterialBatch" => await AnchorRawMaterialAsync(options, businessId, payloadJson, dataHash, cancellationToken),
                "ProductBatch" => await AnchorProductBatchAsync(options, businessId, eventType, payloadJson, dataHash, cancellationToken),
                _ when options.FallbackToMockOnUnsupportedBusinessType => (await mockBlockchainService.AnchorAsync(
                    businessType,
                    businessId,
                    eventType,
                    payloadJson,
                    dataHash,
                    cancellationToken)).TxHash,
                _ => throw new InvalidOperationException($"当前 Fabric 链码暂不支持业务类型 {businessType} 的自动上链。")
            };

            if (string.IsNullOrWhiteSpace(txHash))
            {
                throw new InvalidOperationException(
                    $"Fabric CLI 未能从输出中解析 txHash。BusinessType={businessType}, BusinessId={businessId}, EventType={eventType}, Payload={payloadJson}");
            }

            logger.LogInformation(
                "Blockchain anchor succeeded. Provider=FabricCli, BusinessType={BusinessType}, BusinessId={BusinessId}, EventType={EventType}, TxHash={TxHash}",
                businessType,
                businessId,
                eventType,
                txHash);

            return new AnchoredRecord
            {
                BusinessType = businessType,
                BusinessId = businessId,
                EventType = eventType,
                PayloadJson = payloadJson,
                DataHash = dataHash,
                TxHash = txHash,
                OnChainStatus = OnChainStatus.Anchored,
                OnChainTime = onChainTime
            };
        }
        catch (Exception ex) when (options.FallbackToMockOnFailure)
        {
            logger.LogWarning(
                ex,
                "Fabric CLI 上链失败，已回退到 Mock。BusinessType={BusinessType}, BusinessId={BusinessId}, EventType={EventType}",
                businessType,
                businessId,
                eventType);
            return await mockBlockchainService.AnchorAsync(businessType, businessId, eventType, payloadJson, dataHash, cancellationToken);
        }
    }

    private async Task<string> AnchorRawMaterialAsync(
        FabricCliOptions options,
        string businessId,
        string payloadJson,
        string dataHash,
        CancellationToken cancellationToken)
    {
        var payload = JsonDocument.Parse(payloadJson).RootElement;
        var batchId = ReadString(payload, "BatchNumber") ?? businessId;
        var name = ReadString(payload, "Name") ?? batchId;
        var offChainRef = $"db://raw-material/{businessId}?ts={Uri.EscapeDataString(DateTime.UtcNow.ToString("O"))}";
        var remark = "当前系统原料批次创建自动上链";

        try
        {
            await InvokeCreateProductAsync(options, businessId, batchId, name, cancellationToken);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
        {
        }

        var output = await InvokeStageAsync(
            options,
            "Org1MSP",
            "localhost:7051",
            "RecordRawMaterial",
            businessId,
            dataHash,
            offChainRef,
            remark,
            cancellationToken);

        logger.LogInformation("Fabric CLI raw material anchor output. BusinessId={BusinessId}, Output={Output}", businessId, output);
        return ExtractTxIdOrThrow(output, businessId, "原料");
    }

    private async Task<string> AnchorProductBatchAsync(
        FabricCliOptions options,
        string businessId,
        string eventType,
        string payloadJson,
        string dataHash,
        CancellationToken cancellationToken)
    {
        var payload = JsonDocument.Parse(payloadJson).RootElement;
        var batchId = ReadString(payload, "ProductionBatchNumber") ?? businessId;
        var name = ReadString(payload, "ProductName") ?? batchId;
        var offChainRef = $"db://product-batch/{businessId}?ts={Uri.EscapeDataString(DateTime.UtcNow.ToString("O"))}";

        string output;
        switch (eventType.Trim())
        {
            case "Create":
                output = await InvokeCreateProductAsync(options, businessId, batchId, name, cancellationToken);
                break;

            case "StartProduction":
                await EnsureProductCreatedAsync(options, businessId, batchId, name, cancellationToken);
                output = await InvokeStageAsync(
                    options,
                    "Org1MSP",
                    "localhost:7051",
                    "RecordRawMaterial",
                    businessId,
                    dataHash,
                    offChainRef,
                    "生产批次开始生产，兼容旧链码阶段推进",
                    cancellationToken);
                break;

            case "AppendProcessInfo":
                await EnsureProductCreatedAsync(options, businessId, batchId, name, cancellationToken);
                output = await InvokeStageAsync(
                    options,
                    "Org2MSP",
                    "localhost:9051",
                    "RecordProduction",
                    businessId,
                    dataHash,
                    offChainRef,
                    "生产批次追加加工信息，兼容旧链码阶段推进",
                    cancellationToken);
                break;

            default:
                throw new InvalidOperationException($"当前 Fabric 链码暂不支持 ProductBatch 的事件类型 {eventType} 自动上链。");
        }

        logger.LogInformation("Fabric CLI product batch anchor output. BusinessId={BusinessId}, EventType={EventType}, Output={Output}", businessId, eventType, output);
        return ExtractTxIdOrThrow(output, businessId, "产品");
    }

    private async Task EnsureProductCreatedAsync(
        FabricCliOptions options,
        string businessId,
        string batchId,
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            await InvokeCreateProductAsync(options, businessId, batchId, name, cancellationToken);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
        {
        }
    }

    private static string ExtractTxIdOrThrow(string output, string businessId, string subjectName)
    {
        var txId = ChainOutputParser.TryExtractTxId(output);
        if (string.IsNullOrWhiteSpace(txId))
        {
            throw new InvalidOperationException(
                $"Fabric CLI {subjectName}上链成功但未能解析 txHash。BusinessId={businessId}, Output={output}");
        }

        return txId;
    }

    private Task<string> InvokeCreateProductAsync(
        FabricCliOptions options,
        string productId,
        string batchId,
        string name,
        CancellationToken cancellationToken)
    {
        return InvokeChaincodeAsync(
            options,
            "Org2MSP",
            "localhost:9051",
            "CreateProduct",
            [productId, batchId, name],
            cancellationToken);
    }

    private Task<string> InvokeStageAsync(
        FabricCliOptions options,
        string mspId,
        string peerAddress,
        string functionName,
        string subjectId,
        string offChainHash,
        string offChainRef,
        string remark,
        CancellationToken cancellationToken)
    {
        return InvokeChaincodeAsync(
            options,
            mspId,
            peerAddress,
            functionName,
            [subjectId, offChainHash, offChainRef, remark],
            cancellationToken);
    }

    private async Task<string> InvokeChaincodeAsync(
        FabricCliOptions options,
        string localMspId,
        string peerAddress,
        string functionName,
        string[] args,
        CancellationToken cancellationToken)
    {
        var testNetworkPath = options.TestNetworkPath.TrimEnd('/');
        var fabricSamplesRoot = GetFabricSamplesRoot(testNetworkPath);
        var peerBinaryPath = $"{fabricSamplesRoot}/bin/peer";
        var fabricCfgPath = $"{fabricSamplesRoot}/config";
        var ordererCaPath = $"{testNetworkPath}/organizations/ordererOrganizations/example.com/orderers/orderer.example.com/msp/tlscacerts/tlsca.example.com-cert.pem";
        var argsJson = JsonSerializer.Serialize(new { Args = new[] { functionName }.Concat(args).ToArray() });
        var argsJsonB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(argsJson));

        var bash = string.Join("\n", new[]
        {
            "set -e",
            $"cd '{EscapeBash(testNetworkPath)}'",
            $"export FABRIC_CFG_PATH={EscapeBash(fabricCfgPath)}",
            "export CORE_PEER_TLS_ENABLED=true",
            "export LANG=C.UTF-8",
            "export LC_ALL=C.UTF-8",
            $"argsJson=$(echo '{argsJsonB64}' | base64 -d)",
            "",
            $"export CORE_PEER_LOCALMSPID={EscapeBash(localMspId)}",
            $"export CORE_PEER_TLS_ROOTCERT_FILE={GetPeerTlsRootCert(testNetworkPath, localMspId)}",
            $"export CORE_PEER_MSPCONFIGPATH={GetPeerMspConfigPath(testNetworkPath, localMspId)}",
            $"export CORE_PEER_ADDRESS={EscapeBash(peerAddress)}",
            "",
            $"export ORDERER_CA={EscapeBash(ordererCaPath)}",
            "",
            $"'{EscapeBash(peerBinaryPath)}' chaincode invoke \\",
            $"  -o {EscapeBash(options.OrdererEndpoint)} \\",
            "  --ordererTLSHostnameOverride orderer.example.com \\",
            "  --tls \\",
            "  --cafile \"$ORDERER_CA\" \\",
            $"  -C '{EscapeBash(options.ChannelName)}' \\",
            $"  -n '{EscapeBash(options.ChaincodeName)}' \\",
            "  --peerAddresses localhost:7051 \\",
            $"  --tlsRootCertFiles {GetPeerTlsRootCert(testNetworkPath, "Org1MSP")} \\",
            "  --peerAddresses localhost:9051 \\",
            $"  --tlsRootCertFiles {GetPeerTlsRootCert(testNetworkPath, "Org2MSP")} \\",
            "  --peerAddresses localhost:11051 \\",
            $"  --tlsRootCertFiles {GetPeerTlsRootCert(testNetworkPath, "Org3MSP")} \\",
            "  -c \"$argsJson\" \\",
            "  --waitForEvent",
            ""
        });

        logger.LogInformation(
            "Invoking Fabric CLI. Function={FunctionName}, MspId={MspId}, PeerAddress={PeerAddress}, Channel={ChannelName}, Chaincode={ChaincodeName}",
            functionName,
            localMspId,
            peerAddress,
            options.ChannelName,
            options.ChaincodeName);

        return await RunWslBashAsync(options.WslDistroName, bash, cancellationToken);
    }

    private static string? ReadString(JsonElement payload, string propertyName)
    {
        foreach (var property in payload.EnumerateObject())
        {
            if (!string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            return property.Value.ValueKind == JsonValueKind.String
                ? property.Value.GetString()
                : property.Value.ToString();
        }

        return null;
    }

    private static string GetPeerTlsRootCert(string testNetworkPath, string mspId) => mspId switch
    {
        "Org1MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org1.example.com/tlsca/tlsca.org1.example.com-cert.pem",
        "Org2MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org2.example.com/tlsca/tlsca.org2.example.com-cert.pem",
        "Org3MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org3.example.com/tlsca/tlsca.org3.example.com-cert.pem",
        "Org4MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org4.example.com/tlsca/tlsca.org4.example.com-cert.pem",
        _ => throw new InvalidOperationException($"不支持的 MSP: {mspId}")
    };

    private static string GetPeerMspConfigPath(string testNetworkPath, string mspId) => mspId switch
    {
        "Org1MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org1.example.com/users/Admin@org1.example.com/msp",
        "Org2MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org2.example.com/users/Admin@org2.example.com/msp",
        "Org3MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org3.example.com/users/Admin@org3.example.com/msp",
        "Org4MSP" => $"{testNetworkPath}/organizations/peerOrganizations/org4.example.com/users/Admin@org4.example.com/msp",
        _ => throw new InvalidOperationException($"不支持的 MSP: {mspId}")
    };

    private static string GetFabricSamplesRoot(string testNetworkPath)
    {
        var separatorIndex = testNetworkPath.LastIndexOf('/');
        if (separatorIndex <= 0)
        {
            throw new InvalidOperationException($"无法根据 TestNetworkPath 推导 fabric-samples 根目录: {testNetworkPath}");
        }

        return testNetworkPath[..separatorIndex];
    }

    private static async Task<string> RunWslBashAsync(string distroName, string bashScript, CancellationToken cancellationToken)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "wsl.exe",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        psi.ArgumentList.Add("-d");
        psi.ArgumentList.Add(distroName);
        psi.ArgumentList.Add("-e");
        psi.ArgumentList.Add("bash");
        psi.ArgumentList.Add("-lc");
        psi.ArgumentList.Add(bashScript);

        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start wsl.exe");
        var stdoutTask = ReadAllBytesAsync(proc.StandardOutput.BaseStream, cancellationToken);
        var stderrTask = ReadAllBytesAsync(proc.StandardError.BaseStream, cancellationToken);
        await proc.WaitForExitAsync(cancellationToken);

        var stdout = NormalizeWslText(DecodeWslOutput(await stdoutTask));
        var stderr = NormalizeWslText(DecodeWslOutput(await stderrTask));
        var combinedOutput = string.Join(
            Environment.NewLine,
            new[] { stdout, stderr }.Where(text => !string.IsNullOrWhiteSpace(text)));

        if (proc.ExitCode != 0)
        {
            throw new InvalidOperationException($"Fabric CLI failed (exit={proc.ExitCode}).\nSTDERR:\n{stderr}\nSTDOUT:\n{stdout}");
        }

        return combinedOutput;
    }

    private static async Task<byte[]> ReadAllBytesAsync(Stream stream, CancellationToken cancellationToken)
    {
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, cancellationToken);
        return ms.ToArray();
    }

    private static string DecodeWslOutput(byte[] bytes)
    {
        if (bytes.Length == 0)
        {
            return string.Empty;
        }

        var utf16 = NormalizeWslText(Encoding.Unicode.GetString(bytes));
        var utf8 = NormalizeWslText(Encoding.UTF8.GetString(bytes));

        if (ContainsFabricAsciiMarkers(utf8) && !ContainsFabricAsciiMarkers(utf16))
        {
            return utf8;
        }

        if (ContainsFabricAsciiMarkers(utf16) && !ContainsFabricAsciiMarkers(utf8))
        {
            return utf16;
        }

        if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
        {
            return utf16;
        }

        var utf8IsJson = CanParseJson(utf8);
        var utf16IsJson = CanParseJson(utf16);
        if (utf8IsJson && !utf16IsJson)
        {
            return utf8;
        }

        if (utf16IsJson && !utf8IsJson)
        {
            return utf16;
        }

        var score16 = ScoreDecodedText(utf16);
        var score8 = ScoreDecodedText(utf8);

        if (IsLikelyUtf16Le(bytes))
        {
            score16 += 2;
        }

        return score16 >= score8 ? utf16 : utf8;
    }

    private static bool ContainsFabricAsciiMarkers(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        return text.Contains("txid [", StringComparison.OrdinalIgnoreCase)
            || text.Contains("committed with status", StringComparison.OrdinalIgnoreCase)
            || text.Contains("chaincode invoke successful", StringComparison.OrdinalIgnoreCase)
            || text.Contains("status:200", StringComparison.OrdinalIgnoreCase)
            || text.Contains("[chaincodeCmd]", StringComparison.OrdinalIgnoreCase);
    }

    private static bool CanParseJson(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var trimmed = text.Trim();
        if (!(trimmed.StartsWith("{", StringComparison.Ordinal) || trimmed.StartsWith("[", StringComparison.Ordinal)))
        {
            return false;
        }

        try
        {
            using var _ = JsonDocument.Parse(trimmed);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static int ScoreDecodedText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        var score = 0;

        if (text.Contains("Error:", StringComparison.OrdinalIgnoreCase)) score += 3;
        if (text.Contains("endorsement", StringComparison.OrdinalIgnoreCase)) score += 3;
        if (text.Contains("access denied", StringComparison.OrdinalIgnoreCase)) score += 3;
        if (text.Contains("response:", StringComparison.OrdinalIgnoreCase)) score += 2;
        if (text.Contains("status:", StringComparison.OrdinalIgnoreCase)) score += 1;
        if (text.Contains("message:", StringComparison.OrdinalIgnoreCase)) score += 1;
        if (text.Contains("\"Args\"", StringComparison.OrdinalIgnoreCase)) score += 2;

        var replacementCount = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\uFFFD')
            {
                replacementCount++;
            }
        }

        score -= Math.Min(5, replacementCount / 8);

        var nonWs = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (!char.IsWhiteSpace(text[i]))
            {
                nonWs++;
            }
        }

        if (nonWs > 0) score += 1;
        if (nonWs > 200) score += 1;

        return score;
    }

    private static bool IsLikelyUtf16Le(byte[] bytes)
    {
        if (bytes.Length < 4)
        {
            return false;
        }

        var oddPositions = bytes.Length / 2;
        if (oddPositions <= 0)
        {
            return false;
        }

        var oddNulCount = 0;
        var evenNulCount = 0;
        var len = Math.Min(bytes.Length, 4096);

        for (var i = 0; i < len; i++)
        {
            if (bytes[i] != 0)
            {
                continue;
            }

            if ((i & 1) == 1)
            {
                oddNulCount++;
            }
            else
            {
                evenNulCount++;
            }
        }

        var totalNuls = oddNulCount + evenNulCount;
        if (totalNuls < 32)
        {
            return false;
        }

        var oddShare = (double)oddNulCount / totalNuls;
        return oddShare > 0.85;
    }

    private static string NormalizeWslText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        var normalized = text.Replace("\0", string.Empty);
        normalized = Regex.Replace(normalized, @"\x1B\[[0-9;]*[A-Za-z]", string.Empty);
        return normalized.Trim();
    }

    private static string EscapeBash(string value) => value.Replace("'", "'\\''");
}
