using System.ComponentModel.DataAnnotations;

namespace PreFoodTraceabilitySystem.Api.Dtos.Production;

public class CreateProductBatchRequest
{
    [Required]
    [MinLength(1)]
    public List<ProductMaterialUsageRequest> MaterialUsages { get; set; } = [];

    [Required]
    [StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ProductSpecification { get; set; } = string.Empty;

    [Required]
    public DateTime ProductionDate { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal ProductionQuantity { get; set; }
}

public class ProductMaterialUsageRequest
{
    [Required]
    public Guid SourceStockId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal UsedQuantity { get; set; }
}
