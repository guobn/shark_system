using System.ComponentModel.DataAnnotations;

namespace PreFoodTraceabilitySystem.Api.Dtos.Purchase;

public class CreatePurchaseOrderRequest
{
    [Required]
    public Guid SupplierUserId { get; set; }

    [Required]
    public Guid RawMaterialBatchId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal OrderQuantity { get; set; }

    [Required]
    public DateTime ExpectedDeliveryDate { get; set; }

    [StringLength(500)]
    public string? TransportRequirement { get; set; }
}
