using System.ComponentModel.DataAnnotations;

namespace PreFoodTraceabilitySystem.Api.Dtos.Logistics;

public class CreateShipmentRequest
{
    [StringLength(50)]
    public string? LogisticsNumber { get; set; }

    [Required]
    [StringLength(100)]
    public string VehicleInfo { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string DriverName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ContactPhone { get; set; } = string.Empty;

    [StringLength(500)]
    public string? FactoryInspectionReport { get; set; }
}
