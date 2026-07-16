using ProductCatalog.Application.DTOs.Auth;

namespace ProductCatalog.Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<TokenResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
    Task RevokeAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
}
