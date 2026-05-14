using System.ComponentModel.DataAnnotations;

namespace PreFoodTraceabilitySystem.Api.Dtos.Consumer;

public class CreateConsumerOrderRequest
{
    [Required]
    public Guid SellerUserId { get; set; }

    [Required]
    public Guid SellerProductStockId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Quantity { get; set; }
}
