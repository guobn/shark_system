using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class ProductSalesOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public Guid SellerUserId { get; set; }
    public string SellerAccount { get; set; } = string.Empty;
    public Guid ProducerUserId { get; set; }
    public string ProducerAccount { get; set; } = string.Empty;
    public string ProducerName { get; set; } = string.Empty;
    public Guid ProductStockId { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal OrderQuantity { get; set; }
    public DateTime ExpectedDeliveryDate { get; set; }
    public string? TransportRequirement { get; set; }
    public SalesOrderStatus Status { get; set; } = SalesOrderStatus.PendingConfirmation;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
