using System.ComponentModel.DataAnnotations;

namespace PreFoodTraceabilitySystem.Api.Dtos.RawMaterials;

public class AppendRawMaterialInfoRequest
{
    [Required]
    [StringLength(500)]
    public string PesticideTestReport { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string StorageCondition { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ShelfLife { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
}
