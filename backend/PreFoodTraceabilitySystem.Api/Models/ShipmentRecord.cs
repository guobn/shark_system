using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class ShipmentRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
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
    public ShipmentStatus Status { get; set; } = ShipmentStatus.PendingShipment;
    public DateTime ShippedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReceivedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
