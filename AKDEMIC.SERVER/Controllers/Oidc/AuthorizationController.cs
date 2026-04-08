using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication;
using OpenIddict.EntityFrameworkCore.Models;
using OpenIddict.Core;
using OpenIddict.Abstractions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVER.ViewModels.Authorization;
//using AKDEMIC.ENTITIES.Models.OpenId;
using AKDEMIC.SERVER.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.SERVER.Controllers.Oidc.Controllers
{
    //public class AuthorizationController : Controller
    //{
    //    private readonly OpenIddictApplicationManager<OpenIddictApplication> _applicationManager;
    //    private readonly IOptions<IdentityOptions> _identityOptions;
    //    private readonly SignInManager<ApplicationUser> _signInManager;
    //    private readonly UserManager<ApplicationUser> _userManager;
    //    protected readonly AkdemicContext _context;

    //    public AuthorizationController(
    //       OpenIddictApplicationManager<OpenIddictApplication> applicationManager,
    //       IOptions<IdentityOptions> identityOptions,
    //       SignInManager<ApplicationUser> signInManager,
    //       AkdemicContext context,
    //       UserManager<ApplicationUser> userManager)
    //    {
    //        _applicationManager = applicationManager;
    //        _identityOptions = identityOptions;
    //        _signInManager = signInManager;
    //        _userManager = userManager;
    //        _context = context;
    //    }

    //    #region Authorization code, implicit and implicit flows

    //    [ApiExplorerSettings(IgnoreApi = true)]
    //    [HttpGet("~/connect/authorize")]
    //    public async Task<IActionResult> Authorize(OpenIdConnectRequest request)
    //    {
    //        try
    //        {
    //            var application = await _applicationManager.FindByClientIdAsync(request.ClientId, HttpContext.RequestAborted);

    //            if (!User.Identity.IsAuthenticated)
    //            {
    //                CookieOptions option = new CookieOptions();
    //                option.Expires = DateTime.Now.AddYears(100);

    //                Response.Cookies.Append("Application", application.DisplayName, option);

    //                var returnUrl = Url.Action(nameof(Authorize), new { request_id = request.RequestId, client_id = request.ClientId });

    //                return RedirectToAction(nameof(AccountController.Login), "Account", new { returnUrl, system = application.DisplayName });
    //            }

    //            if (application == null)
    //            {
    //                return View("Error", new ViewModels.Shared.ErrorViewModel
    //                {
    //                    Error = OpenIdConnectConstants.Errors.InvalidClient,
    //                    ErrorDescription = "Details concerning the calling client application cannot be found in the database"
    //                });
    //            }

    //            var applicationDetail = _context.Applications.FirstOrDefault(x => x.Id == application.Id);

    //            var user = await _userManager.GetUserAsync(User);
    //            if (user == null)
    //            {
    //                return View("Error", new ViewModels.Shared.ErrorViewModel
    //                {
    //                    Error = OpenIdConnectConstants.Errors.ServerError,
    //                    ErrorDescription = "An internal error has occurred"
    //                });
    //            }

    //            var authorize = _context.ApplicationUserAuthorized.FirstOrDefault(x => x.UserId == user.Id && x.Id == application.Id);

    //            if (authorize == null)
    //            {
    //                var _authorize = new ApplicationUserAuthorized()
    //                {
    //                    Id = application.Id,
    //                    UserId = user.Id,
    //                    Scopes = request.Scope,
    //                    Enabled = true,
    //                    Created = DateTime.Now
    //                };

    //                await _context.ApplicationUserAuthorized.AddAsync(_authorize);
    //                await _context.SaveChangesAsync();
    //            }

    //            var ticket = await CreateTicketAsync(request, user);

    //            return SignIn(ticket.Principal, ticket.Properties, ticket.AuthenticationScheme);
    //        }
    //        catch (Exception ex)
    //        {
    //            TempData["ErrorMessage"] = ex.Message;
    //            TempData["ErrorInnerExceptionMessage"] = ex.InnerException?.Message;
    //            TempData["ErrorStackTrace"] = ex.StackTrace;
    //            return RedirectToAction(nameof(AccountController.Login), "Account");
    //        }
    //    }

    //    [ApiExplorerSettings(IgnoreApi = true)]
    //    [Authorize, FormValueRequired("submit.Accept")]
    //    [HttpPost("~/connect/authorize"), ValidateAntiForgeryToken]
    //    public async Task<IActionResult> Accept(OpenIdConnectRequest request)
    //    {
    //        // Retrieve the profile of the logged in user.
    //        var user = await _userManager.GetUserAsync(User);
    //        if (user == null)
    //        {
    //            return View("Error", new ViewModels.Shared.ErrorViewModel
    //            {
    //                Error = OpenIdConnectConstants.Errors.ServerError,
    //                ErrorDescription = "An internal error has occurred"
    //            });
    //        }

    //        // Create a new authentication ticket.
    //        var ticket = await CreateTicketAsync(request, user);

    //        var application = await _applicationManager.FindByClientIdAsync(request.ClientId, HttpContext.RequestAborted);

    //        if (application == null)
    //        {
    //            return View("Error", new ViewModels.Shared.ErrorViewModel
    //            {
    //                Error = OpenIdConnectConstants.Errors.InvalidClient,
    //                ErrorDescription = "Details concerning the calling client application cannot be found in the database"
    //            });
    //        }

    //        var authorize = new ApplicationUserAuthorized()
    //        {
    //            Id = application.Id,
    //            UserId = user.Id,
    //            Scopes = request.Scope,
    //            Enabled = true,
    //            Created = DateTime.Now
    //        };

    //        await _context.ApplicationUserAuthorized.AddAsync(authorize);
    //        await _context.SaveChangesAsync();

    //        // Returning a SignInResult will ask OpenIddict to issue the appropriate access/identity tokens.
    //        return SignIn(ticket.Principal, ticket.Properties, ticket.AuthenticationScheme);
    //    }

    //    [ApiExplorerSettings(IgnoreApi = true)]
    //    [Authorize, FormValueRequired("submit.Deny")]
    //    [HttpPost("~/connect/authorize"), ValidateAntiForgeryToken]
    //    public IActionResult Deny()
    //    {
    //        // Notify OpenIddict that the authorization grant has been denied by the resource owner
    //        // to redirect the user agent to the client application using the appropriate response_mode.
    //        return Forbid(OpenIdConnectServerDefaults.AuthenticationScheme);
    //    }

    //    [ApiExplorerSettings(IgnoreApi = true)]
    //    [HttpGet("~/connect/logout")]
    //    public IActionResult Logout(OpenIdConnectRequest request)
    //    {
    //        return View(new LogoutViewModel
    //        {
    //            RequestId = request.RequestId,
    //        });
    //    }

    //    [ApiExplorerSettings(IgnoreApi = true)]
    //    [HttpPost("~/connect/logout"), ValidateAntiForgeryToken]
    //    public async Task<IActionResult> Logout()
    //    {
    //        await _signInManager.SignOutAsync();

    //        return SignOut(OpenIdConnectServerDefaults.AuthenticationScheme);
    //    }
    //    #endregion

    //    #region Password, authorization code and refresh token flows

    //    [HttpPost("~/connect/token"), Produces("application/json")]
    //    public async Task<IActionResult> Exchange(OpenIdConnectRequest request)
    //    {
    //        if (request.IsPasswordGrantType())
    //        {
    //            var user = await _userManager.FindByNameAsync(request.Username);
    //            if (user == null)
    //            {
    //                return BadRequest(new OpenIdConnectResponse
    //                {
    //                    Error = OpenIdConnectConstants.Errors.InvalidGrant,
    //                    ErrorDescription = "The username/password couple is invalid."
    //                });
    //            }

    //            // Ensure the user is allowed to sign in.
    //            if (!await _signInManager.CanSignInAsync(user))
    //            {
    //                return BadRequest(new OpenIdConnectResponse
    //                {
    //                    Error = OpenIdConnectConstants.Errors.InvalidGrant,
    //                    ErrorDescription = "The specified user is not allowed to sign in."
    //                });
    //            }

    //            // Validate the username/password parameters and ensure the account is not locked out.
    //            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
    //            if (!result.Succeeded)
    //            {
    //                return BadRequest(new OpenIdConnectResponse
    //                {
    //                    Error = OpenIdConnectConstants.Errors.InvalidGrant,
    //                    ErrorDescription = "The username/password couple is invalid."
    //                });
    //            }

    //            // Create a new authentication ticket.
    //            var ticket = await CreateTicketAsync(request, user);

    //            return SignIn(ticket.Principal, ticket.Properties, ticket.AuthenticationScheme);
    //        }

    //        else if (request.IsAuthorizationCodeGrantType() || request.IsRefreshTokenGrantType())
    //        {
    //            // Retrieve the claims principal stored in the authorization code/refresh token.
    //            var info = await HttpContext.AuthenticateAsync(OpenIdConnectServerDefaults.AuthenticationScheme);

    //            var user = await _userManager.GetUserAsync(info.Principal);
    //            if (user == null)
    //            {
    //                return BadRequest(new OpenIdConnectResponse
    //                {
    //                    Error = OpenIdConnectConstants.Errors.InvalidGrant,
    //                    ErrorDescription = "The token is no longer valid."
    //                });
    //            }

    //            // Ensure the user is still allowed to sign in.
    //            if (!await _signInManager.CanSignInAsync(user))
    //            {
    //                return BadRequest(new OpenIdConnectResponse
    //                {
    //                    Error = OpenIdConnectConstants.Errors.InvalidGrant,
    //                    ErrorDescription = "The user is no longer allowed to sign in."
    //                });
    //            }

    //            // Create a new authentication ticket, but reuse the properties stored in the
    //            // authorization code/refresh token, including the scopes originally granted.
    //            var ticket = await CreateTicketAsync(request, user, info.Properties);

    //            return SignIn(ticket.Principal, ticket.Properties, ticket.AuthenticationScheme);
    //        }

    //        return BadRequest(new OpenIdConnectResponse
    //        {
    //            Error = OpenIdConnectConstants.Errors.UnsupportedGrantType,
    //            ErrorDescription = "The specified grant type is not supported."
    //        });
    //    }
    //    #endregion

    //    private async Task<AuthenticationTicket> CreateTicketAsync(
    //        OpenIdConnectRequest request, ApplicationUser user,
    //        AuthenticationProperties properties = null)
    //    {
    //        // Create a new ClaimsPrincipal containing the claims that
    //        // will be used to create an id_token, a token or a code.
    //        var principal = await _signInManager.CreateUserPrincipalAsync(user);

    //        // Create a new authentication ticket holding the user identity.
    //        var ticket = new AuthenticationTicket(principal, properties,
    //            OpenIdConnectServerDefaults.AuthenticationScheme);

    //        if (!request.IsAuthorizationCodeGrantType() && !request.IsRefreshTokenGrantType())
    //        {
    //            // Set the list of scopes granted to the client application.
    //            // Note: the offline_access scope must be granted
    //            // to allow OpenIddict to return a refresh token.
    //            ticket.SetScopes(new[]
    //            {
    //                OpenIdConnectConstants.Scopes.OpenId,
    //                OpenIdConnectConstants.Scopes.Email,
    //                OpenIdConnectConstants.Scopes.Profile,
    //                OpenIdConnectConstants.Scopes.OfflineAccess,
    //                OpenIddictConstants.Scopes.Roles
    //            }.Intersect(request.GetScopes()));
    //        }

    //        ticket.SetResources("resource_server");

    //        // Note: by default, claims are NOT automatically included in the access and identity tokens.
    //        // To allow OpenIddict to serialize them, you must attach them a destination, that specifies
    //        // whether they should be included in access tokens, in identity tokens or in both.

    //        foreach (var claim in ticket.Principal.Claims)
    //        {
    //            // Never include the security stamp in the access and identity tokens, as it's a secret value.
    //            if (claim.Type == _identityOptions.Value.ClaimsIdentity.SecurityStampClaimType)
    //            {
    //                continue;
    //            }

    //            var destinations = new List<string>
    //            {
    //                OpenIdConnectConstants.Destinations.AccessToken
    //            };

    //            // Only add the iterated claim to the id_token if the corresponding scope was granted to the client application.
    //            // The other claims will only be added to the access_token, which is encrypted when using the default format.
    //            if ((claim.Type == OpenIdConnectConstants.Claims.Name && ticket.HasScope(OpenIdConnectConstants.Scopes.Profile)) ||
    //                (claim.Type == OpenIdConnectConstants.Claims.Email && ticket.HasScope(OpenIdConnectConstants.Scopes.Email)) ||
    //                (claim.Type == OpenIdConnectConstants.Claims.Role && ticket.HasScope(OpenIddictConstants.Claims.Roles)))
    //            {
    //                destinations.Add(OpenIdConnectConstants.Destinations.IdentityToken);
    //            }

    //            claim.SetDestinations(destinations);
    //        }

    //        return ticket;
    //    }
    //}
}
