using ProductsAPI.Domain.Entities;

namespace ProductsAPI.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    int? ValidateTokenAndGetUserId(string token);
}
