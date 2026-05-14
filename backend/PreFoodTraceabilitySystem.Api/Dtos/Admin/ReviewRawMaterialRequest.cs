using System.ComponentModel.DataAnnotations;
using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Admin;

public class ReviewRawMaterialRequest
{
    [Required]
    public AuditStatus Status { get; set; }

    [StringLength(500)]
    public string? ReviewComment { get; set; }
}
