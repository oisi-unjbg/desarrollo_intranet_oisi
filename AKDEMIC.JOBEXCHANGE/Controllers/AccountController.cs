using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ChatViewModels;
using AKDEMIC.JOBEXCHANGE.Extensions;
using AKDEMIC.JOBEXCHANGE.Hubs;
using AKDEMIC.JOBEXCHANGE.ViewModels.AccountViewModels;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Collections.Generic;
using Microsoft.Extensions.Primitives;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using AKDEMIC.JOBEXCHANGE.ViewModels.StudentGraduatedStaticSurveyViewModels;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ICompanyService _companyService;
        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;
        private readonly IHubContext<AkdemicHub> _hubContext;
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly IConfigurationService _configurationService;
        private readonly AkdemicContext _context;
        private readonly IActionContextAccessor _accessor;

        //private readonly AkdemicContext _dbContext;


        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            ILogger<AccountController> logger,
            IHubContext<AkdemicHub> hubContext,
            IUserService userService,
             AkdemicContext akdemicContext,
            IStudentService studentService,
            ICompanyService companyService,
            IActionContextAccessor accessor,
            IConfigurationService configurationService)
        {
            _hubContext = hubContext;
            _userService = userService;
            _studentService = studentService;
            _configurationService = configurationService;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = logger;
            _context = akdemicContext;
            _accessor = accessor;
            _companyService = companyService;
            //_dbContext = dbContext;
        }
        [TempData]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Obtiene la vista del login del sistema
        /// </summary>
        /// <param name="returnUrl">Url de redireccion</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl = null)
        {
            ViewBag.IsLockedOut = false;
            ViewBag.LockedOutReason = "";

            if (User.Identity.IsAuthenticated) return RedirectToAction(nameof(HomeController.Index), "Home");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ViewData["ReturnUrl"] = returnUrl;

            //if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.Akdemic)
            //{
            //    return View("Views/Account/WorkPlaceLogin.cshtml");
            //}

            return View();
        }

        /// <summary>
        /// Intenta logear el usuario
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion de login del usuario</param>
        /// <param name="returnUrl">Url de redireccion</param>
        /// <returns>Retorna la vista de Login o Redirecciona</returns>
        [HttpPost("/login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    await _signInManager.SignOutAsync();
                }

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

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Usuario y/o Contraseña Incorrectos");
                    return View(model);
                }

                //Es una empresa con solicitud no aprobada ?
                var isExternalRequest = await _companyService.IsExternalRequest(user.Id);

                if (isExternalRequest)
                {
                    ModelState.AddModelError(string.Empty, "La cuenta se encuentra pendiente de activación");
                    return View(model);
                }

                //if (user.IsLockedOut)
                //{
                //    ViewBag.IsLockedOut = true;
                //    ViewBag.LockedOutReason = user.LockedOutReason;
                //    return View(model);
                //}

                if (await _userManager.IsInRoleAsync(user, AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.STUDENTS))
                {
                    var student = await _studentService.GetStudentByUser(user.Id);
                    if (student == null)
                    {
                        ModelState.AddModelError(string.Empty, "Ocurrio un error.");
                        return View(model);
                    }
                    var minimumCycle = Int32.Parse(await _configurationService.GetValueByKey(AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE));
                    if (student.CurrentAcademicYear < minimumCycle)
                    {
                        ModelState.AddModelError(string.Empty, "Intento inválido.");
                        return View(model);
                    }
                }

                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    if (!await _context.UserLogins.AnyAsync(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.JOBEXCHANGE))
                    {
                        var newLogin = new UserLogin
                        {
                            FirstLogin = DateTime.UtcNow,
                            Ip = GetRequestIP(),
                            LastLogin = DateTime.UtcNow,
                            System = ConstantHelpers.SYSTEMS.JOBEXCHANGE,
                            UserId = user.Id,
                            UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : ""
                        };

                        await _context.UserLogins.AddAsync(newLogin);
                    }
                    else
                    {
                        var currentLogin = await _context.UserLogins.Where(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.JOBEXCHANGE).FirstOrDefaultAsync();
                        currentLogin.LastLogin = DateTime.UtcNow;
                        currentLogin.Ip = GetRequestIP();
                        currentLogin.UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "";
                    }
                    await _context.SaveChangesAsync();
                    UserHandler.ConnectedIds.Add(user.Id);
                    var resultuser = new ConnectedUsersViewModels
                    {
                        Id = user.Id,
                        User = user.FullName,
                        IsConnected = true
                    };
                    await _hubContext.Clients.All.SendAsync("UserHasBeenConnected", resultuser);
                    //END - signalr

                    _logger.LogInformation("Usuario logeado");
                    return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Usuario y/o Contraseña Incorrectos");
                    return View(model);
                }
            }
            // If we got this far, something failed, redisplay form
            return View(model);
        }

        /// <summary>
        /// Obtiene la vista del login del sistema
        /// </summary>
        /// <param name="returnUrl">Url de redireccion</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/bolsa-login")]
        [AllowAnonymous]
        public async Task<IActionResult> WorkPlaceLogin(string returnUrl = null)
        {
            return NotFound();

        }

        /// <summary>
        /// Intenta logear el usuario
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion de login del usuario</param>
        /// <param name="returnUrl">Url de redireccion</param>
        /// <returns>Retorna la vista de Login o Redirecciona</returns>
        [HttpPost("/bolsa-login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WorkPlaceLogin(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    await _signInManager.SignOutAsync();
                }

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

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Usuario y/o Contraseña Incorrectos");
                    return View(model);
                }

                //Es una empresa con solicitud no aprobada ?
                var isExternalRequest = await _companyService.IsExternalRequest(user.Id);

                if (isExternalRequest)
                {
                    ModelState.AddModelError(string.Empty, "La cuenta se encuentra pendiente de activación");
                    return View(model);
                }

                //if (user.IsLockedOut)
                //{
                //    ViewBag.IsLockedOut = true;
                //    ViewBag.LockedOutReason = user.LockedOutReason;
                //    return View(model);
                //}

                if (await _userManager.IsInRoleAsync(user, AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.STUDENTS))
                {
                    var student = await _studentService.GetStudentByUser(user.Id);
                    if (student == null)
                    {
                        ModelState.AddModelError(string.Empty, "Ocurrio un error.");
                        return View(model);
                    }
                    var minimumCycle = Int32.Parse(await _configurationService.GetValueByKey(AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE));
                    if (student.CurrentAcademicYear < minimumCycle)
                    {
                        ModelState.AddModelError(string.Empty, "Intento inválido.");
                        return View(model);
                    }
                }

                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    if (!await _context.UserLogins.AnyAsync(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.JOBEXCHANGE))
                    {
                        var newLogin = new UserLogin
                        {
                            FirstLogin = DateTime.UtcNow,
                            Ip = GetRequestIP(),
                            LastLogin = DateTime.UtcNow,
                            System = ConstantHelpers.SYSTEMS.JOBEXCHANGE,
                            UserId = user.Id,
                            UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : ""
                        };

                        await _context.UserLogins.AddAsync(newLogin);
                    }
                    else
                    {
                        var currentLogin = await _context.UserLogins.Where(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.JOBEXCHANGE).FirstOrDefaultAsync();
                        currentLogin.LastLogin = DateTime.UtcNow;
                        currentLogin.Ip = GetRequestIP();
                        currentLogin.UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "";
                    }
                    await _context.SaveChangesAsync();
                    UserHandler.ConnectedIds.Add(user.Id);
                    var resultuser = new ConnectedUsersViewModels
                    {
                        Id = user.Id,
                        User = user.FullName,
                        IsConnected = true
                    };
                    await _hubContext.Clients.All.SendAsync("UserHasBeenConnected", resultuser);
                    //END - signalr

                    _logger.LogInformation("Usuario logeado");
                    return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Usuario y/o Contraseña Incorrectos");
                    return View(model);
                }
            }
            // If we got this far, something failed, redisplay form
            return View(model);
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

        //[HttpPost]
        //[AllowAnonymous]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Register(RegisterViewModel model, string returnUrl = null)
        //{
        //    ViewData["ReturnUrl"] = returnUrl;
        //    if (ModelState.IsValid)
        //    {
        //        ApplicationUser user = new ApplicationUser { UserName = model.Email, Email = model.Email };
        //        IdentityResult result = await _userManager.CreateAsync(user, model.Password);
        //        if (result.Succeeded)
        //        {
        //            _logger.LogInformation("User created a new account with password.");
        //            string code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        //            string callbackUrl = Url.EmailConfirmationLink(user.Id, code, Request.Scheme);
        //            //await _emailSender.SendEmailConfirmationAsync(model.Email, callbackUrl);
        //            await _signInManager.SignInAsync(user, isPersistent: false);
        //            _logger.LogInformation("User created a new account with password.");
        //            return RedirectToLocal(returnUrl);
        //        }
        //        AddErrors(result);
        //    }
        //    // If we got this far, something failed, redisplay form
        //    return View(model);
        //}

        /// <summary>
        /// Deslogea al usuario
        /// </summary>
        /// <returns>Redirecciona despues de deslogear al usuario</returns>
        [HttpGet("/logout")]
        public async Task<IActionResult> Logout()
        {
            //BEGIN - signalr
            var userId = _userManager.GetUserId(User);
            UserHandler.ConnectedIds.Remove(userId);
            await _hubContext.Clients.All.SendAsync("UserHasBeenDisconnected", userId);
            //END - signalr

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

        /// <summary>
        /// Deslogear del Single Sign On
        /// </summary>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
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
        public async Task<IActionResult> ExternalLogin(string provider, string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            //string redirectUrl = Url.Action(nameof(ExternalResponse), "Account", new { returnUrl });
            string redirectUrl = Url.Action(nameof(ExternalResponse), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return new ChallengeResult(provider, properties);
        }

        [AllowAnonymous]
        public async Task<IActionResult> ExternalResponse(string returnurl = "/")
        {

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return RedirectToAction(nameof(Login), new { returnUrl = returnurl });

            var olduser = await _userManager.FindByEmailAsync(info.Principal.FindFirst(ClaimTypes.Email).Value);
            if (olduser != null)
            {
                if (olduser.IsLockedOut)
                {
                    return RedirectToAction(nameof(Lockout), new { reason = olduser.LockedOutReason });
                }
                await _signInManager.SignInAsync(olduser, false);
                return RedirectToLocal(returnurl);
            }
            TempData["Error"] = true;
            return RedirectToAction(nameof(Login), new { returnUrl = returnurl });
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
        /// <summary>
        /// Obtiene la vista de olvide contraseña
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        /// <summary>
        /// Solicita una restauracion de contraseña
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para restablecer la contraseña</param>
        /// <returns>Retorna una vista o redirecciona</returns>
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.JobExchange), callbackUrl);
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.JobExchange), callbackUrl);
                }
                // Don't reveal that the user does not exist or is not confirmed
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        /// <summary>
        /// Obtiene la vista de confirmacion de olvide contraseña
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista para reiniciar la contraseña
        /// </summary>
        /// <param name="code">Código enviado al correo</param>
        /// <param name="userid">Identificador del usuario</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code = null, string userid = null)
        {
            if (code == null)
            {
                throw new ApplicationException("A code must be supplied for password reset.");
            }

            var message = "";
            if (TempData["message"] != null)
            {
                message = TempData["message"].ToString();
            }

            var model = new ResetPasswordViewModel { Code = code, Message = message };
            return View(model);
        }

        /// <summary>
        /// Cambia la contraseña del usuario
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros necesarios para reiniciar la contraseña del usuario</param>
        /// <returns>Retorna la vista o redirecciona</returns>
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
        /// <summary>
        /// Obtiene la vista para confirmar el cambio de la contraseña
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        /// <summary>
        /// Obtiene la vista de registro de empresa
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/registro-empresa")]
        [AllowAnonymous]
        public IActionResult CompanyRegister()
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
