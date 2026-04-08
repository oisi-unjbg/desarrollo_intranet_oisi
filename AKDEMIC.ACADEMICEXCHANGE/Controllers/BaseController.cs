using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace AKDEMIC.ACADEMICEXCHANGE.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IConfiguration _configuration;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected readonly IDataTablesService _dataTablesService;
        protected readonly IConfigurationService _configurationService;
        protected readonly IUserService _userService;
        protected BaseController() { }

        protected BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected BaseController(IDataTablesService dataTablesService, IConfigurationService configurationService)
        {
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, ICloudStorageService cloudStorageService)
        {
            _cloudStorageService = cloudStorageService;
            _userManager = userManager;
        }

        protected BaseController(ICloudStorageService cloudStorageService)
        {
            _cloudStorageService = cloudStorageService;
        }

        protected BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService, IDataTablesService dataTablesService)
        {
            _userManager = userManager;
            _userService = userService;
            _dataTablesService = dataTablesService;
        }

        protected virtual DataTablesStructs.SentParameters GetSentParameters() => _dataTablesService.GetSentParameters();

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
