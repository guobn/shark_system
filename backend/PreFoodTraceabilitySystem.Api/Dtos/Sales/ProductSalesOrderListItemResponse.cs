using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Sales;

public class ProductSalesOrderListItemResponse
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string SellerAccount { get; set; } = string.Empty;
    public string ProducerName { get; set; } = string.Empty;
    public string ProducerAccount { get; set; } = string.Empty;
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal OrderQuantity { get; set; }
    public DateTime ExpectedDeliveryDate { get; set; }
    public string? TransportRequirement { get; set; }
    public SalesOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
