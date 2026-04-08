using AKDEMIC.CAFETERIA.ViewModels;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Controllers
{
    public class BaseController : Controller
    {
        protected readonly AkdemicContext _context;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected readonly IConfiguration _configuration;
        protected Task<ApplicationUser> GetCurrentUserAsync() => _userManager.GetUserAsync(HttpContext.User);

        protected BaseController() { }

        protected BaseController(AkdemicContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        protected BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
     
        }

        protected BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        protected BaseController(AkdemicContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        //protected int SaveChanges()
        //{
        //    return _context.SaveChanges(User.Identity.Name);
        //}


        /* Old stuff that must go at some point vvvvvvv */

        private NotificationViewData BuildNotification(string message, string messageType, string title = "", string messageIcon = "", string template = "")
        {
            return new NotificationViewData() { Message = message, Icon = messageIcon, Title = title, Type = messageType, Template = template };
        }

        protected void AddSuccessNotification(string message)
        {
            var notif = BuildNotification(message, NotificationViewData.NotificationType.SUCCESS, NotificationViewData.DefaultTitle.SUCCESS, NotificationViewData.DefaultIcon.SUCCESS);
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