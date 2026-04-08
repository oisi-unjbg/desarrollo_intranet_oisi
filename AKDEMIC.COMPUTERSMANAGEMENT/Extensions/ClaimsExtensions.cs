using System;
using System.Linq;
using System.Security.Claims;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Extensions
{
    public static class ClaimsExtensions
    {
        public static bool HasPermission(this ClaimsPrincipal principal, PermissionHelpers.Permission role)
        {
            var _claim = principal.Claims.FirstOrDefault(x => x.Type == "AkdemicPermissions");

            var roleLabel = Enum.GetName(typeof(PermissionHelpers.Permission), role);

            var _roles = _claim.ToString().Split(',');

            foreach (var _r in _roles)
                if (_r == roleLabel)
                    return true;

            return false;
        }

        public static bool HasPermission(this ClaimsPrincipal principal, PermissionHelpers.Permission[] roles)
        {

            var _claim = principal.Claims.FirstOrDefault(x => x.Type == "AkdemicPermissions");

            var _roles = _claim.ToString().Split(',');

            foreach (var r in roles)
            {
                var roleLabel = Enum.GetName(typeof(PermissionHelpers.Permission), r);

                foreach (var _r in _roles)
                    if (_r == roleLabel)
                        return true;
            }

            return false;
        }
    }
}
