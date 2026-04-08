using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace AKDEMIC.TEACHINGMANAGEMENT.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly AkdemicContext _context;
        private readonly IEmailSender _emailSender;
        private readonly IUserService _userService;
        private readonly ISmsService _smsService;
        private readonly ILogger _logger;
        private readonly IBeginningAnnouncementService _beginningAnnouncementService;
        private readonly IActionContextAccessor _accessor;
        protected Task<ApplicationUser> GetCurrentUserAsync() => _userManager.GetUserAsync(HttpContext.User);

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            AkdemicContext context,
            RoleManager<ApplicationRole> roleManager,
            IEmailSender emailSender,
            IUserService userService,
            ISmsService smsService,
            IActionContextAccessor accessor,
            IBeginningAnnouncementService beginningAnnouncementService,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _context = context;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = logger;
            _userService = userService;
            _smsService = smsService;
            _beginningAnnouncementService = beginningAnnouncementService;
            _accessor = accessor;
        }

        [TempData]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Obtiene la vista de login
        /// </summary>
        /// <param name="returnUrl">Texto de redireccion del sistema</param>
        /// <param name="provider">Texto de proveedor para el SSO</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("/login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl = null, string provider = "OpenIdConnect")
        {

            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            //if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.AKDEMIC)
            //{
            //    var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            //    var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            //    return Challenge(properties, provider);
            //}

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ViewData["ReturnUrl"] = returnUrl;
            var beginning = await _beginningAnnouncementService.GetBeginningAnnouncementsForLogin(ConstantHelpers.ANNOUNCEMENT.SYSTEM.TEACHING_MANAGEMENT);
            var model = new LoginViewModel()
            {
                BeginningAnnouncements = beginning
            };
            return View(model);
        }

        /// <summary>
        /// Realiza el login del usuario
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion del login</param>
        /// <param name="returnUrl">Texto de redireccion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("/login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var user = await _userService.GetByUserWeb(model.UserName);

                if (user != null)
                {
                    model.UserName = user.UserName;
                }

                if (user == null)
                {
                    user = await _userManager.FindByNameAsync(model.UserName);
                }

                if (user != null)
                {
                    var mysqlPassword = ConvertHelpers.StringToMySQLPasswordHash(model.Password);
                    var mysqlOldPassword = ConvertHelpers.StringToMySQLOldPasswordHash(model.Password);
                    if (!string.IsNullOrEmpty(user.MysqlPasswordHash) && (user.MysqlPasswordHash == mysqlOldPassword || user.MysqlPasswordHash == mysqlPassword))
                    {
                        var passwordHashed = _userManager.PasswordHasher.HashPassword(user, model.Password);
                        user.PasswordHash = passwordHashed;
                        await _userManager.UpdateAsync(user);
                    }
                }
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true

                if (user != null)
                {
                    var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);

                    if (result.Succeeded)
                    {
                        if (user.IsLockedOut)
                        {
                            return BadRequest(new
                            {
                                type = 1,
                                message = "Usuario Bloqueado",
                                reason = user.LockedOutReason
                            });
                        }

                        //if (!user.EmailConfirmed)
                        //{
                        //    return BadRequest(new
                        //    {
                        //        type = 2,
                        //        message = "Teléfono no confirmado"
                        //    });
                        //}

                        if (!await _context.UserLogins.AnyAsync(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.TEACHING_MANAGEMENT))
                        {
                            var newLogin = new UserLogin
                            {
                                FirstLogin = DateTime.UtcNow,
                                Ip = GetRequestIP(),
                                LastLogin = DateTime.UtcNow,
                                System = ConstantHelpers.SYSTEMS.TEACHING_MANAGEMENT,
                                UserId = user.Id,
                                UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : ""
                            };

                            await _context.UserLogins.AddAsync(newLogin);
                        }
                        else
                        {
                            var currentLogin = await _context.UserLogins.Where(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.TEACHING_MANAGEMENT).FirstOrDefaultAsync();
                            currentLogin.LastLogin = DateTime.UtcNow;
                            currentLogin.Ip = GetRequestIP();
                            currentLogin.UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "";
                        }
                        await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
                        await _context.SaveChangesAsync();
                        return Ok(returnUrl ?? "/");
                    }
                    else
                    {
                        return BadRequest(new
                        {
                            type = 0,
                            message = "Usuario y/o Contraseña Incorrectos"
                        });
                    }
                }
                else
                {
                    return BadRequest(new
                    {
                        type = 0,
                        message = "Usuario y/o Contraseña Incorrectos"
                    });
                }
            }

            // If we got this far, something failed, redisplay form
            //return View(model);
            return BadRequest(new
            {
                type = 0,
                message = "Usuario y/o Contraseña Incorrectos"
            });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LoginWith2fa(bool rememberMe, string returnUrl = null)
        {
            // Ensure the user has gone through the username & password screen first
            ApplicationUser user = await _signInManager.GetTwoFactorAuthenticationUserAsync();

            if (user == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            LoginWith2faViewModel model = new LoginWith2faViewModel { RememberMe = rememberMe };
            ViewData["ReturnUrl"] = returnUrl;

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWith2fa(LoginWith2faViewModel model, bool rememberMe, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                throw new ApplicationException($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            string authenticatorCode = model.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

            Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.TwoFactorAuthenticatorSignInAsync(authenticatorCode, rememberMe, model.RememberMachine);

            if (result.Succeeded)
            {
                _logger.LogInformation("User with ID {UserId} logged in with 2fa.", user.Id);
                return RedirectToLocal(returnUrl);
            }
            else if (result.IsLockedOut)
            {
                _logger.LogWarning("User with ID {UserId} account locked out.", user.Id);
                return RedirectToAction(nameof(Lockout));
            }
            else
            {
                _logger.LogWarning("Invalid authenticator code entered for user with ID {UserId}.", user.Id);
                ModelState.AddModelError(string.Empty, "Invalid authenticator code.");
                return View();
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LoginWithRecoveryCode(string returnUrl = null)
        {
            // Ensure the user has gone through the username & password screen first
            ApplicationUser user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            ViewData["ReturnUrl"] = returnUrl;

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWithRecoveryCode(LoginWithRecoveryCodeViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser currentUser = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (currentUser == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            string recoveryCode = model.RecoveryCode.Replace(" ", string.Empty);

            Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.TwoFactorRecoveryCodeSignInAsync(recoveryCode);

            if (result.Succeeded && !currentUser.IsLockedOut)
            {
                _logger.LogInformation("User with ID {UserId} logged in with a recovery code.", currentUser.Id);
                return RedirectToLocal(returnUrl);
            }
            else
             if (result.Succeeded && currentUser.IsLockedOut)
            {
                return RedirectToAction(nameof(Lockout), new { reason = currentUser.LockedOutReason });
            }
            else
            {
                _logger.LogWarning("Invalid recovery code entered for user with ID {UserId}", currentUser.Id);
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

        //[HttpGet]
        //[AllowAnonymous]
        //public IActionResult Register(string returnUrl = null)
        //{
        //    ViewData["ReturnUrl"] = returnUrl;
        //    return View();
        //}

        [HttpPost("/confirmar-correo")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailViewModel model)
        {
            var user = await _userService.GetByUserName(model.UserName);

            if (user.EmailConfirmed)
                return BadRequest("El correo ya ha sido confirmado.");

            //var tokenEmail = await _userManager.GenerateChangeEmailTokenAsync(user,model.Email);
            var tokenNumber = await _userManager.GenerateChangePhoneNumberTokenAsync(user, model.Email);

            //await _smsService.SendSMS($"GESTIÓN DOCENTE \r\n Tu código de validación : {tokenNumber}", $"51{model.Email}");
            //await _emailSender.SendEmailToConfirmEmailCode(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.TeachingManagement), $"{random_number}");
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

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var callbackUrl = Url.EmailConfirmationLink(user.Id, code, Request.Scheme);
                    _emailSender.SendEmailConfirmation(model.Email, callbackUrl);

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    _logger.LogInformation("User created a new account with password.");
                    return RedirectToLocal(returnUrl);
                }
                AddErrors(result);
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
                return SignOut(CookieAuthenticationDefaults.AuthenticationScheme, /*OpenIdConnectDefaults.AuthenticationScheme*/"oidc");
            else
            {
                if (_signInManager.IsSignedIn(User) && User.IsInRole(ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE))
                {
                    await _signInManager.SignOutAsync();
                    if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
                        SignOut(CookieAuthenticationDefaults.AuthenticationScheme, /*OpenIdConnectDefaults.AuthenticationScheme*/"oidc");

                    return RedirectToAction(nameof(AccountController.Login), "Account");
                }

                await _signInManager.SignOutAsync();
                await HttpContext.SignOutAsync();
                _logger.LogInformation("User logged out.");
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

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string returnUrl = null)
        {
            // Request a redirect to the external login provider.
            string redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            AuthenticationProperties properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = null, string remoteError = null)
        {
            if (remoteError != null)
            {
                ErrorMessage = $"Error from external provider: {remoteError}";
                return RedirectToAction(nameof(Login));
            }

            ExternalLoginInfo info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }

            ApplicationUser user = await _userManager.FindByIdAsync(info.ProviderKey);

            IdentityResult add_result = await _userManager.AddLoginAsync(user, info);

            // Sign in the user with this external login provider if the user already has a login.
            Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            var currentUser = await _userManager.FindByIdAsync(info.ProviderKey);

            if (result.Succeeded && !currentUser.IsLockedOut)
            {
                _logger.LogInformation("User logged in with {Name} provider.", info.LoginProvider);
                return RedirectToLocal(returnUrl);
            }
            else if (result.Succeeded && currentUser.IsLockedOut)
            {
                return RedirectToAction(nameof(Lockout), new { reason = currentUser.LockedOutReason });
            }
            else
            {
                // If the user does not have an account, then ask the user to create an account.
                ViewData["ReturnUrl"] = returnUrl;
                ViewData["LoginProvider"] = info.LoginProvider;
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                return View("ExternalLogin", new ExternalLoginViewModel { Email = email });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalLoginConfirmation(ExternalLoginViewModel model, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                ExternalLoginInfo info = await _signInManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    throw new ApplicationException("Error loading external login information during confirmation.");
                }
                ApplicationUser user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                IdentityResult result = await _userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await _userManager.AddLoginAsync(user, info);
                    if (result.Succeeded)
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        _logger.LogInformation("User created an account using {Name} provider.", info.LoginProvider);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(nameof(ExternalLogin), model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            ApplicationUser user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new ApplicationException($"Unable to load user with ID '{userId}'.");
            }
            IdentityResult result = await _userManager.ConfirmEmailAsync(user, code);
            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var users = await _userService.GetAllByEmail(model.Email);

                if (users.Count > 1)
                {
                    if (string.IsNullOrEmpty(model.UserName))
                    {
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.TeachingManagement), callbackUrl);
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.TeachingManagement), callbackUrl);
                }
                // Don't reveal that the user does not exist or is not confirmed
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }
            // If we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code = null)
        {
            if (code == null)
            {
                throw new ApplicationException("No cuenta con un código para reiniciar su contraseña.");
            }

            var message = "";
            if (TempData["message"] != null)
            {
                message = TempData["message"].ToString();
            }

            var model = new ResetPasswordViewModel { Code = code, Message = message };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userService.GetByUserName(model.UserName);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                TempData["message"] = "Revise la informción ingresada";
                return RedirectToAction("ResetPassword", new { code = model.Code });
            }
            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }
            else
            {
                TempData["message"] = "Token inválido";
                return RedirectToAction("ResetPassword", new { code = model.Code });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }


        [HttpGet("/acceso-denegado")]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #region Helpers

        private void AddErrors(IdentityResult result)
        {
            foreach (IdentityError error in result.Errors)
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

        private string GetRequestIP(bool tryUseXForwardHeader = true)
        {
            string ip = null;

            // todo support new "Forwarded" header (2014) https://en.wikipedia.org/wiki/X-Forwarded-For

            // X-Forwarded-For (csv list):  Using the First entry in the list seems to work
            // for 99% of cases however it has been suggested that a better (although tedious)
            // approach might be to read each IP from right to left and use the first public IP.
            // http://stackoverflow.com/a/43554000/538763
            //
            if (tryUseXForwardHeader)
            {
                var csvList = GetHeaderValueAs<string>("X-Forwarded-For");
                ip = SplitCsv(csvList).FirstOrDefault();
            }

            // RemoteIpAddress is always null in DNX RC1 Update1 (bug).
            if (string.IsNullOrWhiteSpace(ip) && _accessor.ActionContext.HttpContext?.Connection?.RemoteIpAddress != null)
                ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();

            if (string.IsNullOrWhiteSpace(ip))
                ip = GetHeaderValueAs<string>("REMOTE_ADDR");

            // _httpContextAccessor.HttpContext?.Request?.Host this is the local host.

            if (string.IsNullOrWhiteSpace(ip))
                throw new Exception("Unable to determine caller's IP.");

            return ip;
        }

        private T GetHeaderValueAs<T>(string headerName)
        {
            StringValues values;

            if (_accessor.ActionContext.HttpContext?.Request?.Headers?.TryGetValue(headerName, out values) ?? false)
            {
                string rawValues = values.ToString();   // writes out as Csv when there are multiple.

                if (!string.IsNullOrWhiteSpace(rawValues))
                    return (T)Convert.ChangeType(values.ToString(), typeof(T));
            }
            return default(T);
        }

        private static List<string> SplitCsv(string csvList, bool nullOrWhitespaceInputReturnsNull = false)
        {
            if (string.IsNullOrWhiteSpace(csvList))
                return nullOrWhitespaceInputReturnsNull ? null : new List<string>();

            return csvList
                .TrimEnd(',')
                .Split(',')
                .AsEnumerable<string>()
                .Select(s => s.Trim())
                .ToList();
        }

        #endregion
    }
}
