using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;

namespace PreFoodTraceabilitySystem.Api.Utils;

public static class BatchNumberGenerator
{
    private const int MaxDailySequence = 999;

    public static Task<string> GenerateRawMaterialBatchNumberAsync(TraceabilityDbContext dbContext, CancellationToken cancellationToken)
    {
        return GenerateAsync(
            dbContext.RawMaterialBatches.Select(x => x.BatchNumber),
            "PC",
            cancellationToken);
    }

    public static Task<string> GenerateProductBatchNumberAsync(TraceabilityDbContext dbContext, CancellationToken cancellationToken)
    {
        return GenerateAsync(
            dbContext.ProductBatches.Select(x => x.ProductionBatchNumber),
            "SC",
            cancellationToken);
    }

    private static async Task<string> GenerateAsync(
        IQueryable<string> query,
        string prefix,
        CancellationToken cancellationToken)
    {
        var datePart = DateTime.Now.ToString("yyyyMMdd");
        var numberPrefix = $"{prefix}{datePart}";

        var latestNumber = await query
            .Where(x => x.StartsWith(numberPrefix))
            .OrderByDescending(x => x)
            .FirstOrDefaultAsync(cancellationToken);

        var sequence = 1;
        if (!string.IsNullOrWhiteSpace(latestNumber) &&
            latestNumber.Length >= numberPrefix.Length + 3 &&
            int.TryParse(latestNumber[^3..], out var latestSequence))
        {
            sequence = latestSequence + 1;
        }

        if (sequence > MaxDailySequence)
        {
            throw new InvalidOperationException($"今日{prefix}批次号已达到上限 {MaxDailySequence} 条。");
        }

        return $"{numberPrefix}{sequence:000}";
    }
}
