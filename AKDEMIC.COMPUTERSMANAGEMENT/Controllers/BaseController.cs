using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.COMPUTERSMANAGEMENT.ViewModels;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IDataTablesService _dataTablesService;
        protected UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected readonly IConfiguration _configuration;
        protected Task<ApplicationUser> GetCurrentUserAsync() => _userManager.GetUserAsync(HttpContext.User);

        protected BaseController() { }

        protected BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }

        protected BaseController(IDataTablesService dataTablesService , UserManager<ApplicationUser> userManager)
        {
            _dataTablesService = dataTablesService;
            _userManager = userManager;
        }


        protected BaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected BaseController( UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected BaseController( UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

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

        #region Pagination Methods

        protected string GetDataTableSortOrder()
        {
            return Request.Query.ContainsKey(ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION)
                ? Request.Query[ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION].ToString().ToLower()
                : ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;
        }

        protected string GetDataTableSortField()
        {
            return Request.Query.ContainsKey(ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN)
                ? Request.Query[ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN].ToString()
                : null;
        }

        protected int GetDataTableCurrentNumber()
        {
            return Convert.ToInt32(Request.Query[ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.PAGING_FIRST_RECORD]);
        }

        protected int GetDataTableRecordsPerPage()
        {
            return Convert.ToInt32(Request.Query[ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.RECORDS_PER_DRAW]);
        }

        protected string GetDataTableSearchValue()
        {
            return Request.Query.ContainsKey(ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.SEARCH_VALUE)
                ? Request.Query[ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.SEARCH_VALUE].ToString()
                : null;
        }

        protected PaginationParameter GetDataTablePaginationParameter()
        {
            return new PaginationParameter
            {
                SortOrder = GetDataTableSortOrder(),
                SortField = GetDataTableSortField(),
                CurrentNumber = GetDataTableCurrentNumber(),
                RecordsPerPage = GetDataTableRecordsPerPage(),
                SearchValue = GetDataTableSearchValue()
            };
        }

        protected object GetDataTablePaginationObject<T>(int filterRecords, IEnumerable<T> pagedList)
        {
            return new
            {
                draw = ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.DRAW_COUNTER,
                recordsTotal = filterRecords,
                recordsFiltered = filterRecords,
                data = pagedList
            };
        }

        #endregion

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