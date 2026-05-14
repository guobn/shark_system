using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;
using PreFoodTraceabilitySystem.Api.Dtos.Production;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Interfaces;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Services;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Producer))]
public class ProductionController(TraceabilityDbContext dbContext, IBlockchainService blockchainService) : ControllerBase
{
    [HttpGet("batches")]
    public async Task<ActionResult<IEnumerable<ProductBatchListItemResponse>>> GetBatches(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var items = await dbContext.ProductBatches
            .AsNoTracking()
            .Where(x => x.ProducerUserId == userId.Value)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ProductBatchListItemResponse
            {
                Id = x.Id,
                ProductionBatchNumber = x.ProductionBatchNumber,
                ProductName = x.ProductName,
                ProductSpecification = x.ProductSpecification,
                SourceRawMaterialBatchNumber = x.SourceRawMaterialBatchNumber,
                ProductionDate = x.ProductionDate,
                Status = x.Status,
                ProductionQuantity = x.ProductionQuantity
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("batches/{id:guid}")]
    public async Task<ActionResult<ProductBatchDetailResponse>> GetDetail(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var entity = await dbContext.ProductBatches
            .AsNoTracking()
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.Id == id && x.ProducerUserId == userId.Value, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(entity));
    }

    [HttpGet("batches/{id:guid}/integrity")]
    public async Task<ActionResult<DataIntegrityCheckResponse>> VerifyIntegrity(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var entity = await dbContext.ProductBatches
            .AsNoTracking()
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.Id == id && x.ProducerUserId == userId.Value, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(BuildIntegrityResponse(entity));
    }

    [HttpPost("batches")]
    public async Task<ActionResult<ProductBatchDetailResponse>> CreateBatch(CreateProductBatchRequest request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var account = User.Identity?.Name;
        if (userId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var materialUsages = request.MaterialUsages
            .Where(x => x.SourceStockId != Guid.Empty && x.UsedQuantity > 0)
            .GroupBy(x => x.SourceStockId)
            .Select(x => new
            {
                SourceStockId = x.Key,
                UsedQuantity = x.Sum(item => item.UsedQuantity)
            })
            .ToList();

        if (materialUsages.Count == 0)
        {
            return BadRequest("请至少选择一种原料。");
        }

        var sourceStockIds = materialUsages.Select(item => item.SourceStockId).ToList();
        var stocks = await dbContext.ProducerRawMaterialStocks
            .Where(x => sourceStockIds.Contains(x.Id) && x.ProducerUserId == userId.Value)
            .ToListAsync(cancellationToken);

        if (stocks.Count != materialUsages.Count)
        {
            return NotFound("未找到可用原料库存。");
        }

        foreach (var materialUsage in materialUsages)
        {
            var stock = stocks.First(x => x.Id == materialUsage.SourceStockId);
            if (materialUsage.UsedQuantity > stock.Quantity)
            {
                return BadRequest($"原料 {stock.Name} 的使用数量不能超过可用数量。");
            }

            if (request.ProductionDate.Date < stock.ReceivedAt.Date)
            {
                return BadRequest($"开始生产日期不能早于原料批次 {stock.BatchNumber} 的入库时间。");
            }
        }

        var productionBatchNumber = await BatchNumberGenerator.GenerateProductBatchNumberAsync(dbContext, cancellationToken);
        var exists = await dbContext.ProductBatches
            .AnyAsync(x => x.ProductionBatchNumber == productionBatchNumber, cancellationToken);

        if (exists)
        {
            return Conflict("生产批次号已存在。");
        }

        var sourceBatchNumbers = string.Join("，", materialUsages.Select(item =>
        {
            var stock = stocks.First(x => x.Id == item.SourceStockId);
            return $"{stock.BatchNumber}（使用 {item.UsedQuantity}）";
        }));


        var now = DateTime.UtcNow;
        var entity = new ProductBatch
        {
            ProducerUserId = userId.Value,
            ProducerAccount = account,
            ProductionBatchNumber = productionBatchNumber,
            ProductName = request.ProductName.Trim(),
            ProductSpecification = request.ProductSpecification.Trim(),
            ProductionDate = request.ProductionDate,
            Status = ProductStatus.InProduction,
            ProductionQuantity = request.ProductionQuantity,
            SourceStockId = stocks[0].Id,
            SourceRawMaterialBatchNumber = sourceBatchNumbers,
            LastUpdateTime = now,
            CreatedAt = now,
            UpdatedAt = now
        };
        entity.DataHash = IntegrityHashBuilder.BuildProductHash(entity);

        foreach (var materialUsage in materialUsages)
        {
            var stock = stocks.First(x => x.Id == materialUsage.SourceStockId);
            stock.Quantity -= materialUsage.UsedQuantity;
            stock.Status = stock.Quantity == 0 ? RawMaterialStatus.Sold : RawMaterialStatus.QualifiedInStock;
            stock.UpdatedAt = now;
        }

        var eventPayload = JsonSerializer.Serialize(new
        {
            entity.ProductionBatchNumber,
            entity.ProductName,
            entity.ProductionQuantity,
            entity.SourceRawMaterialBatchNumber,
            MaterialUsages = materialUsages.Select(item => new
            {
                item.SourceStockId,
                item.UsedQuantity
            })
        });

        var anchoredRecord = await blockchainService.AnchorAsync(
            "ProductBatch",
            entity.Id.ToString(),
            "Create",
            eventPayload,
            entity.DataHash ?? string.Empty,
            cancellationToken);

        entity.TxHash = anchoredRecord.TxHash;
        entity.OnChainStatus = anchoredRecord.OnChainStatus;
        entity.OnChainTime = anchoredRecord.OnChainTime;

        dbContext.ProductBatches.Add(entity);
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductBatch",
            BusinessId = entity.Id.ToString(),
            EventType = "Create",
            EventName = "鏂板鐢熶骇鎵规",
            OperatorAccount = account,
            EventDataJson = eventPayload,
            DataHash = entity.DataHash,
            TxHash = anchoredRecord.TxHash,
            OnChainStatus = anchoredRecord.OnChainStatus,
            OnChainTime = anchoredRecord.OnChainTime,
            LastUpdateTime = now
        });

