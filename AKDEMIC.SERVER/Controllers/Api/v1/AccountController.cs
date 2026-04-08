using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json.Linq;
using OpenIddict.Abstractions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVER.Helpers;
using AKDEMIC.SERVER.ViewModels.Account;
using AKDEMIC.SERVER.Services;

namespace AKDEMIC.SERVER.Controllers.Api.v1
{
    //[Route("api/v1/[controller]")]
    //public class AccountController : BaseController
    //{
    //    private readonly UserManager<ApplicationUser> _userManager;
    //    private readonly SignInManager<ApplicationUser> _signInManager;
    //    private readonly RoleManager<ApplicationRole> _roleManager;
    //    private readonly IEmailSender _emailSender;
    //    private readonly ILogger _logger;

    //    public AccountController(
    //        UserManager<ApplicationUser> userManager,
    //        AkdemicContext context,
    //        SignInManager<ApplicationUser> signInManager,
    //        RoleManager<ApplicationRole> rolemanager,
    //        IEmailSender emailSender,
    //        ILogger<AccountController> logger) : base(context, rolemanager, userManager)
    //    {
    //        _userManager = userManager;
    //        _signInManager = signInManager;
    //        _roleManager = rolemanager;
    //        _emailSender = emailSender;
    //        _logger = logger;
    //    }

    //    [HttpGet("~/api/v1/userinfo"), Produces("application/json")]
    //    public async Task<IActionResult> Userinfo()
    //    {
    //        var user = await _userManager.GetUserAsync(User);
    //        if (user == null)
    //        {
    //            return BadRequest(new OpenIdConnectResponse
    //            {
    //                Error = OpenIdConnectConstants.Errors.InvalidGrant,
    //                ErrorDescription = "The user profile is no longer available."
    //            });
    //        }

    //        var claims = new JObject();

    //        // Note: the "sub" claim is a mandatory claim and must be included in the JSON response.
    //        claims[OpenIdConnectConstants.Claims.Subject] = await _userManager.GetUserIdAsync(user);

    //        if (User.HasClaim(OpenIdConnectConstants.Claims.Scope, OpenIdConnectConstants.Scopes.Email))
    //        {
    //            claims[OpenIdConnectConstants.Claims.Email] = await _userManager.GetEmailAsync(user);
    //            claims[OpenIdConnectConstants.Claims.EmailVerified] = await _userManager.IsEmailConfirmedAsync(user);
    //        }

    //        if (User.HasClaim(OpenIdConnectConstants.Claims.Scope, OpenIdConnectConstants.Scopes.Phone))
    //        {
    //            claims[OpenIdConnectConstants.Claims.PhoneNumber] = await _userManager.GetPhoneNumberAsync(user);
    //            claims[OpenIdConnectConstants.Claims.PhoneNumberVerified] = await _userManager.IsPhoneNumberConfirmedAsync(user);
    //        }

    //        if (User.HasClaim(OpenIdConnectConstants.Claims.Scope, OpenIddictConstants.Scopes.Roles))
    //        {
    //            claims[OpenIddictConstants.Claims.Roles] = JArray.FromObject(await _userManager.GetRolesAsync(user));
    //        }

    //        // Note: the complete list of standard claims supported by the OpenID Connect specification
    //        // can be found here: http://openid.net/specs/openid-connect-core-1_0.html#StandardClaims

    //        return Json(claims);
    //    }

    //    [Route("~/api/v1/account/")]
    //    [HttpGet]
    //    public async Task<IActionResult> GetCurrentUser()
    //    {
    //        var user = await _userManager.GetUserAsync(User);
    //        var roles = await _userManager.GetRolesAsync(user);
    //        var model = new
    //        {
    //            Username = user.UserName,
    //            user.Id,
    //            Password = "hidden",
    //            user.EmailConfirmed,
    //            Roles = roles,
    //        };
    //        return new ObjectResult(new { Result = model });
    //    }

    //    [Route("~/api/v1/account/reset-password")]
    //    [AllowAnonymous]
    //    [HttpPost]
    //    [HandlerException]
    //    public async Task<IActionResult> ResetPasswordApi([FromBody] ResetEmailViewModel email)
    //    {
    //        if (!ModelState.IsValid) return BadRequest(ModelState);
    //        if (email.Email == null)
    //        {
    //            return new BadRequestObjectResult(new { Result = "Email cannot be null" });
    //        }
    //        var user = await _userManager.FindByNameAsync(email.Email);
    //        if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
    //        {
    //            // Don't reveal that the user does not exist or is not confirmed
    //            return new OkObjectResult(new { Result = "Password reset email sent" });
    //        }

    //        // Send an email with this link
    //        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
    //        var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code },
    //            protocol: HttpContext.Request.Scheme);
    //        await
    //            _emailSender.SendEmailAsync(email.Email, "Reset Password",
    //                $"Please reset your password by clicking here: <a href='{callbackUrl}'>link</a>");


    //        return new OkObjectResult(new { Result = "Password reset email sent" });
    //    }

    //    //[Authorize(Roles = ConstantHelpers.ROLE_ALL)]
    //    [Route("~/api/v1/account/logout")]
    //    [HttpGet]
    //    public async Task<IActionResult> RevokeToken()
    //    {
    //        var user = await _userManager.GetUserAsync(User);
    //        await _userManager.UpdateSecurityStampAsync(user);
    //        return Ok();
    //    }

    //    //// PUT api/v1/users/id
    //    //[Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
    //    //[Route("~/api/v1/newuser/")]
    //    //[HttpPut]
    //    //public async Task<IActionResult> PutUser([FromBody] AddUserViewModel _user)
    //    //{
    //    //    if (!ModelState.IsValid) return BadRequest(ModelState);

    //    //    var role = await _roleManager.FindByNameAsync(_user.Role);

    //    //    if (role == null || _user.Role == ConstantHelpers.ROLES.SUPERADMIN) return BadRequest();
            
    //    //    var user = new ApplicationUser
    //    //    {
    //    //        UserName = _user.Email,
    //    //        Email = _user.Email
    //    //    };

    //    //    if(!String.IsNullOrEmpty(_user.Id))
    //    //    {
    //    //        user.Id = _user.Id;
    //    //    }
            
    //    //    var result = await _userManager.CreateAsync(user, _user.Password);

    //    //    if (result.Succeeded)
    //    //    {
    //    //        await _userManager.AddToRoleAsync(user, ConstantHelpers.ROLES.STUDENTS);
    //    //    }
    //    //    else
    //    //    {
    //    //        await _userManager.DeleteAsync(user);
    //    //        return BadRequest();
    //    //    }

    //    //    return Ok(user);
    //    //}

    //    ////[Authorize(Roles = ConstantHelpers.ROLE_ALL)]
    //    //[Route("~/api/v1/account/roles")]
    //    //[HttpGet]
    //    //public async Task<IActionResult> GetRoles()
    //    //{
    //    //    var user = await _userManager.GetUserAsync(User);

    //    //    if (user == null) return new NotFoundResult();

    //    //    var result = await _userManager.GetRolesAsync(user);

    //    //    var roles = new GetRolesViewModel { Roles = result };

    //    //    return new ObjectResult(new { Result = result });
    //    //}
    //}
}
