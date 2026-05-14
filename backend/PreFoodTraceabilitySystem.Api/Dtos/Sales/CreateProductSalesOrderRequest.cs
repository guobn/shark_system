using System.ComponentModel.DataAnnotations;

namespace PreFoodTraceabilitySystem.Api.Dtos.Sales;

public class CreateProductSalesOrderRequest
{
    [Required]
    public Guid ProducerUserId { get; set; }

    [Required]
    public Guid ProductStockId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal OrderQuantity { get; set; }

    [Required]
    public DateTime ExpectedDeliveryDate { get; set; }

    [StringLength(500)]
    public string? TransportRequirement { get; set; }
}
