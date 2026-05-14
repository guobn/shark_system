using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Consumer;

public class ConsumerOrderListItemResponse
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string SellerAccount { get; set; } = string.Empty;
    public string ConsumerAccount { get; set; } = string.Empty;
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ConsumerOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? LogisticsNumber { get; set; }
    public string? VehicleInfo { get; set; }
    public string? DriverName { get; set; }
    public string? ContactPhone { get; set; }
    public string? FactoryInspectionReport { get; set; }
    public ShipmentStatus? ShipmentStatus { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
}
