namespace PreFoodTraceabilitySystem.Api.Enums;

public enum RawMaterialStatus
{
    PendingInspection = 1,
    PendingVerification = 2,
    QualifiedInStock = 3,
    Locked = 4,
    InTransit = 5,
    Sold = 6
}
