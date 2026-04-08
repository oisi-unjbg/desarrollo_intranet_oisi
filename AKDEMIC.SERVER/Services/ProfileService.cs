using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using IdentityModel;
using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AKDEMIC.SERVER.Services
{
    public class ProfileService : IProfileService
    {
        protected UserManager<ApplicationUser> _userManager;
        protected AkdemicContext _context;

        public ProfileService(UserManager<ApplicationUser> userManager, AkdemicContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task GetProfileDataAsync(ProfileDataRequestContext context)
        {
            //>Processing
            var user = await _userManager.GetUserAsync(context.Subject);
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, $"{user.UserName}"),
                new Claim(ClaimTypes.UserData, $"{user.FullName}"),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim("PictureUrl", user.Picture ?? ""),
            };

            claims.AddRange(roles.Select(role => new Claim(JwtClaimTypes.Role, role)));

            if (roles.Count > 0)
            {
                var rolePriotiry = await _context.UserRoles
                    .Where(x => x.UserId == user.Id)
                    .OrderByDescending(x => x.Role.Priority)
                    .Select(x => x.Role.Name).FirstOrDefaultAsync();

                claims.Add(new Claim("RolePriorityName", rolePriotiry));
                claims.Add(new Claim("AkdemicPermissions", string.Join(",", roles)));
            }
            else
            {
                claims.Add(new Claim("RolePriorityName", ""));
            }

            if (roles != null && roles.Any(x => x == ConstantHelpers.ROLES.DEPENDENCY))
            {
                var userDependencies = await _context.UserDependencies
                   .Where(x => x.UserId == user.Id && !x.Dependency.DeletedAt.HasValue)
                   .OrderByDescending(x => x.Dependency.CreatedAt)
                   .Select(x => new
                   {
                       dependencyId = x.Dependency.Id,
                       dependencyName = x.Dependency.Name
                   }).ToListAsync();

                if (userDependencies.Any())
                {
                    var dependencyId = await _context.UserClaims.Where(x => x.UserId == user.Id && x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).FirstOrDefaultAsync();
                    var dependencyName = await _context.UserClaims.Where(x => x.UserId == user.Id && x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME).FirstOrDefaultAsync();

                    if (dependencyId != null && !userDependencies.Any(y => y.dependencyId.ToString() == dependencyId.ClaimValue))
                    {
                        _context.UserClaims.Remove(dependencyId);
                        if (dependencyName != null) _context.UserClaims.Remove(dependencyName);

                        dependencyId = null;
                        dependencyName = null;
                    }

                    if (dependencyId == null)
                        await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID, $"{userDependencies.Select(y => y.dependencyId).FirstOrDefault()}"));

                    if (dependencyName == null)
                        await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME, $"{userDependencies.Select(y => y.dependencyName).FirstOrDefault()}"));

                }
            }

            context.IssuedClaims.AddRange(claims);
        }

        public async Task IsActiveAsync(IsActiveContext context)
        {
            //>Processing
            var user = await _userManager.GetUserAsync(context.Subject);

            context.IsActive = (user != null) && user.IsActive;
        }
    }
}
