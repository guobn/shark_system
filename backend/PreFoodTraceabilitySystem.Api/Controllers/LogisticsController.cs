using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Logistics;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.LogisticsProvider))]
public class LogisticsController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet("shipments")]
    public async Task<ActionResult<IEnumerable<LogisticsShipmentItemResponse>>> GetShipments(CancellationToken cancellationToken)
    {
        var rawMaterialShipments = await dbContext.ShipmentRecords
            .AsNoTracking()
            .Select(x => new LogisticsShipmentItemResponse
            {
                Id = x.Id,
                StageType = "RawMaterial",
                StageName = "原料商 -> 生产商",
                OrderNumber = x.OrderNumber,
                LogisticsNumber = x.LogisticsNumber,
                VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(x.VehicleInfo),
                DriverName = x.DriverName,
                ContactPhone = x.ContactPhone,
                FactoryInspectionReport = x.FactoryInspectionReport,
                FromAccount = x.SupplierAccount,
                ToAccount = x.ProducerAccount,
                BatchNumber = x.RawMaterialBatchNumber,
                Quantity = x.Quantity,
                Status = x.Status,
                ShippedAt = x.ShippedAt,
                ReceivedAt = x.ReceivedAt
            })
            .ToListAsync(cancellationToken);

        var productShipments = await dbContext.ProductShipmentRecords
            .AsNoTracking()
            .Select(x => new LogisticsShipmentItemResponse
            {
                Id = x.Id,
                StageType = "Product",
                StageName = "生产商 -> 销售商",
                OrderNumber = x.OrderNumber,
                LogisticsNumber = x.LogisticsNumber,
                VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(x.VehicleInfo),
                DriverName = x.DriverName,
                ContactPhone = x.ContactPhone,
                FactoryInspectionReport = x.FactoryInspectionReport,
                FromAccount = x.ProducerAccount,
                ToAccount = x.SellerAccount,
                BatchNumber = x.ProductionBatchNumber,
                Quantity = x.Quantity,
                Status = x.Status,
                ShippedAt = x.ShippedAt,
                ReceivedAt = x.ReceivedAt
            })
            .ToListAsync(cancellationToken);

        var consumerShipments = await dbContext.ConsumerShipmentRecords
            .AsNoTracking()
            .Select(x => new LogisticsShipmentItemResponse
            {
                Id = x.Id,
                StageType = "Retail",
                StageName = "销售商 -> 消费者",
                OrderNumber = x.OrderNumber,
                LogisticsNumber = x.LogisticsNumber,
                VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(x.VehicleInfo),
                DriverName = x.DriverName,
                ContactPhone = x.ContactPhone,
                FactoryInspectionReport = x.FactoryInspectionReport,
                FromAccount = x.SellerAccount,
                ToAccount = x.ConsumerAccount,
                BatchNumber = x.ProductionBatchNumber,
                Quantity = x.Quantity,
                Status = x.Status,
                ShippedAt = x.ShippedAt,
                ReceivedAt = x.ReceivedAt
            })
            .ToListAsync(cancellationToken);

        var items = rawMaterialShipments
            .Concat(productShipments)
            .Concat(consumerShipments)
            .OrderByDescending(x => x.ShippedAt)
            .ToList();

        return Ok(items);
    }

    [HttpGet("shipments/{stageType}/{id:guid}")]
    public async Task<ActionResult<LogisticsShipmentDetailResponse>> GetShipmentDetail(
        string stageType,
        Guid id,
        CancellationToken cancellationToken)
    {
        var normalizedStageType = stageType.Trim().ToLowerInvariant();

        if (normalizedStageType == "rawmaterial")
        {
            var detail = await dbContext.ShipmentRecords
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Join(
                    dbContext.PurchaseOrders.AsNoTracking(),
                    shipment => shipment.PurchaseOrderId,
                    order => order.Id,
                    (shipment, order) => new LogisticsShipmentDetailResponse
                    {
                        Id = shipment.Id,
                        StageType = "RawMaterial",
                        StageName = "原料商 -> 生产商",
                        OrderNumber = shipment.OrderNumber,
                        LogisticsNumber = shipment.LogisticsNumber,
                        ItemTypeLabel = "原料名称",
                        ItemName = order.RawMaterialName,
                        BatchNumber = shipment.RawMaterialBatchNumber,
                        Quantity = shipment.Quantity,
                        TransportRequirement = order.TransportRequirement,
                        VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
                        DriverName = shipment.DriverName,
                        ContactPhone = shipment.ContactPhone,
                        FactoryInspectionReport = shipment.FactoryInspectionReport,
                        FromAccount = shipment.SupplierAccount,
                        ToAccount = shipment.ProducerAccount,
                        Status = shipment.Status,
                        ShippedAt = shipment.ShippedAt,
                        ReceivedAt = shipment.ReceivedAt
                    })
                .FirstOrDefaultAsync(cancellationToken);

            return detail is null ? NotFound() : Ok(detail);
        }

        if (normalizedStageType == "product")
        {
            var detail = await dbContext.ProductShipmentRecords
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Join(
                    dbContext.ProductSalesOrders.AsNoTracking(),
                    shipment => shipment.ProductSalesOrderId,
                    order => order.Id,
                    (shipment, order) => new LogisticsShipmentDetailResponse
                    {
                        Id = shipment.Id,
                        StageType = "Product",
                        StageName = "生产商 -> 销售商",
                        OrderNumber = shipment.OrderNumber,
                        LogisticsNumber = shipment.LogisticsNumber,
                        ItemTypeLabel = "商品名称",
                        ItemName = order.ProductName,
                        BatchNumber = shipment.ProductionBatchNumber,
                        Quantity = shipment.Quantity,
                        TransportRequirement = order.TransportRequirement,
                        VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
                        DriverName = shipment.DriverName,
                        ContactPhone = shipment.ContactPhone,
                        FactoryInspectionReport = shipment.FactoryInspectionReport,
                        FromAccount = shipment.ProducerAccount,
                        ToAccount = shipment.SellerAccount,
                        Status = shipment.Status,
                        ShippedAt = shipment.ShippedAt,
                        ReceivedAt = shipment.ReceivedAt
                    })
                .FirstOrDefaultAsync(cancellationToken);

            return detail is null ? NotFound() : Ok(detail);
        }

        if (normalizedStageType == "retail")
        {
            var detail = await dbContext.ConsumerShipmentRecords
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Join(
                    dbContext.ConsumerOrders.AsNoTracking(),
                    shipment => shipment.ConsumerOrderId,
                    order => order.Id,
                    (shipment, order) => new LogisticsShipmentDetailResponse
                    {
                        Id = shipment.Id,
                        StageType = "Retail",
                        StageName = "销售商 -> 消费者",
                        OrderNumber = shipment.OrderNumber,
                        LogisticsNumber = shipment.LogisticsNumber,
                        ItemTypeLabel = "商品名称",
                        ItemName = order.ProductName,
                        BatchNumber = shipment.ProductionBatchNumber,
                        Quantity = shipment.Quantity,
                        TransportRequirement = null,
                        VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
                        DriverName = shipment.DriverName,
                        ContactPhone = shipment.ContactPhone,
                        FactoryInspectionReport = shipment.FactoryInspectionReport,
                        FromAccount = shipment.SellerAccount,
                        ToAccount = shipment.ConsumerAccount,
                        Status = shipment.Status,
                        ShippedAt = shipment.ShippedAt,
                        ReceivedAt = shipment.ReceivedAt
                    })
                .FirstOrDefaultAsync(cancellationToken);

            return detail is null ? NotFound() : Ok(detail);
        }

        return BadRequest("不支持的物流阶段类型。");
    }
}
