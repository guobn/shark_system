using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Purchase;

public class PurchaseOrderDetailResponse
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string ProducerAccount { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierAccount { get; set; } = string.Empty;
    public string RawMaterialBatchNumber { get; set; } = string.Empty;
    public string RawMaterialName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal OrderQuantity { get; set; }
    public DateTime ExpectedDeliveryDate { get; set; }
    public string? TransportRequirement { get; set; }
    public PurchaseOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
