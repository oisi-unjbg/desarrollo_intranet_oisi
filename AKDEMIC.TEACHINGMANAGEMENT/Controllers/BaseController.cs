using System;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Filters;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.TEACHINGMANAGEMENT.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace AKDEMIC.TEACHINGMANAGEMENT.Controllers
{
    [UserAuthorizationAttribute]
    public class BaseController : Controller
    {
        protected readonly ITermService _termService;
        protected readonly IUserService _userService;
        protected readonly ICareerService _careerService;
        protected readonly IConfiguration _configuration;
        protected readonly IConfigurationService _configurationService;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;

        protected Task<ApplicationUser> GetCurrentUserAsync() => _userManager.GetUserAsync(HttpContext.User);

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
        protected BaseController(UserManager<ApplicationUser> userManager, ICareerService careerService)
        {
            _userManager = userManager;
            _careerService = careerService;
        }

        protected BaseController(ITermService termService)
        {
            _termService = termService;
        }

        protected BaseController(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        protected BaseController(ITermService termService, IConfigurationService configurationService)
        {
            _termService = termService;
            _configurationService = configurationService;
        }

        protected BaseController(ITermService termService, ICareerService careerService)
        {
            _termService = termService;
            _careerService = careerService;
        }

        protected BaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected BaseController(IConfiguration configuration, ICareerService careerService)
        {
            _configuration = configuration;
            _careerService = careerService;
        }

        protected BaseController(IConfiguration configuration, ITermService termService)
        {
            _configuration = configuration;
            _termService = termService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, IConfiguration configuration, ITermService termService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _termService = termService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IConfiguration configuration, ITermService termService, IConfigurationService configurationService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _termService = termService;
            _configurationService = configurationService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, ITermService termService)
        {
            _userManager = userManager;
            _termService = termService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, ITermService termService, IConfigurationService configurationService)
        {
            _userManager = userManager;
            _termService = termService;
            _configurationService = configurationService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, ITermService termService, ICareerService careerService)
        {
            _userManager = userManager;
            _termService = termService;
            _careerService = careerService;
        }

        protected Task<Term> GetActiveTerm()
            => _termService.GetActiveTerm();

        protected bool InPreEnrollmentPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.INACTIVE) || (term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && term.EnrollmentStartDate >= DateTime.Now && term.StartDate <= DateTime.Now);
        }

        protected bool InEnrollmentPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && DateTime.Now >= term.EnrollmentStartDate && DateTime.Now <= term.EnrollmentEndDate;
        }

        protected bool InPreClassesPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.INACTIVE) || (term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && term.ClassStartDate >= DateTime.Now && term.StartDate <= DateTime.Now);
        }

        protected bool InClassesPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && DateTime.Now >= term.ClassStartDate && DateTime.Now <= term.ClassEndDate;
        }

        protected virtual async Task<string> GetConfigurationValue(string key)
        {
            var configValue = await _configurationService.GetValueByKey(key);
            return configValue;
        }

        protected async Task<int> GetIntConfigurationValue(string key)
        {
            var configValue = await _configurationService.GetValueByKey(key);
            return int.Parse(configValue);
        }



        /* Old stuff that must go at some point vvvvvvv */

        private NotificationViewData BuildNotification(string message, string messageType, string title = "", string messageIcon = "", string template = "")
        {
            return new NotificationViewData() { Message = message, Icon = messageIcon, Title = title, Type = messageType, Template = template };
        }

        protected void AddSuccessNotification(string message)
        {
            NotificationViewData notif = BuildNotification(message, NotificationViewData.NotificationType.SUCCESS, NotificationViewData.DefaultTitle.SUCCESS, NotificationViewData.DefaultIcon.SUCCESS);
            TempData["Notification"] = JsonConvert.SerializeObject(notif);
        }

        protected void AddInfoNotification(string message)
        {
            TempData["Notification"] = BuildNotification(message, NotificationViewData.NotificationType.INFO, NotificationViewData.DefaultTitle.INFO, NotificationViewData.DefaultIcon.INFO);
        }

        protected void AddErrorNotification(string message)
        {
            TempData["Notification"] = BuildNotification(message, NotificationViewData.NotificationType.ERROR, NotificationViewData.DefaultTitle.ERROR, NotificationViewData.DefaultIcon.ERROR);
        }

        protected void AddWarningNotification(string message)
        {
            TempData["Notification"] = BuildNotification(message, NotificationViewData.NotificationType.WARNING, NotificationViewData.DefaultTitle.WARNING, NotificationViewData.DefaultIcon.WARNING);
        }

        protected void AddCustomNotification(string message, string title = "", string messageIcon = "", string messageType = "", string template = "")
        {
            TempData["Notification"] = BuildNotification(message, messageType, title, messageIcon, template);
        }

        //protected virtual async Task<Guid?> GetActiveTermId() => await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();
        #region NToastNotify

        protected void SuccessToastMessage(string message = ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, string title = ConstantHelpers.MESSAGES.SUCCESS.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.success('" + message + "', '" + title + "');</script>";
        }

        protected void InfoToastMessage(string message = ConstantHelpers.MESSAGES.INFO.MESSAGE, string title = ConstantHelpers.MESSAGES.INFO.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.info('" + message + "', '" + title + "');</script>";
        }

        protected void WarningToastMessage(string message = ConstantHelpers.MESSAGES.WARNING.MESSAGE, string title = ConstantHelpers.MESSAGES.WARNING.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.warning('" + message + "', '" + title + "');</script>";
        }

        protected void ErrorToastMessage(string message = ConstantHelpers.MESSAGES.ERROR.MESSAGE, string title = ConstantHelpers.MESSAGES.ERROR.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.error('" + message + "', '" + title + "');</script>";
        }

        #endregion
    }
}
