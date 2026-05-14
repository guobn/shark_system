using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Logistics;

public class LogisticsShipmentDetailResponse
{
    public Guid Id { get; set; }
    public string StageType { get; set; } = string.Empty;
    public string StageName { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public string LogisticsNumber { get; set; } = string.Empty;
    public string ItemTypeLabel { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? TransportRequirement { get; set; }
    public string VehicleInfo { get; set; } = string.Empty;
    public string? DriverName { get; set; }
    public string? ContactPhone { get; set; }
    public string? FactoryInspectionReport { get; set; }
    public string FromAccount { get; set; } = string.Empty;
    public string ToAccount { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; }
    public DateTime ShippedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
}
