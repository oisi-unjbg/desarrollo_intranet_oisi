using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AKDEMIC.ECONOMICMANAGEMENT.Models.AccountViewModels;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Collections.Generic;
using Microsoft.Extensions.Primitives;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfigurationService _configurationService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;
        private readonly AkdemicContext _context;
        private readonly IActionContextAccessor _accessor;

        public AccountController(
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfigurationService configurationService,
            IEmailSender emailSender,
            ILogger<AccountController> logger,
             IActionContextAccessor accessor,
             AkdemicContext akdemicContext)
        {
            _userService = userService;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _configurationService = configurationService;
            _logger = logger;
            _context = akdemicContext;
            _accessor = accessor;
        }

        [TempData]
        public string ErrorMessage { get; set; }
        /// <summary>
        /// Retorna la vista de login
        /// </summary>
        /// <param name="returnUrl">Link al cual redireccionar al ingresar</param>
        /// <param name="provider">Provedor del SSO</param>
        /// <returns>Vista de login o redirecciona</returns>
        [HttpGet("/login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl = null, string provider = "OpenIdConnect")
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction(nameof(HomeController.Index), "Home");

            //if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.Akdemic)
            //{
            //    var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            //    var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            //    return Challenge(properties, provider);
            //}
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            var onlinePayment = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ONLINE_PAYMENT);
            bool onlinePaymentEnabled = false;
            var result = bool.TryParse(onlinePayment, out onlinePaymentEnabled);
            if (result)
            {
                ViewData["OnlinePaymentEnabled"] = onlinePaymentEnabled;
            }
            else
            {
                ViewData["OnlinePaymentEnabled"] = false;
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        /// <summary>
        /// Método para realizar el login del usuario en el sistema
        /// </summary>
        /// <param name="model">Parámetros del usuario</param>
        /// <param name="returnUrl">Link al cual redireccionar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("/login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
                var currentUser = await _context.Users.Where(x => x.UserName == model.UserName).FirstOrDefaultAsync();

                if (currentUser != null)
                {
                    if (result.Succeeded && !currentUser.IsLockedOut)
                    {
                        _logger.LogInformation("Usuario logeado");
                        if (!await _context.UserLogins.AnyAsync(x => x.UserId == currentUser.Id && x.System == ConstantHelpers.SYSTEMS.ECONOMICMANAGEMENT))
                        {
                            var newLogin = new UserLogin
                            {
                                FirstLogin = DateTime.UtcNow,
                                Ip = GetRequestIP(),
                                LastLogin = DateTime.UtcNow,
                                System = ConstantHelpers.SYSTEMS.ECONOMICMANAGEMENT,
                                UserId = currentUser.Id,
                                UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : ""
                            };

                            await _context.UserLogins.AddAsync(newLogin);
                        }
                        else
                        {
                            var currentLogin = await _context.UserLogins.Where(x => x.UserId == currentUser.Id && x.System == ConstantHelpers.SYSTEMS.ECONOMICMANAGEMENT).FirstOrDefaultAsync();
                            currentLogin.LastLogin = DateTime.UtcNow;
                            currentLogin.Ip = GetRequestIP();
                            currentLogin.UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "";
                        }
                        await _context.SaveChangesAsync();
                        return Ok(returnUrl ?? "/");
                    }
                    else if (result.Succeeded && currentUser.IsLockedOut)
                    {
                        return BadRequest($"Usuario Bloqueado : {currentUser.LockedOutReason}");
                    }
                    else
                    {
                        return BadRequest("Usuario y/o Contraseña Incorrectos");
                    }
                }
                else
                {
                    return BadRequest("Usuario y/o Contraseña Incorrectos");
                }
            }

            // If we got this far, something failed, redisplay form
            return BadRequest("Usuario y/o Contraseña Incorrectos");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Lockout(string reason = "")
        {
            return View("Lockout", reason);
        }
        /// <summary>
        /// Método usado para cerrar la sesión del usuario
        /// </summary>
        /// <returns>Redirecciona al inicio</returns>
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
                return SignOut(CookieAuthenticationDefaults.AuthenticationScheme, "oidc");
            else
            {
                if (_signInManager.IsSignedIn(User) && User.IsInRole(ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE))
                {
                    await _signInManager.SignOutAsync();
                    if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
                        SignOut(CookieAuthenticationDefaults.AuthenticationScheme, "oidc");

                    return RedirectToAction(nameof(AccountController.Login), "Account");
                }

                await _signInManager.SignOutAsync();
                await HttpContext.SignOutAsync();
                _logger.LogInformation("User logged out.");
            }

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
        /// Obtiene la vista para iniciar el proceso de recuperar contraseña
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/recuperar-contrasena")]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        /// <summary>
        /// Proceso donde se genera el codigo para restablecer la contraseña del usuario y se envia a su correo
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para restablecer la contraseña</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpPost("/recuperar-contrasena")]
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.Enrollment), callbackUrl);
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.Enrollment), callbackUrl);
                }
                // Don't reveal that the user does not exist or is not confirmed
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }
        /// <summary>
        /// Vista de confirmación del cambio de contraseña
        /// </summary>
        /// <returns>Vista de confirmación</returns>
        [HttpGet("/recuperar-contrasena/confirmacion")]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }
        /// <summary>
        /// Vista para reiniciar la contraseña
        /// </summary>
        /// <param name="code">Codigo generado por el sistema para reiniciar la contraseña</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("/reiniciar-contrasena")]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code = null)
        {
            if (code == null)
            {
                throw new ApplicationException("No cuenta con un código para reiniciar su contraseña");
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
        /// Resetea la contraseña del usuario
        /// </summary>
        /// <param name="model">Modelo que contiene los nuevos datos de la contraseña del usuario</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpPost("/reiniciar-contrasena")]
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
        /// Vista de confirmación de reinicio de contraseña
        /// </summary>
        /// <returns>Vista de confirmación</returns>
        [HttpGet("/reiniciar-contrasena/confirmacion")]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }
        /// <summary>
        /// Vista general de acceso denegado a mostrar a los usuarios que no cuenten con permisos para acceder a la función
        /// </summary>
        /// <returns>Vista de acceso denegado</returns>
        [HttpGet("/acceso-denegado")]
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
