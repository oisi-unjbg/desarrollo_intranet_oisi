using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVER.Models.AccountViewModels;
using AKDEMIC.SERVER.Services;
using AKDEMIC.SERVER.ViewModels.Account;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using IdentityModel;
using IdentityServer4.Extensions;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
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

namespace AKDEMIC.SERVER.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStudentService _studentService;
        private readonly IConfigurationService _configurationService;
        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;
        private readonly IBeginningAnnouncementService _beginningAnnouncementService;
        private readonly IGoogleReCaptchaService _googleReCaptchaService;
        private readonly AkdemicContext _context;
        private readonly IUserService _userService;
        //IdentityServer
        private readonly IIdentityServerInteractionService _interaction;
        private readonly IEventService _events;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IActionContextAccessor _accessor;
        private readonly ICompanyService _companyService;

        public AccountController(
             UserManager<ApplicationUser> userManager,
             SignInManager<ApplicationUser> signInManager,
             ICompanyService companyService,
             IStudentService studentService,
             IConfigurationService configurationService,
             IEmailSender emailSender,
             AkdemicContext akdemicContext,
             ILogger<AccountController> logger,
             IBeginningAnnouncementService beginningAnnouncementService,
             IGoogleReCaptchaService googleReCaptchaService,
             IIdentityServerInteractionService interaction,
             IActionContextAccessor accessor,
             IEventService events, IUserService userService, IWebHostEnvironment hostEnvironment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _studentService = studentService;
            _configurationService = configurationService;
            _logger = logger;
            _beginningAnnouncementService = beginningAnnouncementService;
            _googleReCaptchaService = googleReCaptchaService;
            _context = akdemicContext;
            _companyService = companyService;
            _interaction = interaction;
            _events = events;
            _userService = userService;
            _hostEnvironment = hostEnvironment;
            _accessor = accessor;
        }

        [TempData]
        public string ErrorMessage { get; set; }

        [HttpGet("/login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl = null)
        {
            var context = await _interaction.GetAuthorizationContextAsync(returnUrl);
            if (_signInManager.IsSignedIn(User))
            {
                if (context != null)
                {
                    // we can trust model.ReturnUrl since GetAuthorizationContextAsync returned non-null
                    return RedirectToLocal(returnUrl);
                }

                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                else if (string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect("~/");
                }
            }

            var system = context?.Client.ClientName;
            if (string.IsNullOrEmpty(system)) system = "CAMPUS";

            // Clear the existing external cookie to ensure a clean login process
            //await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            byte cSystem = 0;
            byte SystemLogin = 0;
            switch (system)
            {
                case "MATRÍCULA":
                    cSystem = ConstantHelpers.ANNOUNCEMENT.SYSTEM.ENROLLMENT;
                    SystemLogin = ConstantHelpers.SYSTEMS.ENROLLMENT;
                    break;
                case "INTRANET":
                    cSystem = ConstantHelpers.ANNOUNCEMENT.SYSTEM.INTRANET;
                    SystemLogin = ConstantHelpers.SYSTEMS.INTRANET;
                    break;
                case "GESTIÓN DOCENTE":
                    cSystem = ConstantHelpers.ANNOUNCEMENT.SYSTEM.TEACHING_MANAGEMENT;
                    SystemLogin = ConstantHelpers.SYSTEMS.TEACHING_MANAGEMENT;
                    break;
                case "AULA VIRTUAL":
                    cSystem = ConstantHelpers.ANNOUNCEMENT.SYSTEM.LAURASSIA;
                    SystemLogin = ConstantHelpers.SYSTEMS.LAURASSIA;
                    break;
                case "SISTEMA DE INSERCIÓN LABORAL":
                    cSystem = ConstantHelpers.ANNOUNCEMENT.SYSTEM.JOBEXCHANGE;
                    SystemLogin = ConstantHelpers.SYSTEMS.JOBEXCHANGE;
                    break;
            }

            var announcements = await _beginningAnnouncementService.GetBeginningAnnouncementsForLogin(cSystem);

            var model = new LoginViewModel
            {
                System = system,
                SystemLogin = SystemLogin,
                BeginningAnnouncements = announcements
            };

            TempData["Application"] = system;
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        [HttpPost("/login")]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var context = await _interaction.GetAuthorizationContextAsync(returnUrl);

                if (_signInManager.IsSignedIn(User))
                {
                    if (context != null)
                    {
                        // we can trust model.ReturnUrl since GetAuthorizationContextAsync returned non-null
                        //return RedirectToLocal(returnUrl);
                        return Ok(returnUrl ?? "/");

                    }

                    if (Url.IsLocalUrl(returnUrl))
                    {
                        //return Redirect(returnUrl);
                        return Ok(returnUrl ?? "/");
                    }
                    else if (string.IsNullOrEmpty(returnUrl))
                    {
                        return Ok("~/");
                        //return Redirect("~/");
                    }
                    else
                    {
                        // user might have clicked on a malicious link - should be logged
                        //throw new Exception("invalid return URL");
                        return BadRequest(new
                        {
                            type = 0,
                            message = "invalid return URL"
                        });
                        //return BadRequest("invalid return URL");
                    }
                }

                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                TempData["Application"] = model.System;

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

                if (!user.IsActive)
                {
                    return BadRequest(new
                    {
                        type = 0,
                        message = "Usuario Inactivo"
                    });
                }

                //Es una empresa con solicitud no aprobada ?
                var isExternalRequest = await _companyService.IsExternalRequest(user.Id);

                if (isExternalRequest)
                {
                    return BadRequest(new
                    {
                        type = 0,
                        message = "La cuenta se encuentra pendiente de activación"
                    });
                }

                string clientId = "";

                if (context?.Client != null)
                {
                    clientId = context.Client.ClientId;
                }

                if (await _userManager.IsInRoleAsync(user, AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.STUDENTS) && clientId == "jobexchange")
                {
                    var student = await _studentService.GetStudentByUser(user.Id);
                    if (student == null)
                    {
                        return BadRequest(new
                        {
                            type = 0,
                            message = "Ocurrio un error"
                        });
                    }

                    var minimumCycle = Int32.Parse(await _configurationService.GetValueByKey(AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE));

                    if (student.CurrentAcademicYear < minimumCycle)
                    {
                        return BadRequest(new
                        {
                            type = 0,
                            message = "Intento invalido"
                        });
                    }
                }

                var result = new Microsoft.AspNetCore.Identity.SignInResult();
                {
                    result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
                }

                if (result.Succeeded)
                {
                    var currentUser = await _context.Users.Where(x => x.UserName == model.UserName).FirstOrDefaultAsync();

                    if (!await _context.UserLogins.AnyAsync(x => x.UserId == currentUser.Id && x.System == model.SystemLogin))
                    {
                        var newLogin = new UserLogin
                        {
                            FirstLogin = DateTime.UtcNow,
                            Ip = GetRequestIP(),
                            LastLogin = DateTime.UtcNow,
                            System = model.SystemLogin,
                            UserId = currentUser.Id,
                            UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : ""
                        };

                        await _context.UserLogins.AddAsync(newLogin);
                    }
                    else
                    {
                        var currentLogin = await _context.UserLogins.Where(x => x.UserId == currentUser.Id && x.System == model.SystemLogin).FirstOrDefaultAsync();
                        currentLogin.LastLogin = DateTime.UtcNow;
                        currentLogin.Ip = GetRequestIP();
                        currentLogin.UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "";
                    }
                    await _context.SaveChangesAsync();

                    if (context != null)
                    {
                        // we can trust model.ReturnUrl since GetAuthorizationContextAsync returned non-null
                        return Ok(returnUrl ?? "/");
                        //return RedirectToLocal(returnUrl);
                    }

                    if (Url.IsLocalUrl(returnUrl))
                    {
                        return Ok(returnUrl ?? "/");
                        //return Redirect(returnUrl);
                    }
                    else if (string.IsNullOrEmpty(returnUrl))
                    {
                        return Ok("~/");
                        //return Redirect("~/");
                    }
                    else
                    {
                        // user might have clicked on a malicious link - should be logged
                        //throw new Exception("invalid return URL");
                        return BadRequest(new
                        {
                            type = 0,
                            message = "invalid return URL"
                        });
                        //return BadRequest("invalid return URL");
                    }
                }
                else
                {

                    if (result.IsLockedOut)
                    {
                        return BadRequest(new
                        {
                            type = 0,
                            message = "El usuario ha superado el número de intentos permitido. Por favor intentarlo en unos minutos."
                        });
                    }

                    return BadRequest(new
                    {
                        type = 0,
                        message = "Usuario y/o Contraseña Incorrectos"
                    });
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult ExternalLogin(string provider, string returnUrl = null)
        {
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

            var email = info.Principal.FindFirst(ClaimTypes.Email).Value;
            var user = await _userManager.FindByEmailAsync(email);

            if (user != null)
            {
                if (user.IsLockedOut)
                {
                    TempData["Error"] = true;
                    TempData["ErrorMessage"] = $"Usuario Bloqueado : {user.LockedOutReason}";
                    return RedirectToAction(nameof(Login), new { returnUrl = returnurl });
                }

                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToLocal(returnurl);
            }

            TempData["Error"] = true;
            TempData["ErrorMessage"] = $"ERROR : Intento Inválido";
            return RedirectToAction(nameof(Login), new { returnUrl = returnurl });
        }

        //[AllowAnonymous]
        [HttpGet("/logout")]
        public async Task<IActionResult> Logout(string logoutId)
        {
            if (string.IsNullOrEmpty(logoutId))
            {
                logoutId = await _interaction.CreateLogoutContextAsync();
            }
            // build a model so the logged out page knows what to display
            var vm = await BuildLoggedOutViewModelAsync(logoutId);

            if (User?.Identity.IsAuthenticated == true)
            {
                // delete local authentication cookie
                await _signInManager.SignOutAsync();
                await HttpContext.SignOutAsync();
                // raise the logout event
                //await _events.RaiseAsync(new UserLogoutSuccessEvent(User.GetSubjectId(), User.GetDisplayName()));
            }

            // check if we need to trigger sign-out at an upstream identity provider
            if (vm.TriggerExternalSignout)
            {
                // build a return URL so the upstream provider will redirect back
                // to us after the user has logged out. this allows us to then
                // complete our single sign-out processing.
                string url = Url.Action("Logout", new { logoutId = vm.LogoutId });

                // this triggers a redirect to the external provider for sign-out
                return SignOut(new AuthenticationProperties { RedirectUri = url }, vm.ExternalAuthenticationScheme);
            }

            var clientUrl = Config.Clients(_hostEnvironment.EnvironmentName == Microsoft.Extensions.Hosting.Environments.Development)
                .Where(x => x.ClientName == vm.ClientName).Select(x => x.ClientUri).FirstOrDefault();

            if (!string.IsNullOrEmpty(clientUrl))
            {
                var model = new LogoutViewModel
                {
                    ClientUrl = clientUrl,
                    IframeUrl = vm.SignOutIframeUrl
                };

                return View(model);
            }

            return RedirectToAction(nameof(HomeController.Index), "Home", new { iframeUrl = vm.SignOutIframeUrl });
        }

        [HttpPost("/logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpGet("/recuperar-contrasena")]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.Server), callbackUrl);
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

                    _emailSender.SendEmailPasswordRecovery(Helpers.ConstantHelpers.Project.NAME, model.Email, GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.Server), callbackUrl);
                }

                // Don't reveal that the user does not exist or is not confirmed
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpGet("/recuperar-contrasena/confirmacion")]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet("/reiniciar-contrasena")]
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
                TempData["message"] = "Token inválido o contraseña débil";
                return RedirectToAction("ResetPassword", new { code = model.Code });
            }
        }

        [HttpGet("/reiniciar-contrasena/confirmacion")]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [HttpGet("/registro-empresa")]
        [AllowAnonymous]
        public IActionResult CompanyRegister()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost("solicitud-empresa")]
        public async Task<IActionResult> SaveCompanyRequest(CompanyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar la empresa");
            }
            if (string.IsNullOrEmpty(model.Password))
                return BadRequest("La contraseña es obligatoria.");
            else if (model.Password != model.ConfirmedPassword)
                return BadRequest("Las contraseñas no coinciden");
            else if (model.Password.Length < 6)
                return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
            else
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }
            var anyByUserName = await _userService.AnyByUserName(model.UserName);
            if (anyByUserName)
                return BadRequest("El usuario especificado ya se encuentra registrado.");

            var anyByRuc = await _companyService.AnyByRUC(model.RUC);
            if (anyByRuc)
                return BadRequest("El RUC ya se encuentra registrado.");

            var anyByEmail = await _userService.AnyByEmail(model.Email);
            if (anyByEmail)
                return BadRequest("El correo electrónico especificado ya se encuentra registrado.");

            var newApplicationUser = new ApplicationUser()
            {
                UserName = model.UserName,
                Email = model.Email,
                Name = model.OrganizationName,
                FullName = model.OrganizationName.ToUpper(),
                Address = model.Address
            };

            var identityResult = await _userManager.CreateAsync(newApplicationUser, model.Password);

            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un problema al registrar.");

            var newCompany = new ENTITIES.Models.JobExchange.Company
            {
                CompanySizeId = model.CompanySize,
                CompanyTypeId = model.CompanyType,
                EconomicActivityId = model.EconomicActivity,
                Description = model.Description,
                RUC = model.RUC,
                SectorId = model.Sector,
                Url = model.Url,
                UserId = newApplicationUser.Id,
                FormationTime = ConvertHelpers.DatepickerToUtcDateTime(model.FormationTime),
                Phone = model.Phone,
                IsExternalRequest = true
            };
            await _companyService.Insert(newCompany);
            return Ok();
        }


        #region Helpers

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

        private async Task<LoggedOutViewModel> BuildLoggedOutViewModelAsync(string logoutId)
        {
            // get context information (client name, post logout redirect URI and iframe for federated signout)
            var logout = await _interaction.GetLogoutContextAsync(logoutId);

            var vm = new LoggedOutViewModel
            {
                AutomaticRedirectAfterSignOut = true,
                PostLogoutRedirectUri = logout?.PostLogoutRedirectUri,
                ClientName = string.IsNullOrEmpty(logout?.ClientName) ? logout?.ClientId : logout?.ClientName,
                SignOutIframeUrl = logout?.SignOutIFrameUrl,
                LogoutId = logoutId
            };

            if (User?.Identity.IsAuthenticated == true)
            {
                var idp = User.FindFirst(JwtClaimTypes.IdentityProvider)?.Value;
                if (idp != null && idp != IdentityServer4.IdentityServerConstants.LocalIdentityProvider)
                {
                    var providerSupportsSignout = await HttpContext.GetSchemeSupportsSignOutAsync(idp);
                    if (providerSupportsSignout)
                    {
                        if (vm.LogoutId == null)
                        {
                            // if there's no current logout context, we need to create one
                            // this captures necessary info from the current logged in user
                            // before we signout and redirect away to the external IdP for signout
                            vm.LogoutId = await _interaction.CreateLogoutContextAsync();
                        }

                        vm.ExternalAuthenticationScheme = idp;
                    }
                }
            }

            return vm;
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
