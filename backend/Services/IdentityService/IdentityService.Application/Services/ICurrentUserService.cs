using System;
using System.Collections.Generic;

namespace IdentityService.Application.Services;

public interface ICurrentUserService
{
    Guid? UserId { get; }

    string? Email { get; }

    IEnumerable<string> Roles { get; }
}
