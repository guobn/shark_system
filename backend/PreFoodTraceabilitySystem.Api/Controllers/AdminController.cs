using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Admin;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;
using PreFoodTraceabilitySystem.Api.Dtos.RawMaterials;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Administrator))]
public class AdminController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet("raw-materials")]
    public async Task<ActionResult<IEnumerable<AdminRawMaterialListItemResponse>>> GetRawMaterials(CancellationToken cancellationToken)
    {
        var items = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new AdminRawMaterialListItemResponse
            {
                Id = x.Id,
                BatchNumber = x.BatchNumber,
                Name = x.Name,
                Variety = x.Variety,
                Category = x.Category,
                SupplierAccount = x.SupplierAccount,
                CurrentQuantity = x.CurrentQuantity,
                Status = x.Status,
                InboundDate = x.InboundDate,
                LastUpdateTime = x.LastUpdateTime
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("raw-materials/{id:guid}")]
    public async Task<ActionResult<RawMaterialBatchDetailResponse>> GetRawMaterialDetail(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .Include(x => x.ExtraInfo)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(entity));
    }

    [HttpGet("raw-materials/{id:guid}/integrity")]
    public async Task<ActionResult<DataIntegrityCheckResponse>> VerifyRawMaterialIntegrity(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(RawMaterialsController.BuildIntegrityResponse(entity));
    }

    [HttpGet("raw-material-audits")]
    public async Task<ActionResult<IEnumerable<PendingRawMaterialAuditItemResponse>>> GetRawMaterialAudits(CancellationToken cancellationToken)
    {
        var items = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .Where(raw => raw.Status == RawMaterialStatus.PendingVerification)
            .Select(raw => new
            {
                Raw = raw,
                LatestPendingAudit = dbContext.AuditRecords
                    .AsNoTracking()
                    .Where(audit =>
                        audit.BusinessType == "RawMaterialBatch" &&
                        audit.BusinessId == raw.Id.ToString() &&
                        audit.Status == AuditStatus.Pending)
                    .OrderByDescending(audit => audit.CreatedAt)
                    .Select(audit => new
                    {
                        audit.Status,
                        audit.CreatedAt
                    })
                    .FirstOrDefault()
            })
            .Where(x => x.LatestPendingAudit != null)
            .Select(x => new PendingRawMaterialAuditItemResponse
            {
                RawMaterialBatchId = x.Raw.Id,
                BatchNumber = x.Raw.BatchNumber,
                Name = x.Raw.Name,
                SupplierAccount = x.Raw.SupplierAccount,
                Status = x.Raw.Status,
                AuditStatus = x.LatestPendingAudit!.Status,
                SubmittedAt = x.LatestPendingAudit.CreatedAt
            })
            .OrderByDescending(x => x.SubmittedAt)
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpPost("raw-material-audits/{rawMaterialBatchId:guid}/review")]
    public async Task<IActionResult> ReviewRawMaterial(Guid rawMaterialBatchId, ReviewRawMaterialRequest request, CancellationToken cancellationToken)
    {
        if (request.Status == AuditStatus.Pending)
        {
            return BadRequest("审核结果不能仍为待审核。");
        }

        var rawMaterial = await dbContext.RawMaterialBatches
            .FirstOrDefaultAsync(x => x.Id == rawMaterialBatchId, cancellationToken);

        if (rawMaterial is null)
        {
            return NotFound();
        }

        var auditRecord = await dbContext.AuditRecords
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(
                x => x.BusinessType == "RawMaterialBatch" && x.BusinessId == rawMaterialBatchId.ToString(),
                cancellationToken);

        if (auditRecord is null)
        {
            return NotFound("未找到待审核记录。");
        }

        var adminAccount = User.Identity?.Name ?? "admin";
        auditRecord.Status = request.Status;
        auditRecord.ReviewComment = request.ReviewComment?.Trim();
        auditRecord.ReviewedByAccount = adminAccount;
        auditRecord.ReviewedAt = DateTime.UtcNow;

        rawMaterial.Status = request.Status == AuditStatus.Approved
            ? RawMaterialStatus.QualifiedInStock
            : RawMaterialStatus.PendingInspection;
        rawMaterial.LastUpdateTime = DateTime.UtcNow;
        rawMaterial.UpdatedAt = DateTime.UtcNow;
        rawMaterial.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(rawMaterial);

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "RawMaterialBatch",
            BusinessId = rawMaterial.Id.ToString(),
            EventType = "Audit",
            EventName = "管理员审核原料",
            OperatorAccount = adminAccount,
            EventDataJson = JsonSerializer.Serialize(new
            {
                AuditStatus = auditRecord.Status,
                auditRecord.ReviewComment,
                RawMaterialStatus = rawMaterial.Status
            }),
            DataHash = rawMaterial.DataHash,
            LastUpdateTime = rawMaterial.LastUpdateTime
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("repair-datahashes")]
    public async Task<ActionResult<object>> RepairDataHashes(CancellationToken cancellationToken)
    {
        var rawMaterials = await dbContext.RawMaterialBatches
            .ToListAsync(cancellationToken);

        foreach (var rawMaterial in rawMaterials)
        {
            rawMaterial.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(rawMaterial);
            rawMaterial.UpdatedAt = DateTime.UtcNow;
        }

        var products = await dbContext.ProductBatches
            .Include(x => x.ProcessInfo)
            .ToListAsync(cancellationToken);

        foreach (var product in products)
        {
            product.DataHash = IntegrityHashBuilder.BuildProductHash(product);
            product.UpdatedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            ok = true,
            rawMaterialCount = rawMaterials.Count,
            productCount = products.Count,
            message = "已按当前规则重新计算并修复原料和产品的 DataHash。"
        });
    }

    private static RawMaterialBatchDetailResponse MapDetail(RawMaterialBatch entity)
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
            SupplierAccount = entity.SupplierAccount
        };
    }
}
