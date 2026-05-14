using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Models;

public class ConsumerOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public Guid ConsumerUserId { get; set; }
    public string ConsumerAccount { get; set; } = string.Empty;
    public Guid SellerUserId { get; set; }
    public string SellerAccount { get; set; } = string.Empty;
    public Guid SellerProductStockId { get; set; }
    public string ProductionBatchNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public ConsumerOrderStatus Status { get; set; } = ConsumerOrderStatus.PendingPayment;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
