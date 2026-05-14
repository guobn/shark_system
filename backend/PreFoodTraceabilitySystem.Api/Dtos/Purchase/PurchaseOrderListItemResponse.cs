using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Dtos.Blockchain;

namespace PreFoodTraceabilitySystem.Api.Dtos.Purchase;

public class PurchaseOrderListItemResponse
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierAccount { get; set; } = string.Empty;
    public string RawMaterialBatchNumber { get; set; } = string.Empty;
    public string RawMaterialName { get; set; } = string.Empty;
    public string RawMaterialSpecification { get; set; } = string.Empty;
    public decimal OrderQuantity { get; set; }
    public DateTime ExpectedDeliveryDate { get; set; }
    public PurchaseOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public OnChainRecordResponse? LatestOnChainRecord { get; set; }
}
