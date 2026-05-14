using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;
using PreFoodTraceabilitySystem.Api.Dtos.Logistics;
using PreFoodTraceabilitySystem.Api.Dtos.Purchase;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Interfaces;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Services;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProducerProcurementController(TraceabilityDbContext dbContext, IBlockchainService blockchainService) : ControllerBase
{
    [HttpGet("sources")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<ActionResult<IEnumerable<RawMaterialProcurementSourceResponse>>> GetSources(CancellationToken cancellationToken)
    {
        var items = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .Join(
                dbContext.UserProfiles.AsNoTracking(),
                raw => raw.SupplierUserId,
                profile => profile.UserAccountId,
                (raw, profile) => new { raw, profile })
            .Where(x => x.raw.Status == RawMaterialStatus.QualifiedInStock && x.raw.CurrentQuantity > 0)
            .OrderByDescending(x => x.raw.CreatedAt)
            .Select(x => new RawMaterialProcurementSourceResponse
            {
                RawMaterialBatchId = x.raw.Id,
                SupplierUserId = x.raw.SupplierUserId,
                SupplierAccount = x.raw.SupplierAccount,
                SupplierName = string.IsNullOrWhiteSpace(x.profile.CompanyName) ? x.profile.Name : x.profile.CompanyName!,
                BatchNumber = x.raw.BatchNumber,
                Name = x.raw.Name,
                Specification = x.raw.Specification,
                Variety = x.raw.Variety,
                Category = x.raw.Category,
                CurrentQuantity = x.raw.CurrentQuantity,
                InboundDate = x.raw.InboundDate,
                HarvestDate = x.raw.HarvestDate,
                ShelfLife = x.raw.ShelfLife,
                Status = x.raw.Status
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("orders")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<ActionResult<IEnumerable<PurchaseOrderListItemResponse>>> GetOrders(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var orders = await dbContext.PurchaseOrders
            .AsNoTracking()
            .Where(x => x.ProducerUserId == userId.Value)
            .GroupJoin(
                dbContext.RawMaterialBatches.AsNoTracking(),
                order => order.RawMaterialBatchNumber,
                raw => raw.BatchNumber,
                (order, raws) => new { order, raw = raws.FirstOrDefault() })
            .OrderByDescending(x => x.order.CreatedAt)
            .Select(x => new PurchaseOrderListItemResponse
            {
                Id = x.order.Id,
                OrderNumber = x.order.OrderNumber,
                SupplierName = x.order.SupplierName,
                SupplierAccount = x.order.SupplierAccount,
                RawMaterialBatchNumber = x.order.RawMaterialBatchNumber,
                RawMaterialName = x.order.RawMaterialName,
                RawMaterialSpecification = x.raw != null ? x.raw.Specification : string.Empty,
                OrderQuantity = x.order.OrderQuantity,
                ExpectedDeliveryDate = x.order.ExpectedDeliveryDate,
                Status = x.order.Status,
                CreatedAt = x.order.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(orders);
    }

    [HttpGet("supplier-orders")]
    [Authorize(Roles = nameof(UserRole.RawMaterialSupplier))]
    public async Task<ActionResult<IEnumerable<PurchaseOrderListItemResponse>>> GetSupplierOrders(CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var orders = await dbContext.PurchaseOrders
            .AsNoTracking()
            .Where(x => x.SupplierAccount == account)
            .GroupJoin(
                dbContext.RawMaterialBatches.AsNoTracking(),
                order => order.RawMaterialBatchNumber,
                raw => raw.BatchNumber,
                (order, raws) => new { order, raw = raws.FirstOrDefault() })
            .OrderByDescending(x => x.order.CreatedAt)
            .Select(x => new PurchaseOrderListItemResponse
            {
                Id = x.order.Id,
                OrderNumber = x.order.OrderNumber,
                SupplierName = x.order.SupplierName,
                SupplierAccount = x.order.SupplierAccount,
                RawMaterialBatchNumber = x.order.RawMaterialBatchNumber,
                RawMaterialName = x.order.RawMaterialName,
                RawMaterialSpecification = x.raw != null ? x.raw.Specification : string.Empty,
                OrderQuantity = x.order.OrderQuantity,
                ExpectedDeliveryDate = x.order.ExpectedDeliveryDate,
                Status = x.order.Status,
                CreatedAt = x.order.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(orders);
    }

    [HttpGet("orders/{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.Producer)},{nameof(UserRole.RawMaterialSupplier)}")]
    public async Task<ActionResult<PurchaseOrderDetailResponse>> GetOrderDetail(Guid id, CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var isProducer = User.IsInRole(nameof(UserRole.Producer));
        var order = await dbContext.PurchaseOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id && (isProducer ? x.ProducerAccount == account : x.SupplierAccount == account),
                cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        var rawMaterialImageUrl = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .Where(x => x.BatchNumber == order.RawMaterialBatchNumber)
            .Select(x => x.ImageUrl)
            .FirstOrDefaultAsync(cancellationToken);

        return Ok(new PurchaseOrderDetailResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            ProducerAccount = order.ProducerAccount,
            SupplierName = order.SupplierName,
            SupplierAccount = order.SupplierAccount,
            RawMaterialBatchNumber = order.RawMaterialBatchNumber,
            RawMaterialName = order.RawMaterialName,
            ImageUrl = rawMaterialImageUrl,
            OrderQuantity = order.OrderQuantity,
            ExpectedDeliveryDate = order.ExpectedDeliveryDate,
            TransportRequirement = order.TransportRequirement,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        });
    }

    [HttpGet("shipments")]
    [Authorize(Roles = $"{nameof(UserRole.RawMaterialSupplier)},{nameof(UserRole.Producer)}")]
    public async Task<ActionResult<IEnumerable<ShipmentRecordResponse>>> GetShipments(CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var isProducer = User.IsInRole(nameof(UserRole.Producer));
        var query = dbContext.ShipmentRecords.AsNoTracking();
        query = isProducer
            ? query.Where(x => x.ProducerAccount == account)
            : query.Where(x => x.SupplierAccount == account);

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ShipmentRecordResponse
            {
                Id = x.Id,
                PurchaseOrderId = x.PurchaseOrderId,
                OrderNumber = x.OrderNumber,
                LogisticsNumber = x.LogisticsNumber,
                VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(x.VehicleInfo),
                DriverName = x.DriverName,
                ContactPhone = x.ContactPhone,
                FactoryInspectionReport = x.FactoryInspectionReport,
                SupplierAccount = x.SupplierAccount,
                ProducerAccount = x.ProducerAccount,
                RawMaterialBatchNumber = x.RawMaterialBatchNumber,
                Quantity = x.Quantity,
                Status = x.Status,
                ShippedAt = x.ShippedAt,
                ReceivedAt = x.ReceivedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpPost("orders")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<ActionResult<PurchaseOrderListItemResponse>> CreateOrder(CreatePurchaseOrderRequest request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var account = User.FindFirstValue(ClaimTypes.Name);
        if (userId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var supplierProfile = await dbContext.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserAccountId == request.SupplierUserId, cancellationToken);

        var rawMaterial = await dbContext.RawMaterialBatches
            .FirstOrDefaultAsync(x => x.Id == request.RawMaterialBatchId && x.SupplierUserId == request.SupplierUserId, cancellationToken);

        if (rawMaterial is null)
        {
            return NotFound("未找到可采购原料。");
        }

        if (rawMaterial.Status != RawMaterialStatus.QualifiedInStock)
        {
            return BadRequest("当前原料状态不允许采购。");
        }

        if (request.OrderQuantity > rawMaterial.CurrentQuantity)
        {
            return BadRequest("采购数量不能超过当前批次剩余数量。");
        }

        var expectedDeliveryDate = request.ExpectedDeliveryDate.Date;
        var inboundDate = rawMaterial.InboundDate.Date;
        if (expectedDeliveryDate <= inboundDate)
        {
            return BadRequest("期望交付日期必须晚于原料入库日期。");
        }

        var shelfLifeEndDate = GetShelfLifeEndDate(rawMaterial.HarvestDate, rawMaterial.ShelfLife);
        if (shelfLifeEndDate.HasValue && expectedDeliveryDate > shelfLifeEndDate.Value.Date)
        {
            return BadRequest($"期望交付日期不能晚于保质期截止日期 {shelfLifeEndDate.Value:yyyy-MM-dd}。");
        }

        var now = DateTime.UtcNow;
        var reservedBatch = rawMaterial;
        RawMaterialBatch? remainingBatch = null;
        AnchoredRecord? remainingBatchAnchoredRecord = null;

        if (rawMaterial.CurrentQuantity > request.OrderQuantity)
        {
            var remainingQuantity = rawMaterial.CurrentQuantity - request.OrderQuantity;
            var splitBatchNumber = await GenerateSplitBatchNumberAsync(rawMaterial.BatchNumber, cancellationToken);

            remainingBatch = new RawMaterialBatch
            {
                SupplierUserId = rawMaterial.SupplierUserId,
                SupplierAccount = rawMaterial.SupplierAccount,
                BatchNumber = splitBatchNumber,
                Name = rawMaterial.Name,
                Variety = rawMaterial.Variety,
                Category = rawMaterial.Category,
                ImageUrl = rawMaterial.ImageUrl,
                CurrentQuantity = remainingQuantity,
                Status = RawMaterialStatus.QualifiedInStock,
                OriginPlace = rawMaterial.OriginPlace,
                HarvestDate = rawMaterial.HarvestDate,
                InboundDate = rawMaterial.InboundDate,
                InboundQuantity = remainingQuantity,
                OutboundQuantity = 0,
                Specification = rawMaterial.Specification,
                PesticideTestReport = rawMaterial.PesticideTestReport,
                StorageCondition = rawMaterial.StorageCondition,
                ShelfLife = rawMaterial.ShelfLife,
                Description = rawMaterial.Description,
                LastUpdateTime = now,
                CreatedAt = now,
                UpdatedAt = now
            };
            remainingBatch.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(remainingBatch);

            var splitEventPayload = JsonSerializer.Serialize(new
            {
                remainingBatch.BatchNumber,
                remainingBatch.Name,
                remainingBatch.Variety,
                remainingBatch.Category,
                remainingBatch.Status,
                remainingBatch.InboundQuantity,
                ParentBatchNumber = rawMaterial.BatchNumber,
                ReservedQuantity = request.OrderQuantity
            });
            remainingBatchAnchoredRecord = await blockchainService.AnchorAsync(
                "RawMaterialBatch",
                remainingBatch.Id.ToString(),
                "SplitCreate",
                splitEventPayload,
                remainingBatch.DataHash ?? string.Empty,
                cancellationToken);

            remainingBatch.TxHash = remainingBatchAnchoredRecord.TxHash;
            remainingBatch.OnChainStatus = remainingBatchAnchoredRecord.OnChainStatus;
            remainingBatch.OnChainTime = remainingBatchAnchoredRecord.OnChainTime;

            reservedBatch.CurrentQuantity = request.OrderQuantity;
            reservedBatch.InboundQuantity = request.OrderQuantity;
        }

        var order = new PurchaseOrder
        {
            OrderNumber = $"PO{DateTime.Now:yyyyMMddHHmmssfff}",
            ProducerUserId = userId.Value,
            ProducerAccount = account,
            SupplierUserId = rawMaterial.SupplierUserId,
            SupplierAccount = rawMaterial.SupplierAccount,
            SupplierName = supplierProfile?.CompanyName ?? supplierProfile?.Name ?? rawMaterial.SupplierAccount,
            RawMaterialBatchNumber = rawMaterial.BatchNumber,
            RawMaterialName = rawMaterial.Name,
            OrderQuantity = request.OrderQuantity,
            ExpectedDeliveryDate = request.ExpectedDeliveryDate,
            TransportRequirement = request.TransportRequirement?.Trim(),
            Status = PurchaseOrderStatus.PendingConfirmation,
            CreatedAt = now,
            UpdatedAt = now
        };

        reservedBatch.Status = RawMaterialStatus.Locked;
        reservedBatch.LastUpdateTime = now;
        reservedBatch.UpdatedAt = now;
        reservedBatch.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(reservedBatch);

        var eventPayload = JsonSerializer.Serialize(new
        {
            order.OrderNumber,
            order.RawMaterialBatchNumber,
            order.OrderQuantity,
            order.ExpectedDeliveryDate,
            order.TransportRequirement
        });
        var anchoredRecord = await blockchainService.AnchorAsync(
            "PurchaseOrder",
            order.Id.ToString(),
            "Create",
            eventPayload,
            reservedBatch.DataHash ?? string.Empty,
            cancellationToken);

        dbContext.PurchaseOrders.Add(order);
        if (remainingBatch is not null)
        {
            dbContext.RawMaterialBatches.Add(remainingBatch);

            dbContext.TraceEvents.Add(new TraceEvent
            {
                BusinessType = "RawMaterialBatch",
                BusinessId = remainingBatch.Id.ToString(),
                EventType = "SplitCreate",
                EventName = "拆分生成子原料批次",
                OperatorAccount = account,
                EventDataJson = JsonSerializer.Serialize(new
                {
                    remainingBatch.BatchNumber,
                    remainingBatch.Name,
                    remainingBatch.CurrentQuantity,
                    ParentBatchNumber = rawMaterial.BatchNumber,
                    ReservedQuantity = request.OrderQuantity
                }),
                DataHash = remainingBatch.DataHash,
                TxHash = remainingBatchAnchoredRecord?.TxHash,
                OnChainStatus = remainingBatchAnchoredRecord?.OnChainStatus ?? remainingBatch.OnChainStatus,
                OnChainTime = remainingBatchAnchoredRecord?.OnChainTime ?? remainingBatch.OnChainTime,
                LastUpdateTime = now
            });
        }

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "PurchaseOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Create",
            EventName = "生产商发起采购订单",
            OperatorAccount = account,
            EventDataJson = eventPayload,
            DataHash = reservedBatch.DataHash,
            TxHash = anchoredRecord.TxHash,
            OnChainStatus = anchoredRecord.OnChainStatus,
            OnChainTime = anchoredRecord.OnChainTime,
            LastUpdateTime = order.CreatedAt
        });

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "RawMaterialBatch",
            BusinessId = reservedBatch.Id.ToString(),
            EventType = "Reserve",
            EventName = "生产商下单锁定原料",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                reservedBatch.BatchNumber,
                ReservedQuantity = reservedBatch.CurrentQuantity,
                RemainingBatchNumber = remainingBatch?.BatchNumber,
                RemainingQuantity = remainingBatch?.CurrentQuantity
            }),
            DataHash = reservedBatch.DataHash,
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new PurchaseOrderListItemResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            SupplierName = order.SupplierName,
            SupplierAccount = order.SupplierAccount,
            RawMaterialBatchNumber = order.RawMaterialBatchNumber,
            RawMaterialName = order.RawMaterialName,
            RawMaterialSpecification = rawMaterial.Specification,
            OrderQuantity = order.OrderQuantity,
            ExpectedDeliveryDate = order.ExpectedDeliveryDate,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            LatestOnChainRecord = OnChainRecordResponse.From(anchoredRecord)
        });
    }

    [HttpPost("orders/{id:guid}/confirm")]
    [Authorize(Roles = nameof(UserRole.RawMaterialSupplier))]
    public async Task<IActionResult> ConfirmOrder(Guid id, CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name ?? string.Empty;
        var order = await dbContext.PurchaseOrders.FirstOrDefaultAsync(x => x.Id == id && x.SupplierAccount == account, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != PurchaseOrderStatus.PendingConfirmation)
        {
            return BadRequest("当前订单状态不允许确认。");
        }

        var rawMaterial = await dbContext.RawMaterialBatches.FirstOrDefaultAsync(x => x.BatchNumber == order.RawMaterialBatchNumber, cancellationToken);
        if (rawMaterial is null)
        {
            return NotFound("原料批次不存在。");
        }

        if (rawMaterial.Status != RawMaterialStatus.Locked)
        {
            return BadRequest("当前原料未处于已锁定状态，无法确认订单。");
        }

        rawMaterial.OutboundQuantity = order.OrderQuantity;
        rawMaterial.LastUpdateTime = DateTime.UtcNow;
        rawMaterial.UpdatedAt = DateTime.UtcNow;
        rawMaterial.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(rawMaterial);

        order.Status = PurchaseOrderStatus.Confirmed;
        order.UpdatedAt = DateTime.UtcNow;

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "PurchaseOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Confirm",
            EventName = "原料商确认采购订单",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                order.Status,
                rawMaterial.BatchNumber,
                rawMaterial.CurrentQuantity
            }),
            DataHash = rawMaterial.DataHash,
            LastUpdateTime = order.UpdatedAt
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("orders/{id:guid}/ship")]
    [Authorize(Roles = nameof(UserRole.RawMaterialSupplier))]
    public async Task<ActionResult<ShipmentRecordResponse>> ShipOrder(Guid id, CreateShipmentRequest request, CancellationToken cancellationToken)
    {
        var account = User.Identity?.Name ?? string.Empty;
        var order = await dbContext.PurchaseOrders.FirstOrDefaultAsync(x => x.Id == id && x.SupplierAccount == account, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != PurchaseOrderStatus.Confirmed)
        {
            return BadRequest("当前订单状态不允许发货。");
        }

        var exists = await dbContext.ShipmentRecords.AnyAsync(x => x.PurchaseOrderId == id, cancellationToken);
        if (exists)
        {
            return Conflict("该订单已创建发货记录。");
        }

        var rawMaterial = await dbContext.RawMaterialBatches.FirstOrDefaultAsync(x => x.BatchNumber == order.RawMaterialBatchNumber, cancellationToken);
        if (rawMaterial is null)
        {
            return NotFound("原料批次不存在。");
        }

        if (string.IsNullOrWhiteSpace(request.VehicleInfo) ||
            string.IsNullOrWhiteSpace(request.DriverName) ||
            string.IsNullOrWhiteSpace(request.ContactPhone))
        {
            return BadRequest("请填写车辆信息、司机名称和联系电话。");
        }

        var now = DateTime.UtcNow;
        var shipment = new ShipmentRecord
        {
            PurchaseOrderId = order.Id,
            OrderNumber = order.OrderNumber,
            LogisticsNumber = await GenerateShipmentLogisticsNumberAsync(cancellationToken),
            VehicleInfo = ShipmentVehicleFormatter.BuildVehicleInfo(request.VehicleInfo.Trim(), request.DriverName.Trim(), request.ContactPhone.Trim()),
            DriverName = request.DriverName.Trim(),
            ContactPhone = request.ContactPhone.Trim(),
            FactoryInspectionReport = request.FactoryInspectionReport?.Trim(),
            SupplierAccount = order.SupplierAccount,
            ProducerAccount = order.ProducerAccount,
            RawMaterialBatchNumber = order.RawMaterialBatchNumber,
            Quantity = order.OrderQuantity,
            Status = ShipmentStatus.InTransit,
            ShippedAt = now,
            CreatedAt = now,
            UpdatedAt = now
        };

        order.Status = PurchaseOrderStatus.Shipped;
        order.UpdatedAt = now;

        rawMaterial.Status = RawMaterialStatus.InTransit;
        rawMaterial.LastUpdateTime = now;
        rawMaterial.UpdatedAt = now;
        rawMaterial.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(rawMaterial);

        dbContext.ShipmentRecords.Add(shipment);
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "PurchaseOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Ship",
            EventName = "原料商发货",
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
            DataHash = rawMaterial.DataHash,
            LastUpdateTime = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new ShipmentRecordResponse
        {
            Id = shipment.Id,
            PurchaseOrderId = shipment.PurchaseOrderId,
            OrderNumber = shipment.OrderNumber,
            LogisticsNumber = shipment.LogisticsNumber,
            VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
            DriverName = shipment.DriverName,
            ContactPhone = shipment.ContactPhone,
            FactoryInspectionReport = shipment.FactoryInspectionReport,
            SupplierAccount = shipment.SupplierAccount,
            ProducerAccount = shipment.ProducerAccount,
            RawMaterialBatchNumber = shipment.RawMaterialBatchNumber,
            Quantity = shipment.Quantity,
            Status = shipment.Status,
            ShippedAt = shipment.ShippedAt,
            ReceivedAt = shipment.ReceivedAt
        });
    }

    [HttpPost("orders/{id:guid}/receive")]
    [Authorize(Roles = nameof(UserRole.Producer))]
    public async Task<IActionResult> ReceiveOrder(Guid id, CancellationToken cancellationToken)
    {
        var producerUserId = GetCurrentUserId();
        var account = User.Identity?.Name ?? string.Empty;
        if (producerUserId is null || string.IsNullOrWhiteSpace(account))
        {
            return Unauthorized();
        }

        var order = await dbContext.PurchaseOrders.FirstOrDefaultAsync(x => x.Id == id && x.ProducerAccount == account, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status != PurchaseOrderStatus.Shipped)
        {
            return BadRequest("当前订单状态不允许收货。");
        }

        var shipment = await dbContext.ShipmentRecords.FirstOrDefaultAsync(x => x.PurchaseOrderId == id, cancellationToken);
        if (shipment is null)
        {
            return NotFound("未找到发货记录。");
        }

        var rawMaterial = await dbContext.RawMaterialBatches.FirstOrDefaultAsync(x => x.BatchNumber == order.RawMaterialBatchNumber, cancellationToken);
        if (rawMaterial is null)
        {
            return NotFound("原料批次不存在。");
        }

        var now = DateTime.UtcNow;
        shipment.Status = ShipmentStatus.Received;
        shipment.ReceivedAt = now;
        shipment.UpdatedAt = now;

        order.Status = PurchaseOrderStatus.Completed;
        order.UpdatedAt = now;

        rawMaterial.Status = RawMaterialStatus.Sold;
        rawMaterial.LastUpdateTime = now;
        rawMaterial.UpdatedAt = now;
        rawMaterial.DataHash = IntegrityHashBuilder.BuildRawMaterialHash(rawMaterial);

        var stock = new ProducerRawMaterialStock
        {
            ProducerUserId = producerUserId.Value,
            ProducerAccount = account,
            SourceRawMaterialBatchId = rawMaterial.Id,
            PurchaseOrderId = order.Id,
            BatchNumber = rawMaterial.BatchNumber,
            Name = rawMaterial.Name,
            Variety = rawMaterial.Variety,
            Category = rawMaterial.Category,
            OriginPlace = rawMaterial.OriginPlace,
            Specification = rawMaterial.Specification,
            Quantity = order.OrderQuantity,
            Status = RawMaterialStatus.QualifiedInStock,
            PesticideTestReport = rawMaterial.PesticideTestReport,
            StorageCondition = rawMaterial.StorageCondition,
            ShelfLife = rawMaterial.ShelfLife,
            Description = rawMaterial.Description,
            ReceivedAt = now,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.ProducerRawMaterialStocks.Add(stock);
        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "PurchaseOrder",
            BusinessId = order.Id.ToString(),
            EventType = "Receive",
            EventName = "生产商确认收货",
            OperatorAccount = account,
            EventDataJson = JsonSerializer.Serialize(new
            {
                order.OrderNumber,
                shipment.LogisticsNumber,
                stock.BatchNumber,
                stock.Quantity
            }),
            DataHash = rawMaterial.DataHash,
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

    private static DateTime? GetShelfLifeEndDate(DateTime harvestDate, string? shelfLife)
    {
        if (string.IsNullOrWhiteSpace(shelfLife))
        {
            return null;
        }

        var digits = new string(shelfLife.Where(char.IsDigit).ToArray());
        if (!int.TryParse(digits, out var days))
        {
            return null;
        }

        return harvestDate.Date.AddDays(days);
    }

    private async Task<string> GenerateSplitBatchNumberAsync(string batchNumber, CancellationToken cancellationToken)
    {
        var index = 1;
        while (true)
        {
            var candidate = $"{batchNumber}-S{index:D2}";
            var exists = await dbContext.RawMaterialBatches
                .AsNoTracking()
                .AnyAsync(x => x.BatchNumber == candidate, cancellationToken);

            if (!exists)
            {
                return candidate;
            }

            index++;
        }
    }

    private async Task<string> GenerateShipmentLogisticsNumberAsync(CancellationToken cancellationToken)
    {
        var prefix = $"WL{DateTime.Now:yyyy-MM-dd}";
        var existingNumbers = await dbContext.ShipmentRecords
            .AsNoTracking()
            .Where(x => x.LogisticsNumber.StartsWith(prefix))
            .Select(x => x.LogisticsNumber)
            .ToListAsync(cancellationToken);

        var maxSequence = 0;
        foreach (var number in existingNumbers)
        {
            if (number.Length != prefix.Length + 3)
            {
                continue;
            }

            var suffix = number[prefix.Length..];
            if (int.TryParse(suffix, out var sequence) && sequence > maxSequence)
            {
                maxSequence = sequence;
            }
        }

        var nextSequence = maxSequence + 1;
        if (nextSequence > 999)
        {
            throw new InvalidOperationException($"今日物流单号已达到上限。Prefix={prefix}");
        }

        return $"{prefix}{nextSequence:D3}";
    }
}
