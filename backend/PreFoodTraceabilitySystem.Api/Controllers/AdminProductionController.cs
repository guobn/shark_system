using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Admin;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;
using PreFoodTraceabilitySystem.Api.Dtos.Production;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Administrator))]
public class AdminProductionController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet("product-audits")]
    public async Task<ActionResult<IEnumerable<object>>> GetProductAudits(CancellationToken cancellationToken)
    {
        var items = await dbContext.AuditRecords
            .AsNoTracking()
            .Where(x => x.BusinessType == "ProductBatch" && x.Status == AuditStatus.Pending)
            .Join(
                dbContext.ProductBatches.AsNoTracking(),
                audit => audit.BusinessId,
                batch => batch.Id.ToString(),
                (audit, batch) => new
                {
                    ProductBatchId = batch.Id,
                    batch.ProductionBatchNumber,
                    batch.ProductName,
                    batch.Status,
                    AuditStatus = audit.Status,
                    audit.CreatedAt
                })
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("products")]
    public async Task<ActionResult<IEnumerable<AdminProductListItemResponse>>> GetProducts(CancellationToken cancellationToken)
    {
        var items = await dbContext.ProductBatches
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new AdminProductListItemResponse
            {
                Id = x.Id,
                ProductionBatchNumber = x.ProductionBatchNumber,
                ProductName = x.ProductName,
                ProductSpecification = x.ProductSpecification,
                ProducerAccount = x.ProducerAccount,
                ProductionQuantity = x.ProductionQuantity,
                ProductionDate = x.ProductionDate,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("products/{id:guid}")]
    public async Task<ActionResult<ProductBatchDetailResponse>> GetProductDetail(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.ProductBatches
            .AsNoTracking()
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(entity));
    }

    [HttpGet("products/{id:guid}/integrity")]
    public async Task<ActionResult<DataIntegrityCheckResponse>> VerifyProductIntegrity(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.ProductBatches
            .AsNoTracking()
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(ProductionController.BuildIntegrityResponse(entity));
    }

    [HttpPost("product-audits/{productBatchId:guid}/review")]
    public async Task<IActionResult> ReviewProduct(Guid productBatchId, ReviewRawMaterialRequest request, CancellationToken cancellationToken)
    {
        if (request.Status == AuditStatus.Pending)
        {
            return BadRequest("审核结果不能仍为待审核。");
        }

        var product = await dbContext.ProductBatches
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.Id == productBatchId, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        var auditRecord = await dbContext.AuditRecords
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(x => x.BusinessType == "ProductBatch" && x.BusinessId == productBatchId.ToString(), cancellationToken);

        if (auditRecord is null)
        {
            return NotFound("未找到待审核记录。");
        }

        var adminAccount = User.Identity?.Name ?? "admin";
        auditRecord.Status = request.Status;
        auditRecord.ReviewComment = request.ReviewComment?.Trim();
        auditRecord.ReviewedByAccount = adminAccount;
        auditRecord.ReviewedAt = DateTime.UtcNow;

        product.Status = request.Status == AuditStatus.Approved
            ? ProductStatus.QualifiedInbound
            : ProductStatus.VerificationFailed;
        product.LastUpdateTime = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;
        product.DataHash = IntegrityHashBuilder.BuildProductHash(product);

        if (request.Status == AuditStatus.Approved && product.ProcessInfo is not null)
        {
            var exists = await dbContext.ProducerProductStocks.AnyAsync(x => x.ProductBatchId == product.Id, cancellationToken);
            if (!exists)
            {
                dbContext.ProducerProductStocks.Add(new ProducerProductStock
                {
                    ProducerUserId = product.ProducerUserId,
                    ProducerAccount = product.ProducerAccount,
                    ProductBatchId = product.Id,
                    ProductionBatchNumber = product.ProductionBatchNumber,
                    ProductName = product.ProductName,
                    ProductSpecification = product.ProductSpecification,
                    Quantity = product.ProcessInfo.ActualInboundQuantity,
                    Status = ProductStatus.QualifiedInbound,
                    SourceRawMaterialBatchNumber = product.SourceRawMaterialBatchNumber,
                    ProcessFlow = product.ProcessInfo.ProcessFlow,
                    QualityInspectionReport = product.ProcessInfo.QualityInspectionReport,
                    InboundTime = product.ProcessInfo.InboundTime,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductBatch",
            BusinessId = product.Id.ToString(),
            EventType = "Audit",
            EventName = "管理员审核生产批次",
            OperatorAccount = adminAccount,
            EventDataJson = JsonSerializer.Serialize(new
            {
                AuditStatus = auditRecord.Status,
                auditRecord.ReviewComment,
                ProductStatus = product.Status
            }),
            DataHash = product.DataHash,
            LastUpdateTime = product.LastUpdateTime
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static ProductBatchDetailResponse MapDetail(ProductBatch entity)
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
            LastUpdateTime = entity.LastUpdateTime
        };
    }
}
