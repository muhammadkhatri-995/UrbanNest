namespace UrbanNest.API.Features.Identity;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
