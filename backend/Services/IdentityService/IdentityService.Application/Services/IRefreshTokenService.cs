namespace IdentityService.Application.Services;

using IdentityService.Domain.Entities;

public interface IRefreshTokenService
{
    string GenerateRefreshToken();

    Task SaveRefreshTokenAsync(RefreshToken token);

    Task<RefreshToken?> GetByTokenAsync(string token);

    Task<bool> ValidateRefreshTokenAsync(string token);

    Task RevokeRefreshTokenAsync(string token);
}
