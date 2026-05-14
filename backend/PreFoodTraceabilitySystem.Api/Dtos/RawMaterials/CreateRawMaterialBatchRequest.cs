using System.ComponentModel.DataAnnotations;
using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.RawMaterials;

public class CreateRawMaterialBatchRequest
{
    [Required]
    [Display(Name = "原料名称")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "品种")]
    [StringLength(100)]
    public string Variety { get; set; } = string.Empty;

    [Required]
    [Display(Name = "类别")]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    [Required]
    [Display(Name = "原料状态")]
    public RawMaterialStatus Status { get; set; } = RawMaterialStatus.PendingInspection;

    [Required]
    [Display(Name = "产地")]
    [StringLength(100)]
    public string OriginPlace { get; set; } = string.Empty;

    [Required]
    [Display(Name = "采收日期")]
    public DateTime HarvestDate { get; set; }

    [Required]
    [Display(Name = "入库日期")]
    public DateTime InboundDate { get; set; }

    [Display(Name = "入库数量")]
    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal InboundQuantity { get; set; }

    [Required]
    [Display(Name = "规格")]
    [StringLength(100)]
    public string Specification { get; set; } = string.Empty;
}
