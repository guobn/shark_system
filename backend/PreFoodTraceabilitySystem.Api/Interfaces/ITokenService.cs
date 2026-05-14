using PreFoodTraceabilitySystem.Api.Models;

namespace PreFoodTraceabilitySystem.Api.Interfaces;

public interface ITokenService
{
    string CreateToken(UserAccount user);
}
