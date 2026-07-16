namespace ProductCatalog.Application.DTOs.Auth;

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresOn,
    DateTime RefreshTokenExpiresOn);
