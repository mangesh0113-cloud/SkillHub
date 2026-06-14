using IdentityService.Domain.Common;
using IdentityService.Domain.Entities;
using IdentityService.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Persistence.Seed;

public static class RoleSeeder
{
    public static async Task SeedAsync(
        IdentityDbContext context)
    {
        if (await context.Roles.AnyAsync())
        {
            return;
        }

        var roles = new List<Role>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = RoleConstants.Student,
                Description = "Student Role"
            },

            new()
            {
                Id = Guid.NewGuid(),
                Name = RoleConstants.Instructor,
                Description = "Instructor Role"
            },

            new()
            {
                Id = Guid.NewGuid(),
                Name = RoleConstants.Admin,
                Description = "Administrator Role"
            }
        };

        await context.Roles.AddRangeAsync(roles);

        await context.SaveChangesAsync();
    }
}
