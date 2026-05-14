namespace PreFoodTraceabilitySystem.Api.Enums;

public enum ProductStatus
{
    PendingProduction = 1,
    InProduction = 2,
    PendingVerification = 3,
    QualifiedInbound = 4,
    VerificationFailed = 5,
    Locked = 6,
    InTransit = 7,
    Sold = 8
}