        var startProductionEventPayload = JsonSerializer.Serialize(new
        {
            entity.ProductionBatchNumber,
            entity.ProductName,
            entity.Status,
            entity.ProductionQuantity
        });

        var startProductionAnchoredRecord = await blockchainService.AnchorAsync(
            "ProductBatch",
            entity.Id.ToString(),
            "StartProduction",
            startProductionEventPayload,
            entity.DataHash ?? string.Empty,
            cancellationToken);

        entity.TxHash = startProductionAnchoredRecord.TxHash;
        entity.OnChainStatus = startProductionAnchoredRecord.OnChainStatus;
        entity.OnChainTime = startProductionAnchoredRecord.OnChainTime;

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductBatch",
            BusinessId = entity.Id.ToString(),
            EventType = "StartProduction",
            EventName = "开始生产",
            OperatorAccount = account,
            EventDataJson = startProductionEventPayload,
            DataHash = entity.DataHash,
            TxHash = startProductionAnchoredRecord.TxHash,
            OnChainStatus = startProductionAnchoredRecord.OnChainStatus,
            OnChainTime = startProductionAnchoredRecord.OnChainTime,
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetDetail), new { id = entity.Id }, MapDetail(entity, startProductionAnchoredRecord));
    }

    [HttpPost("batches/{id:guid}/start")]
    public async Task<ActionResult<ProductBatchDetailResponse>> StartProduction(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var account = User.Identity?.Name;
        if (userId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var entity = await dbContext.ProductBatches
            .FirstOrDefaultAsync(x => x.Id == id && x.ProducerUserId == userId.Value, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        if (entity.Status != ProductStatus.PendingProduction)
        {
            return BadRequest("当前批次不是待生产状态，不能开始生产。");
        }

        var now = DateTime.UtcNow;
        entity.Status = ProductStatus.InProduction;
        entity.LastUpdateTime = now;
        entity.UpdatedAt = now;
        entity.DataHash = IntegrityHashBuilder.BuildProductHash(entity);

        var eventPayload = JsonSerializer.Serialize(new
        {
            entity.ProductionBatchNumber,
            entity.ProductName,
            entity.Status,
            entity.ProductionQuantity
        });

        var anchoredRecord = await blockchainService.AnchorAsync(
            "ProductBatch",
            entity.Id.ToString(),
            "StartProduction",
            eventPayload,
            entity.DataHash ?? string.Empty,
            cancellationToken);

        entity.TxHash = anchoredRecord.TxHash;
        entity.OnChainStatus = anchoredRecord.OnChainStatus;
        entity.OnChainTime = anchoredRecord.OnChainTime;

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductBatch",
            BusinessId = entity.Id.ToString(),
            EventType = "StartProduction",
            EventName = "开始生产",
            OperatorAccount = account,
            EventDataJson = eventPayload,
            DataHash = entity.DataHash,
            TxHash = anchoredRecord.TxHash,
            OnChainStatus = anchoredRecord.OnChainStatus,
            OnChainTime = anchoredRecord.OnChainTime,
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(MapDetail(entity, anchoredRecord));
    }

    [HttpPost("batches/{id:guid}/process-info")]
    public async Task<ActionResult<ProductBatchDetailResponse>> AppendProcessInfo(
        Guid id,
        AppendProductProcessInfoRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var account = User.Identity?.Name;
        if (userId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var entity = await dbContext.ProductBatches
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.Id == id && x.ProducerUserId == userId.Value, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        if (entity.Status != ProductStatus.InProduction)
        {
            return BadRequest("当前批次不是生产中状态，不能追加加工信息。");
        }

        if (entity.ProcessInfo is not null)
        {
            return Conflict("该批次已提交生产完成信息，请勿重复提交。");
        }

        if (request.InboundTime < entity.ProductionDate)
        {
            return BadRequest("产品入库日期不能早于开始生产日期。");
        }

        if (request.ProcessTime < entity.ProductionDate)
        {
            return BadRequest("加工日期不能早于开始生产日期。");
        }

        if (request.ProcessTime > request.InboundTime)
        {
            return BadRequest("加工日期不能晚于产品入库日期。");
        }

        var now = DateTime.UtcNow;
        var processInfo = new ProductProcessInfo
        {
            ProductBatchId = entity.Id,
            CreatedAt = now,
            UpdatedAt = now
        };

        entity.ProcessInfo = processInfo;
        dbContext.ProductProcessInfos.Add(processInfo);

        processInfo.ProcessFlow = request.ProcessFlow.Trim();
        processInfo.EquipmentInfo = request.EquipmentInfo.Trim();
        processInfo.ProductionEnvironment = request.ProductionEnvironment.Trim();
        processInfo.ShelfLife = request.ShelfLife.Trim();
        processInfo.ProcessTime = request.ProcessTime;
        processInfo.OperatorName = request.OperatorName.Trim();
        processInfo.QualityInspectionReport = request.QualityInspectionReport.Trim();
        processInfo.ActualInboundQuantity = request.ActualInboundQuantity;
        processInfo.InboundTime = request.InboundTime;

        entity.Status = ProductStatus.PendingVerification;
        entity.LastUpdateTime = now;
        entity.UpdatedAt = now;
        entity.DataHash = IntegrityHashBuilder.BuildProductHash(entity);

        var eventPayload = JsonSerializer.Serialize(new
        {
            entity.ProductionBatchNumber,
            request.ProcessFlow,
            request.EquipmentInfo,
            request.ProductionEnvironment,
            request.ShelfLife,
            request.ProcessTime,
            request.OperatorName,
            request.QualityInspectionReport,
            request.ActualInboundQuantity,
            request.InboundTime,
            entity.Status
        });

        var anchoredRecord = await blockchainService.AnchorAsync(
            "ProductBatch",
            entity.Id.ToString(),
            "AppendProcessInfo",
            eventPayload,
            entity.DataHash ?? string.Empty,
            cancellationToken);

        entity.TxHash = anchoredRecord.TxHash;
        entity.OnChainStatus = anchoredRecord.OnChainStatus;
        entity.OnChainTime = anchoredRecord.OnChainTime;

        dbContext.AuditRecords.Add(new AuditRecord
        {
            BusinessType = "ProductBatch",
            BusinessId = entity.Id.ToString(),
            Status = AuditStatus.Pending,
            SubmittedByAccount = account,
            CreatedAt = now
        });

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductBatch",
            BusinessId = entity.Id.ToString(),
            EventType = "AppendProcessInfo",
            EventName = "杩藉姞鍔犲伐淇℃伅",
            OperatorAccount = account,
            EventDataJson = eventPayload,
            DataHash = entity.DataHash,
            TxHash = anchoredRecord.TxHash,
            OnChainStatus = anchoredRecord.OnChainStatus,
            OnChainTime = anchoredRecord.OnChainTime,
            LastUpdateTime = entity.LastUpdateTime
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(MapDetail(entity, anchoredRecord));
    }

    [HttpGet("stocks")]
    public async Task<ActionResult<IEnumerable<ProducerProductStockResponse>>> GetStocks(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var items = await dbContext.ProducerProductStocks
            .AsNoTracking()
            .Where(x => x.ProducerUserId == userId.Value)
            .OrderByDescending(x => x.InboundTime)
            .Select(x => new ProducerProductStockResponse
            {
                Id = x.Id,
                ProductionBatchNumber = x.ProductionBatchNumber,
                ProductName = x.ProductName,
                ProductSpecification = x.ProductSpecification,
                Quantity = x.Quantity,
                Status = x.Status,
                SourceRawMaterialBatchNumber = x.SourceRawMaterialBatchNumber,
                ProcessFlow = x.ProcessFlow,
                QualityInspectionReport = x.QualityInspectionReport,
                InboundTime = x.InboundTime
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : null;
    }

    private static ProductBatchDetailResponse MapDetail(ProductBatch entity, AnchoredRecord? anchoredRecord = null)
    {
        return new ProductBatchDetailResponse
        {
            Id = entity.Id,
            ProducerAccount = entity.ProducerAccount,
            ProductionBatchNumber = entity.ProductionBatchNumber,
            ProductName = entity.ProductName,
            ProductSpecification = entity.ProductSpecification,
            ProductionDate = entity.ProductionDate,
            Status = entity.Status,
            ProductionQuantity = entity.ProductionQuantity,
            SourceRawMaterialBatchNumber = entity.SourceRawMaterialBatchNumber,
            ProcessFlow = entity.ProcessInfo?.ProcessFlow,
            EquipmentInfo = entity.ProcessInfo?.EquipmentInfo,
            ProductionEnvironment = entity.ProcessInfo?.ProductionEnvironment,
            ShelfLife = entity.ProcessInfo?.ShelfLife,
            ProcessTime = entity.ProcessInfo?.ProcessTime,
            OperatorName = entity.ProcessInfo?.OperatorName,
            QualityInspectionReport = entity.ProcessInfo?.QualityInspectionReport,
            ActualInboundQuantity = entity.ProcessInfo?.ActualInboundQuantity,
            InboundTime = entity.ProcessInfo?.InboundTime,
            DataHash = entity.DataHash,
            TxHash = entity.TxHash,
            LastUpdateTime = entity.LastUpdateTime,
            LatestOnChainRecord = anchoredRecord is null ? null : OnChainRecordResponse.From(anchoredRecord)
        };
    }

    internal static DataIntegrityCheckResponse BuildIntegrityResponse(ProductBatch entity)
    {
        var recalculatedDataHash = IntegrityHashBuilder.BuildProductHash(entity);
        var legacyDataHash = IntegrityHashBuilder.BuildProductHashLegacy(entity);
        var storedDataHash = entity.DataHash ?? string.Empty;
        var isMatchedCurrent = !string.IsNullOrWhiteSpace(storedDataHash) &&
            string.Equals(storedDataHash, recalculatedDataHash, StringComparison.OrdinalIgnoreCase);
        var isMatchedLegacy = !string.IsNullOrWhiteSpace(storedDataHash) &&
            string.Equals(storedDataHash, legacyDataHash, StringComparison.OrdinalIgnoreCase);
        var isMatched = isMatchedCurrent || isMatchedLegacy;

        return new DataIntegrityCheckResponse
        {
            BusinessType = "ProductBatch",
            BusinessId = entity.Id.ToString(),
            StoredDataHash = storedDataHash,
            RecalculatedDataHash = isMatchedLegacy && !isMatchedCurrent ? legacyDataHash : recalculatedDataHash,
            IsMatched = isMatched,
            TxHash = entity.TxHash ?? string.Empty,
            OnChainStatus = entity.OnChainStatus,
            OnChainTime = entity.OnChainTime,
            CheckedAt = DateTime.UtcNow,
            Message = string.IsNullOrWhiteSpace(storedDataHash)
                ? "当前记录暂无已保存的 DataHash，无法完成一致性比对。"
                : isMatchedCurrent
                    ? "重新计算后的 DataHash 与当前保存值一致。"
                    : isMatchedLegacy
                        ? "该记录与历史版本的 DataHash 规则一致，数据校验通过。"
                        : "重新计算后的 DataHash 与当前保存值不一致，记录可能已被修改。"
        };
    }
}
