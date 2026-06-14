using System;
using System.Collections.Generic;

namespace IdentityService.Domain.Entities;

using IdentityService.Domain.Common;

public class Permission : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; }
        = new List<RolePermission>();
}
