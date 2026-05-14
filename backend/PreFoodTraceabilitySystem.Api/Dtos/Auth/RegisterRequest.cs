using System.ComponentModel.DataAnnotations;
using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Dtos.Auth;

public class RegisterRequest
{
    [Required]
    [StringLength(50, MinimumLength = 4)]
    public string Account { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(10)]
    public string? Gender { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(150)]
    public string? CompanyName { get; set; }

    [StringLength(50)]
    public string? SocialCreditCode { get; set; }

    [StringLength(100)]
    public string? ContactPerson { get; set; }
}
