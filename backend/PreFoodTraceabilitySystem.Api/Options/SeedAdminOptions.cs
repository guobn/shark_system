namespace PreFoodTraceabilitySystem.Api.Options;

public class SeedAdminOptions
{
    public const string SectionName = "SeedAdmin";

    public string Account { get; set; } = "admin";
    public string Password { get; set; } = "Admin@123456";
    public string DisplayName { get; set; } = "系统管理员";
    public string Email { get; set; } = "admin@traceability.local";
}
