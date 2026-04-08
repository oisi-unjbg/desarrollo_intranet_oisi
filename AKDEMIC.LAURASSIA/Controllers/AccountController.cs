// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Models.AccountViewModels;
using AKDEMIC.LAURASSIA.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Localization;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers
{

    [Authorize]
    [Route("account")]
    public class AccountController : BaseController
    {
        private readonly ISmsService _smsService;
        private readonly IUserService _userService;
        private readonly CORE.Services.IEmailSender _emailSender;
        private readonly Services.Email.IEmailSender _laurassiaEmailSender;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            ISmsService smsService,
            AkdemicContext context,
            IUserService userService,
            IActionContextAccessor accessor,
            CORE.Services.IEmailSender emailSender,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            Services.Email.IEmailSender laurassiaEmailSender,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _smsService = smsService;
            _emailSender = emailSender;
            _userService = userService;
            _signInManager = signInManager;
            _laurassiaEmailSender = laurassiaEmailSender;
        }

        [HttpGet("/login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl = null, string provider = "OpenIdConnect")
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction(nameof(HomeController.Index), "Home");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ViewBag.IsLockedOut = false;
            ViewBag.LockedOutReason = "";
            ViewData["ReturnUrl"] = returnUrl;

            var query = _context.BeginningAnnouncements.AsNoTracking();

            var beginning = await query.Where(x => x.StartDate <= DateTime.UtcNow && x.EndDate >= DateTime.UtcNow && x.AppearsIn == ConstantHelpers.ANNOUNCEMENT.APPEARS_IN.LOGIN && (x.System == 1 || x.System == 0)).Include(x => x.BeginningAnnouncementRoles).ThenInclude(y => y.Role).ToListAsync();

            var model = new LoginViewModel()
            {
                BeginningAnnouncements = beginning
            };

            return View(model);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    await _signInManager.SignOutAsync();
                }

                if (string.IsNullOrEmpty(model.Username) && string.IsNullOrEmpty(model.Password))
                {
                    return Ok(new { data = "Nombre de usuario y contraseña requerido", status = false });
                }

                if (string.IsNullOrEmpty(model.Username))
                {
                    return Ok(new { data = "Nombre de usuario requerido", status = false });
                }

                if (string.IsNullOrEmpty(model.Password))
                {
                    return Ok(new { data = "Contraseña requerido", status = false });
                }

                var user = await _userService.GetByUserWeb(model.Username);

                if (user != null)
                {
                    model.Username = user.UserName;
                }

                if (user == null)
                {
                    user = await _userManager.FindByNameAsync(model.Username);
                }

                if (user == null)
                {
                    return Ok(new { data = "Usuario y/o contraseña incorrectos", status = false });
                }

                if (user.IsLockedOut)
                {
                    return Ok(new { data = "Usuario Bloqueado", status = false, detail = user.LockedOutReason });
                }

                var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, isPersistent: false, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    if (!await _context.UserLogins.AnyAsync(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.LAURASSIA))
                    {
                        var newLogin = new UserLogin
                        {
                            FirstLogin = DateTime.UtcNow,
                            Ip = GetRequestIP(),
                            LastLogin = DateTime.UtcNow,
                            System = ConstantHelpers.SYSTEMS.LAURASSIA,
                            UserId = user.Id,
                            UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : ""
                        };

                        await _context.UserLogins.AddAsync(newLogin);
                    }
                    else
                    {
                        var currentLogin = await _context.UserLogins.Where(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.LAURASSIA).FirstOrDefaultAsync();
                        currentLogin.LastLogin = DateTime.UtcNow;
                        currentLogin.Ip = GetRequestIP();
                        currentLogin.UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "";
                    }
                    await _context.SaveChangesAsync();
                    return Ok(new { data = returnUrl, status = true });
                    //return Ok();
                }
                else
                {
                    return Ok(new { data = "Usuario y/o contraseña incorrectos", status = false });
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return Ok(new { data = "Ocurrió un problema", status = false });
            }
        }

        [HttpGet("login2fa")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginWith2fa(bool rememberMe, string returnUrl = null)
        {
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();

            if (user == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            var model = new LoginWith2faViewModel { RememberMe = rememberMe };
            ViewData["ReturnUrl"] = returnUrl;

            return View(model);
        }

        [HttpPost("login2fa")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWith2fa(LoginWith2faViewModel model, bool rememberMe, string returnUrl = null)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}

            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                throw new ApplicationException($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var authenticatorCode = model.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

            var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(authenticatorCode, rememberMe, model.RememberMachine);

            if (result.Succeeded)
            {
                return RedirectToLocal(returnUrl);
            }
            else if (result.IsLockedOut)
            {
                return RedirectToAction(nameof(Lockout));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid authenticator code.");
                return View();
            }
        }

        [HttpGet("login/recoverycode")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginWithRecoveryCode(string returnUrl = null)
        {
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            ViewData["ReturnUrl"] = returnUrl;

            return View();
        }

        [HttpPost("login/recoverycode")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWithRecoveryCode(LoginWithRecoveryCodeViewModel model, string returnUrl = null)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}

            var currentUser = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (currentUser == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            var recoveryCode = model.RecoveryCode.Replace(" ", string.Empty);

            var result = await _signInManager.TwoFactorRecoveryCodeSignInAsync(recoveryCode);

            if (result.Succeeded && !currentUser.IsLockedOut)
            {
                return RedirectToLocal(returnUrl);
            }
            else
               if (result.Succeeded && currentUser.IsLockedOut)
            {
                return RedirectToAction(nameof(Lockout), new { reason = currentUser.LockedOutReason });
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid recovery code entered.");
                return View();
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Lockout(string reason = "")
        {
            return View("Lockout", reason);
        }

        [HttpGet("register")]
        [AllowAnonymous]
        public IActionResult Register(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpGet("/logout")]
        public async Task<IActionResult> Logout()
        {
            if (_hostingEnvironment.IsDevelopment() ? false : ConstantHelpers.Authentication.SingleSignOn.Authorities.ContainsKey(CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value))
                return SignOut(CookieAuthenticationDefaults.AuthenticationScheme, "oidc");
            else
            {
                await _signInManager.SignOutAsync();
                await HttpContext.SignOutAsync();
            }
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [AllowAnonymous]
        [HttpGet("/fc-logout")]
        public async Task<IActionResult> FrontChannelLogout()
        {
            if (_signInManager.IsSignedIn(User) || User?.Identity.IsAuthenticated == true)
            {
                await _signInManager.SignOutAsync();
                await HttpContext.SignOutAsync();
            }
            return Ok();
        }

        [HttpPost("externallogin")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet("externallogincallback")]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = null, string remoteError = null)
        {
            if (remoteError != null)
            {
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();

            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var user = await _userManager.FindByIdAsync(info.ProviderKey);

            var add_result = await _userManager.AddLoginAsync(user, info);

            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            var currentUser = await _userManager.FindByIdAsync(info.ProviderKey);

            if (result.Succeeded && !currentUser.IsLockedOut)
            {
                return RedirectToLocal(returnUrl);
            }
            else if (result.Succeeded && currentUser.IsLockedOut)
            {
                return RedirectToAction(nameof(Lockout), new { reason = currentUser.LockedOutReason });
            }
            else
            {
                ViewData["ReturnUrl"] = returnUrl;
                ViewData["LoginProvider"] = info.LoginProvider;
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                return View("ExternalLogin", new ExternalLoginViewModel { Email = email });
            }
        }

        [HttpPost("externalloginconfirmation")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalLoginConfirmation(ExternalLoginViewModel model, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await _signInManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    throw new ApplicationException("Error loading external login information during confirmation.");
                }
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await _userManager.AddLoginAsync(user, info);
                    if (result.Succeeded)
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(nameof(ExternalLogin), model);
        }

        [HttpPost("/confirmar-correo")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailViewModel model)
        {
            var user = await _userService.GetByUserName(model.UserName);

            if (user.EmailConfirmed)
                return BadRequest("El correo ya ha sido confirmado.");

            //var tokenEmail = await _userManager.GenerateChangeEmailTokenAsync(user,model.Email);
            var tokenNumber = await _userManager.GenerateChangePhoneNumberTokenAsync(user, model.Email);

            return Ok();
        }

        [HttpPost("/confirmar-correo/validar-codigo")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmailCode(ConfirmEmailViewModel model)
        {
            var user = await _userService.GetByUserName(model.UserName);

            if (user.EmailConfirmed)
                return BadRequest("El correo ya ha sido confirmado.");

            var validateToken = await _userManager.VerifyChangePhoneNumberTokenAsync(user, model.Code, model.Email);

            if (!validateToken)
                return BadRequest("El código no es el correcto.");

            await _userManager.ChangePhoneNumberAsync(user, model.Email, model.Code);
            return Ok();
        }

        [HttpGet("ForgotPassword")]
        [AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [HttpPost("ForgotPassword")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPassowrdDefaultViewModel model)
        {
            if (ModelState.ContainsKey("Email"))
            {
                if (ModelState["Email"].Errors.Count == 0)
                {
                    var users = await _userService.GetAllByEmail(model.Email);

                    if (users.Count > 1)
                    {
                        if (string.IsNullOrEmpty(model.UserName))
                        {
                            foreach (var modelValue in ModelState.Values)
                            {
                                modelValue.Errors.Clear();
                            }
                            ViewBag.NeedUserName = true;
                            ModelState.AddModelError(string.Empty, "Debe ingresar un usuario");
                            //Agregar al state, que debe ingresar un usuario, mostrar el usuario input
                            // If we got this far, something failed, redisplay form
                            return View(model);
                        }

                        //Traemos el usuario por username
                        var user = users.Where(x => x.UserName == model.UserName).FirstOrDefault();

                        if (user == null)
                        {
                            // Don't reveal that the user does not exist or is not confirmed
                            return RedirectToAction(nameof(ForgotPasswordConfirmation));
                        }

                        // For more information on how to enable account confirmation and password reset please
                        // visit https://go.microsoft.com/fwlink/?LinkID=532713
                        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                        var callbackUrl = Url.Action(action: nameof(AccountController.ResetPassword), controller: "Account", values: new { userid = user.Id, code }, protocol: Request.Scheme);
                        //await _emailSender.SendEmailAsync(model.Email, "Reiniciar contraseña",
                        //     $"Por favor reinicie su contraseña en el siguiente link: <a href='{callbackUrl}'>link</a>");

                        _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.Laurassia), callbackUrl);
                    }
                    else if (users.Count == 1)
                    {
                        var user = users.FirstOrDefault();

                        if (user == null)
                        {
                            // Don't reveal that the user does not exist or is not confirmed
                            return RedirectToAction(nameof(ForgotPasswordConfirmation));
                        }

                        // For more information on how to enable account confirmation and password reset please
                        // visit https://go.microsoft.com/fwlink/?LinkID=532713
                        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                        var callbackUrl = Url.Action(action: nameof(AccountController.ResetPassword), controller: "Account", values: new { userid = user.Id, code }, protocol: Request.Scheme);
                        //await _emailSender.SendEmailAsync(model.Email, "Reiniciar contraseña",
                        //     $"Por favor reinicie su contraseña en el siguiente link: <a href='{callbackUrl}'>link</a>");

                        _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.Laurassia), callbackUrl);
                    }

                    // Don't reveal that the user does not exist or is not confirmed
                    return RedirectToAction(nameof(ForgotPasswordConfirmation));
                }
                else
                {
                    foreach (var modelValue in ModelState.Values)
                    {
                        modelValue.Errors.Clear();
                    }

                    ModelState.AddModelError(string.Empty, "Debe ingresar un correo");
                    // If we got this far, something failed, redisplay form
                    return View(model);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpGet("ForgotPasswordConfirmation")]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation() => View();

        [HttpGet("password/reset")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(string userid, bool change = false, string code = null)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userid);
            if (code == null || user == null)
            {
                throw new ApplicationException("A code must be supplied for password reset.");
            }
            var model = new ResetPasswordViewModel { Code = code, Change = change, Email = user.Email, UserId = userid };
            return View(model);
        }

        [HttpPost("password/reset")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == model.Email && x.Id == model.UserId);
            if (user == null)
            {
                SweetMessage(MessageType.Error, _sharedLocalizer["Error"], _sharedLocalizer["PasswordResetErrorAttemp"]);
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }
            AddErrors(result);
            SweetMessage(MessageType.Error, _sharedLocalizer["Error"], _sharedLocalizer["PasswordResetErrorAttemp"]);
            return View(model);
        }

        [HttpGet("password/default/reset")]
        [AllowAnonymous]
        public IActionResult ResetDefaultPassword(string userId)
        {
            var model = new ForgotPasswordViewModel
            {
                UserId = userId
            };
            return View(model);
        }

        [HttpPost("password/default/reset")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetDefaultPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid || model.UserId == null)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => (x.Email == model.Email) && model.UserId == x.Id);
                if (user == null)
                {
                    return RedirectToAction(nameof(ForgotPasswordConfirmation));
                }

                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.ResetDefaultPasswordCallbackLink(user.Id, code, Request.Scheme);
                var image = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo.png");
                await _laurassiaEmailSender.SendEmailResetDefaultPasswordAsync(image, model.Email, callbackUrl);
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }

            return View(model);
        }

        [HttpGet("password/reset/confirmation")]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [HttpGet("accessdenied")]
        public IActionResult AccessDenied() => View();

        #region Helpers

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }

        #endregion

        [HttpGet("/chat")]
        [AllowAnonymous]
        public IActionResult TestLiveChat() => View();
    }
}
