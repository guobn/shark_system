using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;
using PreFoodTraceabilitySystem.Api.Dtos.Trace;
using PreFoodTraceabilitySystem.Api.Utils;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TraceController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<TraceQueryResponse>> Query([FromQuery] string batchNumber, CancellationToken cancellationToken)
    {
        batchNumber = batchNumber?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(batchNumber))
        {
            return BadRequest("请输入生产批次号。");
        }

        var product = await dbContext.ProductBatches
            .AsNoTracking()
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.ProductionBatchNumber == batchNumber, cancellationToken);

        if (product is null)
        {
            return NotFound("未找到对应的生产批次溯源数据。");
        }

        var productSection = await BuildProductSection(product, cancellationToken);
        var timeline = await BuildTimeline(null, productSection, cancellationToken);

        return Ok(new TraceQueryResponse
        {
            QueryBatchNumber = batchNumber,
            Product = productSection,
            Timeline = timeline
        });
    }

    [HttpGet("integrity")]
    public async Task<ActionResult<DataIntegrityCheckResponse>> VerifyProductIntegrity([FromQuery] string batchNumber, CancellationToken cancellationToken)
    {
        batchNumber = batchNumber?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(batchNumber))
        {
            return BadRequest("请输入生产批次号。");
        }

        var product = await dbContext.ProductBatches
            .AsNoTracking()
            .Include(x => x.ProcessInfo)
            .FirstOrDefaultAsync(x => x.ProductionBatchNumber == batchNumber, cancellationToken);

        if (product is null)
        {
            return NotFound("未找到对应的生产批次数据。");
        }

        return Ok(ProductionController.BuildIntegrityResponse(product));
    }

    [HttpGet("raw-materials/{batchNumber}")]
    public async Task<ActionResult<TraceQueryResponse>> QueryRawMaterial(string batchNumber, CancellationToken cancellationToken)
    {
        batchNumber = batchNumber?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(batchNumber))
        {
            return BadRequest("请输入原料批次号。");
        }

        var rawMaterial = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BatchNumber == batchNumber, cancellationToken);

        if (rawMaterial is null)
        {
            return NotFound("未找到对应的原料批次溯源数据。");
        }

        var rawSection = await BuildRawMaterialSection(rawMaterial, cancellationToken);
        var timeline = await BuildTimeline(rawSection, null, cancellationToken);

        return Ok(new TraceQueryResponse
        {
            QueryBatchNumber = batchNumber,
            RawMaterial = rawSection,
            Timeline = timeline
        });
    }

    [HttpGet("raw-materials/{batchNumber}/integrity")]
    public async Task<ActionResult<DataIntegrityCheckResponse>> VerifyRawMaterialIntegrity(string batchNumber, CancellationToken cancellationToken)
    {
        batchNumber = batchNumber?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(batchNumber))
        {
            return BadRequest("请输入原料批次号。");
        }

        var rawMaterial = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BatchNumber == batchNumber, cancellationToken);

        if (rawMaterial is null)
        {
            return NotFound("未找到对应的原料批次数据。");
        }

        return Ok(RawMaterialsController.BuildIntegrityResponse(rawMaterial));
    }

    private async Task<RawMaterialTraceSection> BuildRawMaterialSection(Models.RawMaterialBatch rawMaterial, CancellationToken cancellationToken)
    {
        var orders = await dbContext.PurchaseOrders
            .AsNoTracking()
            .Where(x => x.RawMaterialBatchNumber == rawMaterial.BatchNumber)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        var orderIds = orders.Select(x => x.Id).ToList();
        var shipments = await dbContext.ShipmentRecords
            .AsNoTracking()
            .Where(x => orderIds.Contains(x.PurchaseOrderId))
            .ToListAsync(cancellationToken);

        return new RawMaterialTraceSection
        {
            Id = rawMaterial.Id,
            BatchNumber = rawMaterial.BatchNumber,
            SupplierAccount = rawMaterial.SupplierAccount,
            Name = rawMaterial.Name,
            Variety = rawMaterial.Variety,
            Category = rawMaterial.Category,
            OriginPlace = rawMaterial.OriginPlace,
            CurrentQuantity = rawMaterial.CurrentQuantity,
            InboundQuantity = rawMaterial.InboundQuantity,
            OutboundQuantity = rawMaterial.OutboundQuantity,
            Status = rawMaterial.Status,
            PesticideTestReport = rawMaterial.PesticideTestReport,
            StorageCondition = rawMaterial.StorageCondition,
            ShelfLife = rawMaterial.ShelfLife,
            Description = rawMaterial.Description,
            DataHash = rawMaterial.DataHash,
            TxHash = rawMaterial.TxHash,
            PurchaseOrders = orders.Select(order =>
            {
                var shipment = shipments.FirstOrDefault(x => x.PurchaseOrderId == order.Id);
                return new PurchaseTraceItem
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    ProducerAccount = order.ProducerAccount,
                    OrderQuantity = order.OrderQuantity,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    Shipment = shipment is null ? null : new ShipmentTraceItem
                    {
                        LogisticsNumber = shipment.LogisticsNumber,
                        VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
                        DriverName = shipment.DriverName,
                        ContactPhone = shipment.ContactPhone,
                        FactoryInspectionReport = shipment.FactoryInspectionReport,
                        Status = shipment.Status,
                        ShippedAt = shipment.ShippedAt,
                        ReceivedAt = shipment.ReceivedAt
                    }
                };
            }).ToList()
        };
    }

    private async Task<ProductTraceSection> BuildProductSection(Models.ProductBatch product, CancellationToken cancellationToken)
    {
        var salesOrders = await dbContext.ProductSalesOrders
            .AsNoTracking()
            .Where(x => x.ProductionBatchNumber == product.ProductionBatchNumber)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        var salesOrderIds = salesOrders.Select(x => x.Id).ToList();
        var shipments = await dbContext.ProductShipmentRecords
            .AsNoTracking()
            .Where(x => salesOrderIds.Contains(x.ProductSalesOrderId))
            .ToListAsync(cancellationToken);

        var consumerOrders = await dbContext.ConsumerOrders
            .AsNoTracking()
            .Where(x => x.ProductionBatchNumber == product.ProductionBatchNumber)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        var consumerOrderIds = consumerOrders.Select(x => x.Id).ToList();
        var consumerShipments = await dbContext.ConsumerShipmentRecords
            .AsNoTracking()
            .Where(x => consumerOrderIds.Contains(x.ConsumerOrderId))
            .ToListAsync(cancellationToken);

        var rawMaterialReferences = await BuildProductRawMaterialReferences(product.SourceRawMaterialBatchNumber, cancellationToken);

        return new ProductTraceSection
        {
            Id = product.Id,
            ProductionBatchNumber = product.ProductionBatchNumber,
            ProducerAccount = product.ProducerAccount,
            ProductName = product.ProductName,
            ProductSpecification = product.ProductSpecification,
            ProductionDate = product.ProductionDate,
            Status = product.Status,
            ProductionQuantity = product.ProductionQuantity,
            SourceRawMaterialBatchNumber = product.SourceRawMaterialBatchNumber,
            RawMaterials = rawMaterialReferences,
            ProcessFlow = product.ProcessInfo?.ProcessFlow,
            EquipmentInfo = product.ProcessInfo?.EquipmentInfo,
            ProductionEnvironment = product.ProcessInfo?.ProductionEnvironment,
            ShelfLife = product.ProcessInfo?.ShelfLife,
            ProcessTime = product.ProcessInfo?.ProcessTime,
            OperatorName = product.ProcessInfo?.OperatorName,
            QualityInspectionReport = product.ProcessInfo?.QualityInspectionReport,
            ActualInboundQuantity = product.ProcessInfo?.ActualInboundQuantity,
            InboundTime = product.ProcessInfo?.InboundTime,
            DataHash = product.DataHash,
            TxHash = product.TxHash,
            SalesOrders = salesOrders.Select(order =>
            {
                var shipment = shipments.FirstOrDefault(x => x.ProductSalesOrderId == order.Id);
                return new SalesTraceItem
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    SellerAccount = order.SellerAccount,
                    OrderQuantity = order.OrderQuantity,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    Shipment = shipment is null ? null : new ShipmentTraceItem
                    {
                        LogisticsNumber = shipment.LogisticsNumber,
                        VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(shipment.VehicleInfo),
                        DriverName = shipment.DriverName,
                        ContactPhone = shipment.ContactPhone,
                        FactoryInspectionReport = shipment.FactoryInspectionReport,
                        Status = shipment.Status,
                        ShippedAt = shipment.ShippedAt,
                        ReceivedAt = shipment.ReceivedAt
                    },
                    ConsumerOrders = consumerOrders
                        .Where(x => x.SellerUserId == order.SellerUserId)
                        .Select(x =>
                        {
                            var consumerShipment = consumerShipments.FirstOrDefault(y => y.ConsumerOrderId == x.Id);
                            return new ConsumerTraceItem
                            {
                                Id = x.Id,
                                OrderNumber = x.OrderNumber,
                                ConsumerAccount = x.ConsumerAccount,
                                Quantity = x.Quantity,
                                Status = x.Status,
                                CreatedAt = x.CreatedAt,
                                Shipment = consumerShipment is null ? null : new ShipmentTraceItem
                                {
                                    LogisticsNumber = consumerShipment.LogisticsNumber,
                                    VehicleInfo = ShipmentVehicleFormatter.GetDisplayVehicleInfo(consumerShipment.VehicleInfo),
                                    DriverName = consumerShipment.DriverName,
                                    ContactPhone = consumerShipment.ContactPhone,
                                    FactoryInspectionReport = consumerShipment.FactoryInspectionReport,
                                    Status = consumerShipment.Status,
                                    ShippedAt = consumerShipment.ShippedAt,
                                    ReceivedAt = consumerShipment.ReceivedAt
                                }
                            };
                        })
                        .ToList()
                };
            }).ToList()
        };
    }

    private async Task<List<ProductRawMaterialReference>> BuildProductRawMaterialReferences(
        string sourceRawMaterialBatchNumber,
        CancellationToken cancellationToken)
    {
        var references = ParseRawMaterialReferences(sourceRawMaterialBatchNumber);
        if (references.Count == 0)
        {
            return [];
        }

        var batchNumbers = references.Select(x => x.BatchNumber).Distinct().ToList();
        var rawMaterials = await dbContext.RawMaterialBatches
            .AsNoTracking()
            .Where(x => batchNumbers.Contains(x.BatchNumber))
            .Select(x => new { x.BatchNumber, x.Name })
            .ToListAsync(cancellationToken);

        return references.Select(item =>
        {
            var rawMaterial = rawMaterials.FirstOrDefault(x => x.BatchNumber == item.BatchNumber);
            return new ProductRawMaterialReference
            {
                BatchNumber = item.BatchNumber,
                Name = rawMaterial?.Name ?? string.Empty,
                UsageDescription = item.UsageDescription
            };
        }).ToList();
    }

    private static List<ProductRawMaterialReference> ParseRawMaterialReferences(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return [];
        }

        return value
            .Split('、', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(item =>
            {
                var leftBracketIndex = item.IndexOf('（');
                if (leftBracketIndex < 0)
                {
                    return new ProductRawMaterialReference
                    {
                        BatchNumber = item.Trim(),
                        UsageDescription = string.Empty
                    };
                }

                var batchNumber = item[..leftBracketIndex].Trim();
                var usageDescription = item[leftBracketIndex..].Trim('（', '）').Trim();
                return new ProductRawMaterialReference
                {
                    BatchNumber = batchNumber,
                    UsageDescription = usageDescription
                };
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.BatchNumber))
            .ToList();
    }

    private async Task<List<TraceTimelineItem>> BuildTimeline(
        RawMaterialTraceSection? rawSection,
        ProductTraceSection? productSection,
        CancellationToken cancellationToken)
    {
        var businessIds = new List<string>();
        if (rawSection is not null)
        {
            businessIds.Add(rawSection.Id.ToString());
            businessIds.AddRange(rawSection.PurchaseOrders.Select(x => x.Id.ToString()));
        }

        if (productSection is not null)
        {
            businessIds.Add(productSection.Id.ToString());
            businessIds.AddRange(productSection.SalesOrders.Select(x => x.Id.ToString()));
            businessIds.AddRange(productSection.SalesOrders.SelectMany(x => x.ConsumerOrders).Select(x => x.Id.ToString()));
        }

        var events = await dbContext.TraceEvents
            .AsNoTracking()
            .Where(x => businessIds.Contains(x.BusinessId))
            .OrderBy(x => x.LastUpdateTime)
            .ToListAsync(cancellationToken);

        return events.Select(x => new TraceTimelineItem
        {
            Stage = x.BusinessType,
            EventName = x.EventName,
            OperatorAccount = x.OperatorAccount,
            Time = x.LastUpdateTime,
            DataHash = x.DataHash,
            TxHash = x.TxHash
        }).ToList();
    }
}
