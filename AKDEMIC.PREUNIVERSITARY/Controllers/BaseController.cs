using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;

namespace AKDEMIC.PREUNIVERSITARY.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IConfiguration _configuration;
        protected readonly ITermService _termService;
        protected readonly IUserService _userService;
        protected readonly IRoleService _roleService;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected ITermService _TermService;
        protected readonly RoleManager<ApplicationRole> _roleManager;

        protected BaseController() { }

        protected BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService)
        {
            _userManager = userManager;
            _userService = userService;
        }

        protected BaseController(ITermService termService)
        {
            _termService = termService;
        }

        protected BaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected BaseController(IUserService userService)
        {
            _userService = userService;
        }

        protected BaseController(IUserService userService, IRoleService roleService)
        {
            _userService = userService;
            _roleService = roleService;
        }

        protected BaseController(IUserService userService, IRoleService roleService, ICloudStorageService cloudStorageService)
        {
            _userService = userService;
            _roleService = roleService;
            _cloudStorageService = cloudStorageService;
        }

        protected BaseController(IUserService userService, ICloudStorageService cloudStorageService)
        {
            _userService = userService;
            _cloudStorageService = cloudStorageService;
        }

        protected BaseController(ITermService termService, IUserService userService)
        {
            _termService = termService;
            _userService = userService;
        }

        protected BaseController(ITermService termService, IUserService userService, IRoleService roleService)
        {
            _termService = termService;
            _userService = userService;
            _roleService = roleService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        #region Toastr

        protected virtual void ErrorToastMessage(string message = ConstantHelpers.MESSAGES.ERROR.MESSAGE, string title = ConstantHelpers.MESSAGES.ERROR.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.error('" + message + "', '" + title + "');</script>";
        }

        protected virtual void InfoToastMessage(string message = ConstantHelpers.MESSAGES.INFO.MESSAGE, string title = ConstantHelpers.MESSAGES.INFO.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.info('" + message + "', '" + title + "');</script>";
        }

        protected virtual void SuccessToastMessage(string message = ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, string title = ConstantHelpers.MESSAGES.SUCCESS.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.success('" + message + "', '" + title + "');</script>";
        }

        protected virtual void WarningToastMessage(string message = ConstantHelpers.MESSAGES.WARNING.MESSAGE, string title = ConstantHelpers.MESSAGES.WARNING.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.warning('" + message + "', '" + title + "');</script>";
        }
        #endregion
    }
}