using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Consumer;
using PreFoodTraceabilitySystem.Api.Dtos.Logistics;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Seller))]
public class SellerConsumerOrdersController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConsumerOrderListItemResponse>>> GetOrders(CancellationToken cancellationToken)
    {
        var sellerUserId = GetCurrentUserId();
        if (sellerUserId is null)
        {
            return Unauthorized();
        }

        var shipments = dbContext.ConsumerShipmentRecords.AsNoTracking();

        var items = await dbContext.ConsumerOrders
            .AsNoTracking()
            .Where(x => x.SellerUserId == sellerUserId.Value)
            .GroupJoin(
                shipments,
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
                VehicleInfo = x.shipment != null ? ShipmentVehicleFormatter.GetDisplayVehicleInfo(x.shipment.VehicleInfo) : null,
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

    [HttpPost("{id:guid}/ship")]
    public async Task<ActionResult<ShipmentRecordResponse>> ShipOrder(Guid id, CreateShipmentRequest request, CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name ?? string.Empty;
        var order = await dbContext.ConsumerOrders.FirstOrDefaultAsync(x => x.Id == id && x.SellerAccount == account, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != ConsumerOrderStatus.Paid)
        {
            return BadRequest("当前订单状态不允许发货。");
        }

        var exists = await dbContext.ConsumerShipmentRecords.AnyAsync(x => x.ConsumerOrderId == id, cancellationToken);
        if (exists)
        {
            return Conflict("该订单已创建发货记录。");
        }

        if (string.IsNullOrWhiteSpace(request.LogisticsNumber))
        {
            return BadRequest("请填写物流单号。");
        }

        var now = DateTime.UtcNow;
        var shipment = new ConsumerShipmentRecord
        {
            ConsumerOrderId = order.Id,
            OrderNumber = order.OrderNumber,
            LogisticsNumber = request.LogisticsNumber.Trim(),
            VehicleInfo = ShipmentVehicleFormatter.BuildVehicleInfo(request.VehicleInfo.Trim(), request.DriverName.Trim(), request.ContactPhone.Trim()),
            DriverName = request.DriverName.Trim(),
            ContactPhone = request.ContactPhone.Trim(),
            FactoryInspectionReport = request.FactoryInspectionReport?.Trim(),
            SellerAccount = order.SellerAccount,
            ConsumerAccount = order.ConsumerAccount,
            ProductionBatchNumber = order.ProductionBatchNumber,
            Quantity = order.Quantity,
            Status = ShipmentStatus.InTransit,
            ShippedAt = now,
            CreatedAt = now,
            UpdatedAt = now
        };

        order.Status = ConsumerOrderStatus.Shipped;
        order.UpdatedAt = now;

        dbContext.ConsumerShipmentRecords.Add(shipment);
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ConsumerOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Ship",
            EventName = "销售商向消费者发货",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                shipment.LogisticsNumber,
                shipment.VehicleInfo,
                shipment.DriverName,
                shipment.ContactPhone,
                shipment.Quantity
            }),
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new ShipmentRecordResponse
        {
            Id = shipment.Id,
            PurchaseOrderId = shipment.ConsumerOrderId,
            OrderNumber = shipment.OrderNumber,
            LogisticsNumber = shipment.LogisticsNumber,
            VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
            DriverName = shipment.DriverName,
            ContactPhone = shipment.ContactPhone,
            FactoryInspectionReport = shipment.FactoryInspectionReport,
            SupplierAccount = shipment.SellerAccount,
            ProducerAccount = shipment.ConsumerAccount,
            RawMaterialBatchNumber = shipment.ProductionBatchNumber,
            Quantity = shipment.Quantity,
            Status = shipment.Status,
            ShippedAt = shipment.ShippedAt,
            ReceivedAt = shipment.ReceivedAt
        });
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : null;
    }
}
