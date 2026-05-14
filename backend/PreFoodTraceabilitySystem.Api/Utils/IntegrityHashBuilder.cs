using System.Text.Json;
using PreFoodTraceabilitySystem.Api.Models;

namespace PreFoodTraceabilitySystem.Api.Utils;

public static class IntegrityHashBuilder
{
    public static string BuildRawMaterialHash(RawMaterialBatch entity)
    {
        var payload = JsonSerializer.Serialize(new
        {
            entity.BatchNumber,
            entity.Name,
            entity.Variety,
            entity.Category,
            entity.Status,
            entity.OriginPlace,
            HarvestDate = NormalizeDate(entity.HarvestDate),
            InboundDate = NormalizeDate(entity.InboundDate),
            entity.InboundQuantity,
            entity.OutboundQuantity,
            entity.CurrentQuantity,
            entity.Specification,
            entity.PesticideTestReport,
            entity.StorageCondition,
            entity.ShelfLife,
            entity.Description,
            LastUpdateTime = NormalizeUtcDateTime(entity.LastUpdateTime)
        });

        return Hashing.ToSha256(payload);
    }

    public static string BuildRawMaterialHashLegacy(RawMaterialBatch entity)
    {
        var payload = JsonSerializer.Serialize(new
        {
            entity.BatchNumber,
            entity.Name,
            entity.Variety,
            entity.Category,
            entity.Status,
            entity.OriginPlace,
            entity.HarvestDate,
            entity.InboundDate,
            entity.InboundQuantity,
            entity.OutboundQuantity,
            entity.CurrentQuantity,
            entity.Specification,
            entity.PesticideTestReport,
            entity.StorageCondition,
            entity.ShelfLife,
            entity.Description,
            entity.LastUpdateTime
        });

        return Hashing.ToSha256(payload);
    }

    public static string BuildProductHash(ProductBatch entity)
    {
        var payload = JsonSerializer.Serialize(new
        {
            entity.ProductionBatchNumber,
            entity.ProductName,
            entity.ProductSpecification,
            ProductionDate = NormalizeDate(entity.ProductionDate),
            entity.Status,
            entity.ProductionQuantity,
            entity.SourceRawMaterialBatchNumber,
            ProcessFlow = entity.ProcessInfo?.ProcessFlow,
            EquipmentInfo = entity.ProcessInfo?.EquipmentInfo,
            ProductionEnvironment = entity.ProcessInfo?.ProductionEnvironment,
            ShelfLife = entity.ProcessInfo?.ShelfLife,
            ProcessTime = NormalizeOptionalDateTime(entity.ProcessInfo?.ProcessTime),
            OperatorName = entity.ProcessInfo?.OperatorName,
            QualityInspectionReport = entity.ProcessInfo?.QualityInspectionReport,
            ActualInboundQuantity = entity.ProcessInfo?.ActualInboundQuantity,
            InboundTime = NormalizeOptionalDateTime(entity.ProcessInfo?.InboundTime),
            LastUpdateTime = NormalizeUtcDateTime(entity.LastUpdateTime)
        });

        return Hashing.ToSha256(payload);
    }

    public static string BuildProductHashLegacy(ProductBatch entity)
    {
        var payload = JsonSerializer.Serialize(new
        {
            entity.ProductionBatchNumber,
            entity.ProductName,
            entity.ProductSpecification,
            entity.ProductionDate,
            entity.Status,
            entity.ProductionQuantity,
            entity.SourceRawMaterialBatchNumber,
            ProcessFlow = entity.ProcessInfo?.ProcessFlow,
            EquipmentInfo = entity.ProcessInfo?.EquipmentInfo,
            ProductionEnvironment = entity.ProcessInfo?.ProductionEnvironment,
            ShelfLife = entity.ProcessInfo?.ShelfLife,
            ProcessTime = entity.ProcessInfo?.ProcessTime,
            OperatorName = entity.ProcessInfo?.OperatorName,
            QualityInspectionReport = entity.ProcessInfo?.QualityInspectionReport,
            ActualInboundQuantity = entity.ProcessInfo?.ActualInboundQuantity,
            InboundTime = entity.ProcessInfo?.InboundTime,
            entity.LastUpdateTime
        });

        return Hashing.ToSha256(payload);
    }

    private static DateTime NormalizeDate(DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
    }

    private static DateTime NormalizeUtcDateTime(DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    private static DateTime? NormalizeOptionalDateTime(DateTime? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        return DateTime.SpecifyKind(value.Value, DateTimeKind.Unspecified);
    }
}
