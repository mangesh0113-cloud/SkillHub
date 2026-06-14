using IdentityService.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IdentityService.Application.Interfaces;
using IdentityService.Infrastructure.Persistence.Repositories;
using IdentityService.Application.Services;
using IdentityService.Infrastructure.Services;
using Microsoft.Extensions.Options;

namespace IdentityService.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("IdentityDb")));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        // Register role repository so IRoleRepository can be resolved by DI
        services.AddScoped<IRoleRepository, RoleRepository>();

        // Password hasher
        services.AddScoped<IPasswordHasher, PasswordHasherAdapter>();

        // Application services
        services.AddScoped<RegisterUserService>();

        // Authentication
        services.AddScoped<LoginService>();

        // JWT
        var expiry = 60;
        int.TryParse(configuration["Jwt:ExpiryMinutes"], out expiry);

        var jwtSettings = new JwtSettings
        {
            Issuer = configuration["Jwt:Issuer"] ?? string.Empty,
            Audience = configuration["Jwt:Audience"] ?? string.Empty,
            SecretKey = configuration["Jwt:SecretKey"] ?? string.Empty,
            ExpiryMinutes = expiry
        };
        services.AddSingleton(jwtSettings);
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();

        return services;
    }
}
