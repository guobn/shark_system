using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Logistics;

public class ShipmentRecordResponse
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string LogisticsNumber { get; set; } = string.Empty;
    public string VehicleInfo { get; set; } = string.Empty;
    public string? DriverName { get; set; }
    public string? ContactPhone { get; set; }
    public string? FactoryInspectionReport { get; set; }
    public string SupplierAccount { get; set; } = string.Empty;
    public string ProducerAccount { get; set; } = string.Empty;
    public string RawMaterialBatchNumber { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime ShippedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
}
