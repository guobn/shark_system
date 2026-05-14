using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(Enums.UserRole.Seller))]
public class SellerWarehouseController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var items = await dbContext.SellerProductStocks
            .AsNoTracking()
            .Where(x => x.SellerUserId == userId.Value)
            .OrderByDescending(x => x.ReceivedAt)
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("products/{id:guid}")]
    public async Task<ActionResult<object>> GetProductDetail(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var stock = await dbContext.SellerProductStocks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.SellerUserId == userId.Value, cancellationToken);

        if (stock is null)
        {
            return NotFound();
        }

        var batch = await dbContext.ProductBatches
            .AsNoTracking()
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.Id == stock.SourceProductBatchId, cancellationToken);

        if (batch is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            stock.Id,
            stock.SellerAccount,
            stock.Quantity,
            stock.ReceivedAt,
            stock.ProductSalesOrderId,
            batch.ProducerAccount,
            batch.ProductionBatchNumber,
            batch.ProductName,
            batch.ProductSpecification,
            batch.ProductionDate,
            batch.Status,
            batch.ProductionQuantity,
            SourceRawMaterialBatchNumber = batch.SourceRawMaterialBatchNumber,
            ProcessFlow = batch.ProcessInfo != null ? batch.ProcessInfo.ProcessFlow : null,
            EquipmentInfo = batch.ProcessInfo != null ? batch.ProcessInfo.EquipmentInfo : null,
            ProductionEnvironment = batch.ProcessInfo != null ? batch.ProcessInfo.ProductionEnvironment : null,
            ShelfLife = batch.ProcessInfo != null ? batch.ProcessInfo.ShelfLife : null,
            ProcessTime = batch.ProcessInfo != null ? (DateTime?)batch.ProcessInfo.ProcessTime : null,
            OperatorName = batch.ProcessInfo != null ? batch.ProcessInfo.OperatorName : null,
            QualityInspectionReport = batch.ProcessInfo != null ? batch.ProcessInfo.QualityInspectionReport : null,
            ActualInboundQuantity = batch.ProcessInfo != null ? (decimal?)batch.ProcessInfo.ActualInboundQuantity : null,
            InboundTime = batch.ProcessInfo != null ? (DateTime?)batch.ProcessInfo.InboundTime : null,
            batch.DataHash,
            batch.TxHash,
            batch.LastUpdateTime
        });
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : null;
    }
}
