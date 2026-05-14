using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Trace;

public class TraceQueryResponse
{
    public string QueryBatchNumber { get; set; } = string.Empty;
    public RawMaterialTraceSection? RawMaterial { get; set; }
    public ProductTraceSection? Product { get; set; }
    public List<TraceTimelineItem> Timeline { get; set; } = [];
}

public class RawMaterialTraceSection
{
    public Guid Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string SupplierAccount { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Variety { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string OriginPlace { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal InboundQuantity { get; set; }
    public decimal OutboundQuantity { get; set; }
    public RawMaterialStatus Status { get; set; }
    public string? PesticideTestReport { get; set; }
    public string? StorageCondition { get; set; }
    public string? ShelfLife { get; set; }
    public string? Description { get; set; }
    public string? DataHash { get; set; }
    public string? TxHash { get; set; }
    public List<PurchaseTraceItem> PurchaseOrders { get; set; } = [];
}

public class PurchaseTraceItem
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string ProducerAccount { get; set; } = string.Empty;
    public decimal OrderQuantity { get; set; }
    public PurchaseOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public ShipmentTraceItem? Shipment { get; set; }
}

public class ShipmentTraceItem
{
    public string LogisticsNumber { get; set; } = string.Empty;
    public string VehicleInfo { get; set; } = string.Empty;
    public string? DriverName { get; set; }
    public string? ContactPhone { get; set; }
    public string? FactoryInspectionReport { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime ShippedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
}

public class ProductTraceSection
{
    public Guid Id { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProducerAccount { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductSpecification { get; set; } = string.Empty;
    public DateTime ProductionDate { get; set; }
    public ProductStatus Status { get; set; }
    public decimal ProductionQuantity { get; set; }
    public string SourceRawMaterialBatchNumber { get; set; } = string.Empty;
    public List<ProductRawMaterialReference> RawMaterials { get; set; } = [];
    public string? ProcessFlow { get; set; }
    public string? EquipmentInfo { get; set; }
    public string? ProductionEnvironment { get; set; }
    public string? ShelfLife { get; set; }
    public DateTime? ProcessTime { get; set; }
    public string? OperatorName { get; set; }
    public string? QualityInspectionReport { get; set; }
    public decimal? ActualInboundQuantity { get; set; }
    public DateTime? InboundTime { get; set; }
    public string? DataHash { get; set; }
    public string? TxHash { get; set; }
    public List<SalesTraceItem> SalesOrders { get; set; } = [];
}

public class ProductRawMaterialReference
{
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UsageDescription { get; set; } = string.Empty;
}

public class SalesTraceItem
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string SellerAccount { get; set; } = string.Empty;
    public decimal OrderQuantity { get; set; }
    public SalesOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public ShipmentTraceItem? Shipment { get; set; }
    public List<ConsumerTraceItem> ConsumerOrders { get; set; } = [];
}

public class ConsumerTraceItem
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string ConsumerAccount { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ConsumerOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public ShipmentTraceItem? Shipment { get; set; }
}

public class TraceTimelineItem
{
    public string Stage { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string? OperatorAccount { get; set; }
    public DateTime Time { get; set; }
    public string? DataHash { get; set; }
    public string? TxHash { get; set; }
}
