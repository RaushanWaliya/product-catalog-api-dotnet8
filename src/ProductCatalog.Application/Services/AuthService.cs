using Microsoft.Extensions.Configuration;
using ProductCatalog.Application.DTOs.Auth;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly ITokenService _tokens;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        IConfiguration configuration,
        ITokenService tokens,
        IRefreshTokenRepository refreshTokens,
        IUnitOfWork unitOfWork)
    {
        _configuration = configuration;
        _tokens = tokens;
        _refreshTokens = refreshTokens;
        _unitOfWork = unitOfWork;
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var users = _configuration.GetSection("DemoUsers").Get<List<DemoUser>>() ?? new();
        var user = users.SingleOrDefault(x =>
            string.Equals(x.UserName, request.UserName, StringComparison.OrdinalIgnoreCase) &&
            x.Password == request.Password);

        if (user is null)
        {
            throw new UnauthorizedDomainException("Invalid user name or password.");
        }

        return await IssueTokenPairAsync(user.UserName, user.Roles, cancellationToken);
    }

    public async Task<TokenResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var currentHash = _tokens.HashRefreshToken(request.RefreshToken);
        var storedToken = await _refreshTokens.GetActiveByHashAsync(currentHash, cancellationToken)
            ?? throw new UnauthorizedDomainException("Invalid refresh token.");

        var users = _configuration.GetSection("DemoUsers").Get<List<DemoUser>>() ?? new();
        var user = users.SingleOrDefault(x => string.Equals(x.UserName, storedToken.UserName, StringComparison.OrdinalIgnoreCase))
            ?? throw new UnauthorizedDomainException("Refresh token user is no longer allowed.");

        var response = await IssueTokenPairAsync(user.UserName, user.Roles, cancellationToken);
        storedToken.RevokedOn = DateTime.UtcNow;
        storedToken.ReplacedByTokenHash = _tokens.HashRefreshToken(response.RefreshToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task RevokeAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var storedToken = await _refreshTokens.GetActiveByHashAsync(_tokens.HashRefreshToken(request.RefreshToken), cancellationToken)
            ?? throw new UnauthorizedDomainException("Invalid refresh token.");

        storedToken.RevokedOn = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<TokenResponse> IssueTokenPairAsync(string userName, IReadOnlyCollection<string> roles, CancellationToken cancellationToken)
    {
        var accessToken = _tokens.CreateAccessToken(userName, roles);
        var refreshToken = _tokens.CreateRefreshToken();

        await _refreshTokens.AddAsync(new RefreshToken
        {
            UserName = userName,
            TokenHash = refreshToken.Hash,
            CreatedOn = DateTime.UtcNow,
            ExpiresOn = refreshToken.ExpiresOn
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TokenResponse(accessToken.Token, refreshToken.Token, accessToken.ExpiresOn, refreshToken.ExpiresOn);
    }

    private sealed record DemoUser(string UserName, string Password, string[] Roles);
}
