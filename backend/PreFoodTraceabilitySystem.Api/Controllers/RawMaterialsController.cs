using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;
using PreFoodTraceabilitySystem.Api.Dtos.RawMaterials;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Interfaces;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Services;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.RawMaterialSupplier))]
public class RawMaterialsController(TraceabilityDbContext dbContext, IBlockchainService blockchainService) : ControllerBase
{
    public sealed class UploadImageRequest
    {
        public IFormFile? File { get; set; }
    }

    [HttpPost("upload-image")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<object>> UploadImage([FromForm] UploadImageRequest request, CancellationToken cancellationToken)
    {
        var file = request.File;
        if (file is null || file.Length == 0)
        {
            return BadRequest("请选择要上传的图片。");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".bmp" };
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("仅支持 jpg、jpeg、png、webp、bmp 格式图片。");
        }

        var webRootPath = HttpContext.RequestServices
            .GetRequiredService<IWebHostEnvironment>()
            .WebRootPath;

        if (string.IsNullOrWhiteSpace(webRootPath))
        {
            webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        }

        var uploadFolder = Path.Combine(webRootPath, "uploads", "raw-materials");
        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadFolder, fileName);

        await using (var stream = System.IO.File.Create(filePath))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var imageUrl = $"{Request.Scheme}://{Request.Host}/uploads/raw-materials/{fileName}";
        return Ok(new { imageUrl });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RawMaterialBatchListItemResponse>>> GetList(
        [FromQuery] RawMaterialBatchQueryRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var query = dbContext.RawMaterialBatches
            .AsNoTracking()
            .Where(x => x.SupplierUserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim();
            query = query.Where(x =>
                x.BatchNumber.Contains(keyword) ||
                x.Name.Contains(keyword) ||
                x.Variety.Contains(keyword));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(x => x.Status == request.Status.Value);
        }

        if (request.DateFrom.HasValue)
        {
            query = query.Where(x => x.InboundDate >= request.DateFrom.Value.Date);
        }

        if (request.DateTo.HasValue)
        {
            var dateTo = request.DateTo.Value.Date.AddDays(1);
            query = query.Where(x => x.InboundDate < dateTo);
        }

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new RawMaterialBatchListItemResponse
            {
                Id = x.Id,
                BatchNumber = x.BatchNumber,
                Name = x.Name,
                Variety = x.Variety,
                Category = x.Category,
                ImageUrl = x.ImageUrl,
                CurrentQuantity = x.CurrentQuantity,
                Status = x.Status,
                InboundDate = x.InboundDate,
                LastUpdateTime = x.LastUpdateTime
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RawMaterialBatchDetailResponse>> GetDetail(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var entity = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .Include(x => x.ExtraInfo)
            .FirstOrDefaultAsync(x => x.Id == id && x.SupplierUserId == userId.Value, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(entity));
    }

    [HttpGet("{id:guid}/integrity")]
    public async Task<ActionResult<DataIntegrityCheckResponse>> VerifyIntegrity(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var entity = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.SupplierUserId == userId.Value, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(BuildIntegrityResponse(entity));
    }

    [HttpPost]
    public async Task<ActionResult<RawMaterialBatchDetailResponse>> Create(
        CreateRawMaterialBatchRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var account = GetCurrentAccount();
        if (userId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var batchNumber = await BatchNumberGenerator.GenerateRawMaterialBatchNumberAsync(dbContext, cancellationToken);
        var exists = await dbContext.RawMaterialBatches
            .AnyAsync(x => x.BatchNumber == batchNumber, cancellationToken);

        if (exists)
        {
            return Conflict("原料批次号已存在。");
        }

        if (request.InboundDate < request.HarvestDate)
        {
            return BadRequest("入库日期不能小于收获日期。");
        }

        var now = DateTime.UtcNow;
        var entity = new RawMaterialBatch
        {
            SupplierUserId = userId.Value,
            SupplierAccount = account,
            BatchNumber = batchNumber,
            Name = request.Name.Trim(),
            Variety = request.Variety.Trim(),
            Category = request.Category.Trim(),
            ImageUrl = request.ImageUrl?.Trim(),
            CurrentQuantity = request.InboundQuantity,
            Status = request.Status,
            OriginPlace = request.OriginPlace.Trim(),
            HarvestDate = request.HarvestDate,
            InboundDate = request.InboundDate,
            InboundQuantity = request.InboundQuantity,
            OutboundQuantity = 0,
            Specification = request.Specification.Trim(),
            LastUpdateTime = now,
            CreatedAt = now,
            UpdatedAt = now
        };

        entity.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(entity);

        dbContext.RawMaterialBatches.Add(entity);
        dbContext.AuditRecords.Add(new AuditRecord
        {
            BusinessType = "RawMaterialBatch",
            BusinessId = entity.Id.ToString(),
            Status = AuditStatus.Pending,
            SubmittedByAccount = account,
            CreatedAt = now
        });
        var eventPayload = JsonSerializer.Serialize(new
        {
            entity.BatchNumber,
            entity.Name,
            entity.Variety,
            entity.Category,
            entity.Status,
            entity.InboundQuantity
        });
        var anchoredRecord = await blockchainService.AnchorAsync(
            "RawMaterialBatch",
            entity.Id.ToString(),
            "Create",
            eventPayload,
            entity.DataHash ?? string.Empty,
            cancellationToken);

        entity.TxHash = anchoredRecord.TxHash;
        entity.OnChainStatus = anchoredRecord.OnChainStatus;
        entity.OnChainTime = anchoredRecord.OnChainTime;
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "RawMaterialBatch",
            BusinessId = entity.Id.ToString(),
            EventType = "Create",
            EventName = "新增原料批次",
            OperatorAccount = account,
            EventDataJson = eventPayload,
            DataHash = entity.DataHash,
            TxHash = anchoredRecord.TxHash,
            OnChainStatus = anchoredRecord.OnChainStatus,
            OnChainTime = anchoredRecord.OnChainTime,
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetDetail), new { id = entity.Id }, MapDetail(entity, anchoredRecord));
    }

    [HttpPost("{id:guid}/append-info")]
    public async Task<ActionResult<RawMaterialBatchDetailResponse>> AppendInfo(
        Guid id,
        AppendRawMaterialInfoRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var account = GetCurrentAccount();
        if (userId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var entity = await dbContext.RawMaterialBatches
            .Include(x => x.ExtraInfo)
            .FirstOrDefaultAsync(x => x.Id == id && x.SupplierUserId == userId.Value, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        if (entity.Status != RawMaterialStatus.PendingInspection)
        {
            return BadRequest("只有待检状态的原料才允许追加原料信息。");
        }

        var now = DateTime.UtcNow;
        if (entity.ExtraInfo is null)
        {
            entity.ExtraInfo = new RawMaterialExtraInfo
            {
                RawMaterialBatchId = entity.Id,
                CreatedAt = now,
                UpdatedAt = now
            };

            dbContext.RawMaterialExtraInfos.Add(entity.ExtraInfo);
        }

        entity.ExtraInfo.PesticideTestReport = request.PesticideTestReport.Trim();
        entity.ExtraInfo.StorageCondition = request.StorageCondition.Trim();
        entity.ExtraInfo.ShelfLife = request.ShelfLife.Trim();
        entity.ExtraInfo.Description = request.Description.Trim();
        entity.ExtraInfo.UpdatedAt = now;

        entity.PesticideTestReport = entity.ExtraInfo.PesticideTestReport;
        entity.StorageCondition = entity.ExtraInfo.StorageCondition;
        entity.ShelfLife = entity.ExtraInfo.ShelfLife;
        entity.Description = entity.ExtraInfo.Description;
        entity.Status = RawMaterialStatus.PendingVerification;
        entity.LastUpdateTime = now;
        entity.UpdatedAt = now;
        entity.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(entity);

        dbContext.AuditRecords.Add(new AuditRecord
        {
            BusinessType = "RawMaterialBatch",
            BusinessId = entity.Id.ToString(),
            Status = AuditStatus.Pending,
            SubmittedByAccount = account,
            CreatedAt = now
        });
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "RawMaterialBatch",
            BusinessId = entity.Id.ToString(),
            EventType = "AppendInfo",
            EventName = "追加原料信息",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                entity.BatchNumber,
                entity.PesticideTestReport,
                entity.StorageCondition,
                entity.ShelfLife,
                entity.Status
            }),
            DataHash = entity.DataHash,
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(MapDetail(entity));
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : null;
    }

    private string? GetCurrentAccount() => User.FindFirstValue(ClaimTypes.Name);

    private static RawMaterialBatchDetailResponse MapDetail(RawMaterialBatch entity, AnchoredRecord? anchoredRecord = null)
    {
        return new RawMaterialBatchDetailResponse
        {
            Id = entity.Id,
            BatchNumber = entity.BatchNumber,
            Name = entity.Name,
            Variety = entity.Variety,
            Category = entity.Category,
            ImageUrl = entity.ImageUrl,
            CurrentQuantity = entity.CurrentQuantity,
            Status = entity.Status,
            OriginPlace = entity.OriginPlace,
            HarvestDate = entity.HarvestDate,
            InboundDate = entity.InboundDate,
            InboundQuantity = entity.InboundQuantity,
            OutboundQuantity = entity.OutboundQuantity,
            Specification = entity.Specification,
            PesticideTestReport = entity.PesticideTestReport,
            StorageCondition = entity.StorageCondition,
            ShelfLife = entity.ShelfLife,
            Description = entity.Description,
            DataHash = entity.DataHash,
            TxHash = entity.TxHash,
            LastUpdateTime = entity.LastUpdateTime,
            SupplierAccount = entity.SupplierAccount,
            LatestOnChainRecord = anchoredRecord is null ? null : OnChainRecordResponse.From(anchoredRecord)
        };
    }

    internal static DataIntegrityCheckResponse BuildIntegrityResponse(RawMaterialBatch entity)
    {
        var recalculatedDataHash = IntegrityHashBuilder.BuildRawMaterialHash(entity);
        var legacyDataHash = IntegrityHashBuilder.BuildRawMaterialHashLegacy(entity);
        var storedDataHash = entity.DataHash ?? string.Empty;
        var isMatchedCurrent = !string.IsNullOrWhiteSpace(storedDataHash) &&
            string.Equals(storedDataHash, recalculatedDataHash, StringComparison.OrdinalIgnoreCase);
        var isMatchedLegacy = !string.IsNullOrWhiteSpace(storedDataHash) &&
            string.Equals(storedDataHash, legacyDataHash, StringComparison.OrdinalIgnoreCase);
        var isMatched = isMatchedCurrent || isMatchedLegacy;

        return new DataIntegrityCheckResponse
        {
            BusinessType = "RawMaterialBatch",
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
