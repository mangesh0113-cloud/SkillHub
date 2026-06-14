using IdentityService.Application.Services;
using IdentityService.Infrastructure.Persistence.Context;
using IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IdentityDbContext _context;
    private readonly JwtSettings _jwtSettings;

    public RefreshTokenService(IdentityDbContext context, JwtSettings jwtSettings)
    {
        _context = context;
        _jwtSettings = jwtSettings;
    }

    public string GenerateRefreshToken()
    {
        // 32 bytes secure random token
        var bytes = new byte[32];
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    public async Task SaveRefreshTokenAsync(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);
    }

    public async Task<bool> ValidateRefreshTokenAsync(string token)
    {
        var rt = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token && r.RevokedAt == null);
        if (rt == null) return false;
        if (rt.ExpiresAt < DateTime.UtcNow) return false;
        return true;
    }

    public async Task RevokeRefreshTokenAsync(string token)
    {
        var rt = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token && r.RevokedAt == null);
        if (rt == null) return;
        rt.RevokedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}
