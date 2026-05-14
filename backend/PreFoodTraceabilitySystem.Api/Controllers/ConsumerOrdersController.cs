using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Consumer;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Models;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConsumerOrdersController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet("products")]
    [Authorize(Roles = nameof(UserRole.Consumer))]
    public async Task<IActionResult> GetAvailableProducts(CancellationToken cancellationToken)
    {
        var items = await dbContext.SellerProductStocks
            .AsNoTracking()
            .Join(
                dbContext.UserProfiles.AsNoTracking(),
                stock => stock.SellerUserId,
                profile => profile.UserAccountId,
                (stock, profile) => new
                {
                    stock.Id,
                    stock.SellerUserId,
                    stock.SellerAccount,
                    SellerName = string.IsNullOrWhiteSpace(profile.CompanyName) ? profile.Name : profile.CompanyName,
                    stock.ProductionBatchNumber,
                    stock.ProductName,
                    stock.ProductSpecification,
                    stock.Quantity,
                    stock.Status,
                    stock.SourceRawMaterialBatchNumber
                })
            .Where(x => x.Quantity > 0)
            .OrderByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("products/{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Consumer))]
    public async Task<IActionResult> GetProductDetail(Guid id, CancellationToken cancellationToken)
    {
        var item = await dbContext.SellerProductStocks
            .AsNoTracking()
            .Where(x => x.Id == id && x.Quantity > 0)
            .Join(
                dbContext.UserProfiles.AsNoTracking(),
                stock => stock.SellerUserId,
                profile => profile.UserAccountId,
                (stock, profile) => new
                {
                    Stock = stock,
                    SellerName = string.IsNullOrWhiteSpace(profile.CompanyName) ? profile.Name : profile.CompanyName
                })
            .Join(
                dbContext.ProductBatches.AsNoTracking().Include(x => x.ProcessInfo),
                item => item.Stock.SourceProductBatchId,
                batch => batch.Id,
                (item, batch) => new
                {
                    item.Stock,
                    item.SellerName,
                    Batch = batch
                })
            .Select(x => new
            {
                x.Stock.Id,
                x.Stock.SellerUserId,
                x.Stock.SellerAccount,
                x.SellerName,
                x.Stock.ProductionBatchNumber,
                x.Stock.ProductName,
                x.Stock.ProductSpecification,
                x.Stock.Quantity,
                x.Stock.Status,
                x.Stock.SourceRawMaterialBatchNumber,
                x.Stock.ReceivedAt,
                x.Batch.ProducerAccount,
                x.Batch.ProductionDate,
                x.Batch.ProductionQuantity,
                ProcessFlow = x.Batch.ProcessInfo != null ? x.Batch.ProcessInfo.ProcessFlow : null,
                EquipmentInfo = x.Batch.ProcessInfo != null ? x.Batch.ProcessInfo.EquipmentInfo : null,
                ProductionEnvironment = x.Batch.ProcessInfo != null ? x.Batch.ProcessInfo.ProductionEnvironment : null,
                ShelfLife = x.Batch.ProcessInfo != null ? x.Batch.ProcessInfo.ShelfLife : null,
                ProcessTime = x.Batch.ProcessInfo != null ? (DateTime?)x.Batch.ProcessInfo.ProcessTime : null,
                OperatorName = x.Batch.ProcessInfo != null ? x.Batch.ProcessInfo.OperatorName : null,
                QualityInspectionReport = x.Batch.ProcessInfo != null ? x.Batch.ProcessInfo.QualityInspectionReport : null,
                ActualInboundQuantity = x.Batch.ProcessInfo != null ? (decimal?)x.Batch.ProcessInfo.ActualInboundQuantity : null,
                InboundTime = x.Batch.ProcessInfo != null ? (DateTime?)x.Batch.ProcessInfo.InboundTime : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Consumer))]
    public async Task<ActionResult<IEnumerable<ConsumerOrderListItemResponse>>> GetOrders(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var items = await dbContext.ConsumerOrders
            .AsNoTracking()
            .Where(x => x.ConsumerUserId == userId.Value)
            .GroupJoin(
                dbContext.ConsumerShipmentRecords.AsNoTracking(),
                order => order.Id,
                shipment => shipment.ConsumerOrderId,
                (order, shipmentGroup) => new { order, shipment = shipmentGroup.FirstOrDefault() })
            .OrderByDescending(x => x.order.CreatedAt)
            .Select(x => new ConsumerOrderListItemResponse
            {
                Id = x.order.Id,
                OrderNumber = x.order.OrderNumber,
                SellerAccount = x.order.SellerAccount,
                ConsumerAccount = x.order.ConsumerAccount,
                ProductionBatchNumber = x.order.ProductionBatchNumber,
                ProductName = x.order.ProductName,
                Quantity = x.order.Quantity,
                Status = x.order.Status,
                CreatedAt = x.order.CreatedAt,
                LogisticsNumber = x.shipment != null ? x.shipment.LogisticsNumber : null,
                VehicleInfo = x.shipment != null ? x.shipment.VehicleInfo : null,
                DriverName = x.shipment != null ? x.shipment.DriverName : null,
                ContactPhone = x.shipment != null ? x.shipment.ContactPhone : null,
                FactoryInspectionReport = x.shipment != null ? x.shipment.FactoryInspectionReport : null,
                ShipmentStatus = x.shipment != null ? x.shipment.Status : null,
                ShippedAt = x.shipment != null ? x.shipment.ShippedAt : null,
                ReceivedAt = x.shipment != null ? x.shipment.ReceivedAt : null
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Consumer))]
    public async Task<ActionResult<ConsumerOrderListItemResponse>> CreateOrder(CreateConsumerOrderRequest request, CancellationToken cancellationToken)
    {
        var consumerUserId = GetCurrentUserId();
        var account = User.Identity?.Name;
        if (consumerUserId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var stock = await dbContext.SellerProductStocks
            .FirstOrDefaultAsync(x => x.Id == request.SellerProductStockId && x.SellerUserId == request.SellerUserId, cancellationToken);

        if (stock is null)
        {
            return NotFound("未找到可购买商品。");
        }

        if (request.Quantity > stock.Quantity)
        {
            return BadRequest("购买数量不能超过库存数量。");
        }

        stock.Quantity -= request.Quantity;
        stock.Status = stock.Quantity == 0 ? ProductStatus.Sold : ProductStatus.QualifiedInbound;
        stock.UpdatedAt = DateTime.UtcNow;

        var order = new ConsumerOrder
        {
            OrderNumber = $"CO{DateTime.Now:yyyyMMddHHmmssfff}",
            ConsumerUserId = consumerUserId.Value,
            ConsumerAccount = account,
            SellerUserId = stock.SellerUserId,
            SellerAccount = stock.SellerAccount,
            SellerProductStockId = stock.Id,
            ProductionBatchNumber = stock.ProductionBatchNumber,
            ProductName = stock.ProductName,
            Quantity = request.Quantity,
            Status = ConsumerOrderStatus.Paid,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        dbContext.ConsumerOrders.Add(order);
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ConsumerOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Create",
            EventName = "消费者下单",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                order.ProductionBatchNumber,
                order.ProductName,
                order.Quantity
            }),
            LastUpdateTime = order.CreatedAt
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new ConsumerOrderListItemResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            SellerAccount = order.SellerAccount,
            ConsumerAccount = order.ConsumerAccount,
            ProductionBatchNumber = order.ProductionBatchNumber,
            ProductName = order.ProductName,
            Quantity = order.Quantity,
            Status = order.Status,
            CreatedAt = order.CreatedAt
        });
    }

    [HttpPost("{id:guid}/receive")]
    [Authorize(Roles = nameof(UserRole.Consumer))]
    public async Task<IActionResult> ReceiveOrder(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var order = await dbContext.ConsumerOrders
            .FirstOrDefaultAsync(x => x.Id == id && x.ConsumerUserId == userId.Value, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != ConsumerOrderStatus.Shipped)
        {
            return BadRequest("当前订单尚未发货，不能确认收货。");
        }

        var shipment = await dbContext.ConsumerShipmentRecords
            .FirstOrDefaultAsync(x => x.ConsumerOrderId == id, cancellationToken);
        if (shipment is null)
        {
            return NotFound("未找到消费者物流记录。");
        }

        var now = DateTime.UtcNow;
        order.Status = ConsumerOrderStatus.Received;
        order.UpdatedAt = now;

        shipment.Status = ShipmentStatus.Received;
        shipment.ReceivedAt = now;
        shipment.UpdatedAt = now;

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ConsumerOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Receive",
            EventName = "消费者确认收货",
            OperatorAccount = order.ConsumerAccount,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                order.Status,
                shipment.LogisticsNumber
            }),
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : null;
    }
}
