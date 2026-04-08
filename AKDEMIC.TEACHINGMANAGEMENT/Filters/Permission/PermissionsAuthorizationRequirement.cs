using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Filters.Permission
{
    public class PermissionsAuthorizationRequirement : IAuthorizationRequirement
    {
        public IEnumerable<PermissionHelpers.Permission> RequiredPermissions { get; }

        public PermissionsAuthorizationRequirement(IEnumerable<PermissionHelpers.Permission> requiredPermissions)
        {
            RequiredPermissions = requiredPermissions;
        }
    }
}