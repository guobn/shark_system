namespace PreFoodTraceabilitySystem.Api.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "PreFoodTraceabilitySystem";
    public string Audience { get; set; } = "PreFoodTraceabilitySystem.Client";
    public string SecretKey { get; set; } = "<JWT_SECRET>";
    public int ExpireMinutes { get; set; } = 120;
}
