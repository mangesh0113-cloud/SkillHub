using IdentityService.Application.Dto;
using IdentityService.Application.Interfaces;
using IdentityService.Application.Services;
using IdentityService.Domain.Entities;
using System.Linq;

namespace IdentityService.Application.Services;

public class LoginService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtGenerator;
    private readonly IRefreshTokenService _refreshTokenService;

    public LoginService(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtGenerator, IRefreshTokenService refreshTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtGenerator = jwtGenerator;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null) return null;

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            return null;

        var roles = user.UserRoles?.Select(ur => ur.Role?.Name ?? string.Empty).Where(r => !string.IsNullOrEmpty(r)) ?? Enumerable.Empty<string>();

        var token = _jwtGenerator.GenerateToken(user, roles);

        // create refresh token
        var refreshToken = _refreshTokenService.GenerateRefreshToken();
        var rtEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };

        await _refreshTokenService.SaveRefreshTokenAsync(rtEntity);

        return new LoginResponse
        {
            AccessToken = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            RefreshToken = refreshToken
        };
    }

    public async Task<LoginResponse?> RefreshAsync(string refreshToken)
    {
        var rt = await _refreshTokenService.GetByTokenAsync(refreshToken);
        if (rt == null) return null;
        if (rt.ExpiresAt < DateTime.UtcNow) return null;
        if (rt.RevokedAt != null) return null;
        var user = await _userRepository.GetByIdAsync(rt.UserId);
        if (user == null) return null;

        var roles = user.UserRoles?.Select(ur => ur.Role?.Name ?? string.Empty).Where(r => !string.IsNullOrEmpty(r)) ?? Enumerable.Empty<string>();

        var token = _jwtGenerator.GenerateToken(user, roles);

        // rotate refresh token
        await _refreshTokenService.RevokeRefreshTokenAsync(refreshToken);
        var newRefresh = _refreshTokenService.GenerateRefreshToken();
        var rtEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefresh,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };
        await _refreshTokenService.SaveRefreshTokenAsync(rtEntity);

        return new LoginResponse
        {
            AccessToken = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            RefreshToken = newRefresh
        };
    }

    public async Task LogoutAsync(string refreshToken)
    {
        await _refreshTokenService.RevokeRefreshTokenAsync(refreshToken);
    }
}
