using System.ComponentModel.DataAnnotations;

namespace PreFoodTraceabilitySystem.Api.Dtos.Production;

public class AppendProductProcessInfoRequest
{
    [Required]
    [StringLength(500)]
    public string ProcessFlow { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string EquipmentInfo { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string ProductionEnvironment { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ShelfLife { get; set; } = string.Empty;

    [Required]
    public DateTime ProcessTime { get; set; }

    [Required]
    [StringLength(100)]
    public string OperatorName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string QualityInspectionReport { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal ActualInboundQuantity { get; set; }

    [Required]
    public DateTime InboundTime { get; set; }
}
