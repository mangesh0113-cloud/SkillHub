using IdentityService.Domain.Entities;
using System.Collections.Generic;

namespace IdentityService.Application.Services;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, IEnumerable<string> roles);
}
