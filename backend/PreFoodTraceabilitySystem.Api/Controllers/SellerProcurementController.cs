using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Logistics;
using PreFoodTraceabilitySystem.Api.Dtos.Sales;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellerProcurementController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet("sources")]
    [Authorize(Roles = nameof(UserRole.Seller))]
    public async Task<ActionResult<IEnumerable<ProducerProductSourceResponse>>> GetSources(CancellationToken cancellationToken)
    {
        var items = await dbContext.ProducerProductStocks
            .AsNoTracking()
            .Join(
                dbContext.ProductBatches.AsNoTracking().Include(x => x.ProcessInfo),
                stock => stock.ProductBatchId,
                batch => batch.Id,
                (stock, batch) => new { stock, batch })
            .Join(
                dbContext.UserProfiles.AsNoTracking(),
                item => item.stock.ProducerUserId,
                profile => profile.UserAccountId,
                (item, profile) => new { item.stock, item.batch, profile })
            .Where(x => x.stock.Status == ProductStatus.QualifiedInbound && x.stock.Quantity > 0)
            .OrderByDescending(x => x.stock.InboundTime)
            .Select(x => new ProducerProductSourceResponse
            {
                ProductStockId = x.stock.Id,
                ProducerUserId = x.stock.ProducerUserId,
                ProducerAccount = x.stock.ProducerAccount,
                ProducerName = string.IsNullOrWhiteSpace(x.profile.CompanyName) ? x.profile.Name : x.profile.CompanyName!,
                ProductBatchId = x.stock.ProductBatchId,
                ProductionBatchNumber = x.stock.ProductionBatchNumber,
                ProductName = x.stock.ProductName,
                ProductSpecification = x.stock.ProductSpecification,
                InboundTime = x.stock.InboundTime,
                ShelfLife = x.batch.ProcessInfo != null ? x.batch.ProcessInfo.ShelfLife : string.Empty,
                Quantity = x.stock.Quantity,
                Status = x.stock.Status,
                SourceRawMaterialBatchNumber = x.stock.SourceRawMaterialBatchNumber
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("orders")]
    [Authorize(Roles = nameof(UserRole.Seller))]
    public async Task<ActionResult<IEnumerable<ProductSalesOrderListItemResponse>>> GetOrders(CancellationToken cancellationToken)
    {
        var sellerUserId = GetCurrentUserId();
        if (sellerUserId is null)
        {
            return Unauthorized();
        }

        var items = await dbContext.ProductSalesOrders
            .AsNoTracking()
            .Where(x => x.SellerUserId == sellerUserId.Value)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ProductSalesOrderListItemResponse
            {
                Id = x.Id,
                OrderNumber = x.OrderNumber,
                SellerAccount = x.SellerAccount,
                ProducerName = x.ProducerName,
                ProducerAccount = x.ProducerAccount,
                ProductionBatchNumber = x.ProductionBatchNumber,
                ProductName = x.ProductName,
                OrderQuantity = x.OrderQuantity,
                ExpectedDeliveryDate = x.ExpectedDeliveryDate,
                TransportRequirement = x.TransportRequirement,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("orders/{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Seller))]
    public async Task<ActionResult<ProductSalesOrderListItemResponse>> GetOrderDetail(Guid id, CancellationToken cancellationToken)
    {
        var sellerUserId = GetCurrentUserId();
        if (sellerUserId is null)
        {
            return Unauthorized();
        }

        var item = await dbContext.ProductSalesOrders
            .AsNoTracking()
            .Where(x => x.Id == id && x.SellerUserId == sellerUserId.Value)
            .Select(x => new ProductSalesOrderListItemResponse
            {
                Id = x.Id,
                OrderNumber = x.OrderNumber,
                SellerAccount = x.SellerAccount,
                ProducerName = x.ProducerName,
                ProducerAccount = x.ProducerAccount,
                ProductionBatchNumber = x.ProductionBatchNumber,
                ProductName = x.ProductName,
                OrderQuantity = x.OrderQuantity,
                ExpectedDeliveryDate = x.ExpectedDeliveryDate,
                TransportRequirement = x.TransportRequirement,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpGet("producer-orders")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<ActionResult<IEnumerable<ProductSalesOrderListItemResponse>>> GetProducerOrders(CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var items = await dbContext.ProductSalesOrders
            .AsNoTracking()
            .Where(x => x.ProducerAccount == account)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ProductSalesOrderListItemResponse
            {
                Id = x.Id,
                OrderNumber = x.OrderNumber,
                SellerAccount = x.SellerAccount,
                ProducerName = x.ProducerName,
                ProducerAccount = x.ProducerAccount,
                ProductionBatchNumber = x.ProductionBatchNumber,
                ProductName = x.ProductName,
                OrderQuantity = x.OrderQuantity,
                ExpectedDeliveryDate = x.ExpectedDeliveryDate,
                TransportRequirement = x.TransportRequirement,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("producer-orders/{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<ActionResult<ProductSalesOrderListItemResponse>> GetProducerOrderDetail(Guid id, CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var item = await dbContext.ProductSalesOrders
            .AsNoTracking()
            .Where(x => x.Id == id && x.ProducerAccount == account)
            .Select(x => new ProductSalesOrderListItemResponse
            {
                Id = x.Id,
                OrderNumber = x.OrderNumber,
                SellerAccount = x.SellerAccount,
                ProducerName = x.ProducerName,
                ProducerAccount = x.ProducerAccount,
                ProductionBatchNumber = x.ProductionBatchNumber,
                ProductName = x.ProductName,
                OrderQuantity = x.OrderQuantity,
                ExpectedDeliveryDate = x.ExpectedDeliveryDate,
                TransportRequirement = x.TransportRequirement,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpGet("shipments")]
    [Authorize(Roles = $"{nameof(UserRole.Seller)},{nameof(UserRole.Producer)}")]
    public async Task<ActionResult<IEnumerable<ShipmentRecordResponse>>> GetShipments(CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var isSeller = User.IsInRole(nameof(UserRole.Seller));
        var query = dbContext.ProductShipmentRecords.AsNoTracking();
        query = isSeller ? query.Where(x => x.SellerAccount == account) : query.Where(x => x.ProducerAccount == account);

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ShipmentRecordResponse
            {
                Id = x.Id,
                PurchaseOrderId = x.ProductSalesOrderId,
                OrderNumber = x.OrderNumber,
                LogisticsNumber = x.LogisticsNumber,
                VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(x.VehicleInfo),
                DriverName = x.DriverName,
                ContactPhone = x.ContactPhone,
                FactoryInspectionReport = x.FactoryInspectionReport,
                SupplierAccount = x.ProducerAccount,
                ProducerAccount = x.SellerAccount,
                RawMaterialBatchNumber = x.ProductionBatchNumber,
                Quantity = x.Quantity,
                Status = x.Status,
                ShippedAt = x.ShippedAt,
                ReceivedAt = x.ReceivedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpPost("orders")]
    [Authorize(Roles = nameof(UserRole.Seller))]
    public async Task<ActionResult<ProductSalesOrderListItemResponse>> CreateOrder(CreateProductSalesOrderRequest request, CancellationToken cancellationToken)
    {
        var sellerUserId = GetCurrentUserId();
        var sellerAccount = User.Identity?.Name;
        if (sellerUserId is null || string.IsNullOrWhiteSpace(sellerAccount))
        {
            return Unauthorized();
        }

        var producerProfile = await dbContext.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserAccountId == request.ProducerUserId, cancellationToken);

        var stock = await dbContext.ProducerProductStocks
            .FirstOrDefaultAsync(x => x.Id == request.ProductStockId && x.ProducerUserId == request.ProducerUserId, cancellationToken);

        if (stock is null)
        {
            return NotFound("未找到可采购商品。");
        }

        if (stock.Status != ProductStatus.QualifiedInbound)
        {
            return BadRequest("当前商品状态不允许采购。");
        }

        if (request.OrderQuantity > stock.Quantity)
        {
            return BadRequest("采购数量不能超过当前库存数量。");
        }

        var order = new ProductSalesOrder
        {
            OrderNumber = $"SO{DateTime.Now:yyyyMMddHHmmssfff}",
            SellerUserId = sellerUserId.Value,
            SellerAccount = sellerAccount,
            ProducerUserId = stock.ProducerUserId,
            ProducerAccount = stock.ProducerAccount,
            ProducerName = producerProfile?.CompanyName ?? producerProfile?.Name ?? stock.ProducerAccount,
            ProductStockId = stock.Id,
            ProductionBatchNumber = stock.ProductionBatchNumber,
            ProductName = stock.ProductName,
            OrderQuantity = request.OrderQuantity,
            ExpectedDeliveryDate = request.ExpectedDeliveryDate,
            TransportRequirement = request.TransportRequirement?.Trim(),
            Status = SalesOrderStatus.PendingConfirmation,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        dbContext.ProductSalesOrders.Add(order);
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductSalesOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Create",
            EventName = "销售商发起商品采购订单",
            OperatorAccount = sellerAccount,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                order.ProductionBatchNumber,
                order.OrderQuantity,
                order.ExpectedDeliveryDate
            }),
            LastUpdateTime = order.CreatedAt
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new ProductSalesOrderListItemResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            SellerAccount = order.SellerAccount,
            ProducerName = order.ProducerName,
            ProducerAccount = order.ProducerAccount,
            ProductionBatchNumber = order.ProductionBatchNumber,
            ProductName = order.ProductName,
            OrderQuantity = order.OrderQuantity,
            ExpectedDeliveryDate = order.ExpectedDeliveryDate,
            TransportRequirement = order.TransportRequirement,
            Status = order.Status,
            CreatedAt = order.CreatedAt
        });
    }

    [HttpPost("orders/{id:guid}/confirm")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<IActionResult> ConfirmOrder(Guid id, CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name ?? string.Empty;
        var order = await dbContext.ProductSalesOrders.FirstOrDefaultAsync(x => x.Id == id && x.ProducerAccount == account, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != SalesOrderStatus.PendingConfirmation)
        {
            return BadRequest("当前订单状态不允许确认。");
        }

        var stock = await dbContext.ProducerProductStocks.FirstOrDefaultAsync(x => x.Id == order.ProductStockId, cancellationToken);
        if (stock is null)
        {
            return NotFound("商品库存不存在。");
        }

        if (order.OrderQuantity > stock.Quantity)
        {
            return BadRequest("库存不足，无法确认订单。");
        }

        stock.Quantity -= order.OrderQuantity;
        stock.Status = ProductStatus.Locked;
        stock.UpdatedAt = DateTime.UtcNow;

        order.Status = SalesOrderStatus.Confirmed;
        order.UpdatedAt = DateTime.UtcNow;

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductSalesOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Confirm",
            EventName = "生产商确认商品采购订单",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                order.Status,
                stock.ProductionBatchNumber,
                stock.Quantity
            }),
            LastUpdateTime = order.UpdatedAt
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("orders/{id:guid}/ship")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<ActionResult<ShipmentRecordResponse>> ShipOrder(Guid id, CreateShipmentRequest request, CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name ?? string.Empty;
        var order = await dbContext.ProductSalesOrders.FirstOrDefaultAsync(x => x.Id == id && x.ProducerAccount == account, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != SalesOrderStatus.Confirmed)
        {
            return BadRequest("当前订单状态不允许发货。");
        }

        var exists = await dbContext.ProductShipmentRecords.AnyAsync(x => x.ProductSalesOrderId == id, cancellationToken);
        if (exists)
        {
            return Conflict("该订单已创建发货记录。");
        }

        var stock = await dbContext.ProducerProductStocks.FirstOrDefaultAsync(x => x.Id == order.ProductStockId, cancellationToken);
        if (stock is null)
        {
            return NotFound("商品库存不存在。");
        }

        if (string.IsNullOrWhiteSpace(request.LogisticsNumber))
        {
            return BadRequest("请填写物流单号。");
        }

        var now = DateTime.UtcNow;
        var shipment = new ProductShipmentRecord
        {
            ProductSalesOrderId = order.Id,
            OrderNumber = order.OrderNumber,
            LogisticsNumber = request.LogisticsNumber.Trim(),
            VehicleInfo = ShipmentVehicleFormatter.BuildVehicleInfo(request.VehicleInfo.Trim(), request.DriverName.Trim(), request.ContactPhone.Trim()),
            DriverName = request.DriverName.Trim(),
            ContactPhone = request.ContactPhone.Trim(),
            FactoryInspectionReport = request.FactoryInspectionReport?.Trim(),
            ProducerAccount = order.ProducerAccount,
            SellerAccount = order.SellerAccount,
            ProductionBatchNumber = order.ProductionBatchNumber,
            Quantity = order.OrderQuantity,
            Status = ShipmentStatus.InTransit,
            ShippedAt = now,
            CreatedAt = now,
            UpdatedAt = now
        };

        order.Status = SalesOrderStatus.Shipped;
        order.UpdatedAt = now;
        stock.Status = ProductStatus.InTransit;
        stock.UpdatedAt = now;

        dbContext.ProductShipmentRecords.Add(shipment);
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductSalesOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Ship",
            EventName = "生产商发货给销售商",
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
            PurchaseOrderId = shipment.ProductSalesOrderId,
            OrderNumber = shipment.OrderNumber,
            LogisticsNumber = shipment.LogisticsNumber,
            VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
            DriverName = shipment.DriverName,
            ContactPhone = shipment.ContactPhone,
            FactoryInspectionReport = shipment.FactoryInspectionReport,
            SupplierAccount = shipment.ProducerAccount,
            ProducerAccount = shipment.SellerAccount,
            RawMaterialBatchNumber = shipment.ProductionBatchNumber,
            Quantity = shipment.Quantity,
            Status = shipment.Status,
            ShippedAt = shipment.ShippedAt,
            ReceivedAt = shipment.ReceivedAt
        });
    }

    [HttpPost("orders/{id:guid}/receive")]
    [Authorize(Roles = nameof(UserRole.Seller))]
    public async Task<IActionResult> ReceiveOrder(Guid id, CancellationToken cancellationToken)
    {
        var sellerUserId = GetCurrentUserId();
        var account = User.Identity?.Name ?? string.Empty;
        if (sellerUserId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var order = await dbContext.ProductSalesOrders.FirstOrDefaultAsync(x => x.Id == id && x.SellerAccount == account, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != SalesOrderStatus.Shipped)
        {
            return BadRequest("当前订单状态不允许收货。");
        }

        var shipment = await dbContext.ProductShipmentRecords.FirstOrDefaultAsync(x => x.ProductSalesOrderId == id, cancellationToken);
        if (shipment is null)
        {
            return NotFound("未找到发货记录。");
        }

        var producerStock = await dbContext.ProducerProductStocks.FirstOrDefaultAsync(x => x.Id == order.ProductStockId, cancellationToken);
        if (producerStock is null)
        {
            return NotFound("商品库存不存在。");
        }

        var now = DateTime.UtcNow;
        shipment.Status = ShipmentStatus.Received;
        shipment.ReceivedAt = now;
        shipment.UpdatedAt = now;

        order.Status = SalesOrderStatus.Completed;
        order.UpdatedAt = now;

        producerStock.Status = ProductStatus.Sold;
        producerStock.UpdatedAt = now;

        dbContext.SellerProductStocks.Add(new SellerProductStock
        {
            SellerUserId = sellerUserId.Value,
            SellerAccount = account,
            SourceProductBatchId = producerStock.ProductBatchId,
            ProductSalesOrderId = order.Id,
            ProductionBatchNumber = producerStock.ProductionBatchNumber,
            ProductName = producerStock.ProductName,
            ProductSpecification = producerStock.ProductSpecification,
            Quantity = order.OrderQuantity,
            Status = ProductStatus.QualifiedInbound,
            SourceRawMaterialBatchNumber = producerStock.SourceRawMaterialBatchNumber,
            ReceivedAt = now,
            CreatedAt = now,
            UpdatedAt = now
        });

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "ProductSalesOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Receive",
            EventName = "销售商确认收货",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                shipment.LogisticsNumber,
                producerStock.ProductionBatchNumber,
                order.OrderQuantity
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
