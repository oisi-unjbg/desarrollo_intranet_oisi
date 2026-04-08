using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Extensions;
using AKDEMIC.INSTITUTIONALWELFARE.ViewModels.AccountViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.ViewModels.StudentInformationViewModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly IStudentFamilyService _studentFamilyService;
        private readonly AkdemicContext _context;
        private readonly IActionContextAccessor _accessor;

        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
               IStudentFamilyService studentFamilyService,
            RoleManager<ApplicationRole> roleManager,
            IUserService userService,
            IStudentService studentService,
            AkdemicContext akdemicContext,
            IEmailSender emailSender,
            IActionContextAccessor accessor,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _userService = userService;
            _studentService = studentService;
            _context = akdemicContext;
            _emailSender = emailSender;
            _logger = logger;
            _studentFamilyService = studentFamilyService;
            _accessor = accessor;
        }

        [TempData]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Obtiene la vista del login
        /// </summary>
        /// <param name="returnUrl">Url de redireccionamiento</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl = null)
        {
            ViewBag.IsLockedOut = false;
            ViewBag.LockedOutReason = "";

            var error = TempData["Error"] != null ? Convert.ToBoolean(TempData["Error"]) : false;
            if (error)
            {
                var errorMessage = TempData["ErrorMessage"] == null ? "Intento inválido" : TempData["ErrorMessage"].ToString();
                ModelState.AddModelError(string.Empty, errorMessage);
                return View();
            }

            if (User.Identity.IsAuthenticated) return RedirectToAction(nameof(HomeController.Index), "Home");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ViewData["ReturnUrl"] = returnUrl;

            return View();
        }

        /// <summary>
        /// Obtiene el login de bienestar Universitario
        /// </summary>
        /// <param name="returnUrl">Url de redireccionamiento</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/bienestar")]
        [AllowAnonymous]
        public async Task<IActionResult> WelfareLogin(string returnUrl = null)
        {
            // Clear the existing external cookie to ensure a clean login process
            if (User.Identity.IsAuthenticated) return RedirectToAction(nameof(HomeController.Index), "Home");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ViewData["ReturnUrl"] = returnUrl;

            ViewData["LoginTitle"] = "Bienestar Universitario";
            return View("Login");
        }

        /// <summary>
        /// Obtiene la vista del campus
        /// </summary>
        /// <param name="returnUrl">Url de redireccionamiento</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/campus")]
        [AllowAnonymous]
        public IActionResult CampusLogin(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            var systems = new List<string>();

            switch (ConstantHelpers.GENERAL.Institution.Value)
            {
                case ConstantHelpers.Institution.UNJBG:
                    systems.Add("docente");
                    systems.Add("matricula");
                    systems.Add("laurassia");
                    systems.Add("finanzas");
                    systems.Add("indicadores");
                    systems.Add("bolsa2");
                    systems.Add("portalweb");
                    systems.Add("agenda");
                    systems.Add("directorio");
                    systems.Add("tramites");
                    systems.Add("actosresolutivos");
                    systems.Add("preuniversitario");
                    systems.Add("biblioteca");
                    systems.Add("bienestar");
                    systems.Add("admision");
                    systems.Add("comedor");
                    systems.Add("investigacion");
                    systems.Add("cooperacion");
                    break;
            }
            ViewBag.Systems = systems;

            return View("Campus");
        }

        /// <summary>
        /// Logea el usuario
        /// </summary>
        /// <param name="model">Modelo que contiene los datos de acceso</param>
        /// <param name="returnUrl">Url de redireccionamiento</param>
        /// <returns>Retorna una vista o redirecciona en caso de login</returns>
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
                if (user != null) model.UserName = user.UserName;
                if (user == null) user = await _userManager.FindByNameAsync(model.UserName);

                if (user != null)
                {
                    var mysqlPassword = ConvertHelpers.StringToMySQLPasswordHash(model.Password);
                    var mysqlOldPassword = ConvertHelpers.StringToMySQLOldPasswordHash(model.Password);
                    if (!string.IsNullOrEmpty(user.MysqlPasswordHash) && (user.MysqlPasswordHash == mysqlOldPassword || user.MysqlPasswordHash == mysqlPassword))
                    {
                        var passwordHashed = _userManager.PasswordHasher.HashPassword(user, model.Password);
                        user.PasswordHash = passwordHashed;
                        user.MysqlPasswordHash = null;
                        await _context.SaveChangesAsync();
                    }
                }

                if (user == null)
                {
                    return BadRequest(new
                    {
                        type = 0,
                        message = "Usuario y/o Contraseña Incorrectos"
                    });
                }

                if (user.IsLockedOut)
                {
                    return BadRequest(new
                    {
                        type = 1,
                        message = "Usuario Bloqueado",
                        reason = user.LockedOutReason
                    });
                }

                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    if (!await _context.UserLogins.AnyAsync(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.INSTITUTIONAL_WELFARE))
                    {
                        var newLogin = new UserLogin
                        {
                            FirstLogin = DateTime.UtcNow,
                            Ip = GetRequestIP(),
                            LastLogin = DateTime.UtcNow,
                            System = ConstantHelpers.SYSTEMS.INSTITUTIONAL_WELFARE,
                            UserId = user.Id,
                            UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : ""
                        };

                        await _context.UserLogins.AddAsync(newLogin);
                    }
                    else
                    {
                        var currentLogin = await _context.UserLogins.Where(x => x.UserId == user.Id && x.System == ConstantHelpers.SYSTEMS.INSTITUTIONAL_WELFARE).FirstOrDefaultAsync();
                        currentLogin.LastLogin = DateTime.UtcNow;
                        currentLogin.Ip = GetRequestIP();
                        currentLogin.UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "";
                    }
                    await _context.SaveChangesAsync();

                    if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                    {
                        if (await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.STUDENTS))
                        {
                            var student = await _context.Students.Where(x => x.UserId == user.Id).FirstOrDefaultAsync();
                            if (student != null)
                            {
                                if (!student.StudentInformationId.HasValue)
                                {
                                    return Ok("/ficha-socioeconomica");
                                }
                            }
                        }
                    }


                    _logger.LogInformation("Usuario logeado");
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

            // If we got this far, something failed, redisplay form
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
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();

            if (user == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            var model = new LoginWith2faViewModel { RememberMe = rememberMe };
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

            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                throw new ApplicationException($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var authenticatorCode = model.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

            var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(authenticatorCode, rememberMe, model.RememberMachine);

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
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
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

            var currentUser = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (currentUser == null)
            {
                throw new ApplicationException($"Unable to load two-factor authentication user.");
            }

            var recoveryCode = model.RecoveryCode.Replace(" ", string.Empty);

            var result = await _signInManager.TwoFactorRecoveryCodeSignInAsync(recoveryCode);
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
        //        var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
        //        var result = await _userManager.CreateAsync(user, model.Password);
        //        if (result.Succeeded)
        //        {
        //            _logger.LogInformation("User created a new account with password.");

        //            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        //            var callbackUrl = Url.EmailConfirmationLink(user.Id, code, Request.Scheme);
        //            await _emailSender.SendEmailConfirmationAsync(model.Email, callbackUrl);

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
        /// Método usado para cerrar la sesión del usuario
        /// </summary>
        /// <returns>Redirecciona al inicio</returns>
        [HttpGet("/logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync();
            _logger.LogInformation("User logged out.");

            if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
                return SignOut(CookieAuthenticationDefaults.AuthenticationScheme, /*OpenIdConnectDefaults.AuthenticationScheme*/"oidc");

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        /// <summary>
        /// Método para realizar el cierre de sesión del SSO
        /// </summary>
        /// <returns>Código de estado HTTP</returns>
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
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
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

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var user = await _userManager.FindByIdAsync(info.ProviderKey);

            var add_result = await _userManager.AddLoginAsync(user, info);

            // Sign in the user with this external login provider if the user already has a login.
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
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
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new ApplicationException($"Unable to load user with ID '{userId}'.");
            }
            var result = await _userManager.ConfirmEmailAsync(user, code);
            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        /// <summary>
        /// Vista de olvidaste tu contraseña
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        /// <summary>
        /// Envia un correo para restablecer la contraseña
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para restablecer la contraseña</param>
        /// <returns>Retorna uan vista o redirecciona</returns>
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.InstitutionalWelfare), callbackUrl);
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.InstitutionalWelfare), callbackUrl);
                }
                // Don't reveal that the user does not exist or is not confirmed
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        /// <summary>
        /// Vista de confirmacion de olvido su contraseña
        /// </summary>
        /// <returns>Retorna uan vista</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        /// <summary>
        /// Vista que permite reiniciar la contraseña
        /// </summary>
        /// <param name="code">Codigo enviado al correo para restablecer la contraseña del usuario</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code = null)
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
        /// <param name="model">Modelo que contiene los datos necesarios para cambiar la contraseña</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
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
        /// Vista que indica que se cambio la contraseña correctamente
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
