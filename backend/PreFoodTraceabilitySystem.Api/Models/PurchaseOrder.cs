using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class PurchaseOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public Guid ProducerUserId { get; set; }
    public string ProducerAccount { get; set; } = string.Empty;
    public Guid SupplierUserId { get; set; }
    public string SupplierAccount { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string RawMaterialBatchNumber { get; set; } = string.Empty;
    public string RawMaterialName { get; set; } = string.Empty;
    public decimal OrderQuantity { get; set; }
    public DateTime ExpectedDeliveryDate { get; set; }
    public string? TransportRequirement { get; set; }
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.PendingConfirmation;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
