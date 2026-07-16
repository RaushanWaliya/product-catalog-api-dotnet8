using System.Security.Claims;

namespace ProductCatalog.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresOn) CreateAccessToken(string userName, IReadOnlyCollection<string> roles);
    (string Token, string Hash, DateTime ExpiresOn) CreateRefreshToken();
    string HashRefreshToken(string refreshToken);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string accessToken);
}
