using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Interfaces;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
    Task<RefreshToken?> GetActiveByHashAsync(string tokenHash, CancellationToken cancellationToken);
}
