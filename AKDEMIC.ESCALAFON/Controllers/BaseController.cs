using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
//using Microsoft.AspNetCore.SignalR;
//using AKDEMIC.INTRANET.Hubs;
using Microsoft.Extensions.Configuration;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.ViewModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using AKDEMIC.ESCALAFON.Helpers;
using ClosedXML.Excel;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.ESCALAFON.Controllers
{
    public class BaseController : Controller
    {
        protected readonly AkdemicContext _context;
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IOptions<CloudStorageCredentials> _storageCredentials;
        protected readonly IConfiguration _configuration;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        protected readonly IDataTablesService _dataTablesService;
        protected readonly IUserService _userService;
        //protected readonly IHubContext<AkdemicHub> _hubContext;
        protected Task<ApplicationUser> GetCurrentUserAsync() => _userManager.GetUserAsync(HttpContext.User);

        protected const string SuperAdminOrEscalafonAdmin = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ESCALAFON_ADMIN;
        protected const string DataTableBaseOrder = ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;

        protected BaseController()
        {
        }

        protected BaseController(AkdemicContext context)
        {
            _context = context;
        }

        protected BaseController(AkdemicContext context , UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        protected BaseController(IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _sharedLocalizer = sharedLocalizer;
        }

        protected BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }

        protected BaseController(IDataTablesService dataTablesService, AkdemicContext context)
        {
            _dataTablesService = dataTablesService;
            _context = context;
        }

        protected BaseController(IUserService userService)
        {
            _userService = userService;
        }

        protected BaseController(IDataTablesService dataTablesService, IUserService userService)
        {
            _dataTablesService = dataTablesService;
            _userService = userService;
        }

        protected BaseController(IDataTablesService dataTablesService, IUserService userService, IOptions<CloudStorageCredentials> storageCredentials)
        {
            _dataTablesService = dataTablesService;
            _userService = userService;
            _storageCredentials = storageCredentials;
        }

        protected BaseController(/*AkdemicContext context,*/ IConfiguration configuration)
        {
            ////_context = context;
            _configuration = configuration;
        }

        //protected BaseController(/*AkdemicContext context,*/ IConfiguration configuration, IHubContext<AkdemicHub> hubContext)
        //{
        //    //_context = context;
        //    _hubContext = hubContext;
        //    _configuration = configuration;
        //}

        protected BaseController( UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected BaseController(/*AkdemicContext context,*/ UserManager<ApplicationUser> userManager , IOptions<CloudStorageCredentials> storageCredentials)
        {
            //_context = context;
            _userManager = userManager;
            _storageCredentials = storageCredentials;
        }

 
        protected BaseController(IDataTablesService dataTablesService, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _dataTablesService = dataTablesService;
            _sharedLocalizer = sharedLocalizer;
        }

        protected BaseController(/*AkdemicContext context,*/ IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials)
        {
            //_context = context;
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
        }

        protected BaseController(IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials , IDataTablesService dataTablesService)
        {
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
        }

   
        protected BaseController(IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials , UserManager<ApplicationUser> userManager)
        {
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _userManager = userManager;
        }

        protected BaseController(/*AkdemicContext context,*/IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials, IUserService userService)
        {
            //_context = context;
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _userService = userService;
        }

        protected BaseController(IDataTablesService dataTablesService, IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials, IUserService userService)
        {
            _dataTablesService = dataTablesService;
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _userService = userService;
        }

  
        protected BaseController(IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials, IUserService userService , UserManager<ApplicationUser> userManager)
        {
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _userService = userService;
            _userManager = userManager;
        }

        protected BaseController(IDataTablesService dataTablesService, IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials, IUserService userService, UserManager<ApplicationUser> userManager)
        {
            _dataTablesService = dataTablesService;
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _userService = userService;
            _userManager = userManager;
        }

        protected BaseController(IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials, AkdemicContext context)
        {
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            //_context = context;
        }

        protected BaseController(IStringLocalizer<SharedResource> sharedLocalizer, IDataTablesService dataTablesService)
        {
            _sharedLocalizer = sharedLocalizer;
            _dataTablesService = dataTablesService;
        }


        protected BaseController(AkdemicContext context, UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService)
        {
            _context = context;
            _userManager = userManager;
            _dataTablesService = dataTablesService;
        }

        protected BaseController(AkdemicContext context, UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _configuration = configuration;
        }

        protected BaseController(/*AkdemicContext context,*/ UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            //_context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        protected BaseController(/*AkdemicContext context,*/ UserManager<ApplicationUser> userManager, ICloudStorageService cloudStorageService)
        {
            //_context = context;
            _userManager = userManager;
            _cloudStorageService = cloudStorageService;
        }

        protected BaseController(/*AkdemicContext context,*/ IStringLocalizer<SharedResource> sharedLocalizer, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IOptions<CloudStorageCredentials> storageCredentials, IDataTablesService dataTablesService, IUserService userService)
        {
            //_context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _userService = userService;
        }

        protected BaseController(IStringLocalizer<SharedResource> sharedLocalizer, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IOptions<CloudStorageCredentials> storageCredentials, IDataTablesService dataTablesService, IUserService userService, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _userService = userService;
            _configuration = configuration;
        }

        protected BaseController(/*AkdemicContext context,*/ IStringLocalizer<SharedResource> sharedLocalizer, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IOptions<CloudStorageCredentials> storageCredentials)
        {
            //_context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _sharedLocalizer = sharedLocalizer;
            _storageCredentials = storageCredentials;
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

        protected bool DateTimeConflict(DateTime startA, DateTime endA, DateTime startB, DateTime endB)
        {
            return startA < endB && startB < endA;
        }

        #region Validation Messages

        protected string GetValidationMessage(ModelStateDictionary modelState)
        {
            foreach (var model in modelState.Values)
            {
                foreach (var error in model.Errors)
                {
                    return error.ErrorMessage;
                }
            }

            return null;
        }

        protected string GetProcessErrorResourceMessage()
        {
            return "Ocurrió un problema durante el proceso";
        }

        protected string GetRecordNotFoundMessage()
        {
            return "No se encontró información sobre el registro";
        }

        protected string GetDocumentRequiredMessage()
        {
            return "El campo 'Documento' es obligatorio";
        }

        protected string GetRelatedInfoMessage()
        {
            return "Existe información relacionada";
        }

        protected string GetNameRegisteredInfoMessage()
        {
            return "El nombre ya se encuentra registrado";
        }

        protected string GetCodeRegisteredInfoMessage()
        {
            return "El código ya se encuentra registrado";
        }

        protected string GetDateGreaterThanInfoMessage()
        {
            return "La fecha de fin no debe ser menor o igual a la fecha de inicio";
        }
        
        protected void ShowSuccessToastMessage(string myMessage = null)
        {
            if (string.IsNullOrWhiteSpace(myMessage))
                myMessage = "Se realizó el proceso correctamente";

            SuccessToastMessage(message: myMessage, title: "Completado");
        }

        protected void ShowErrorToastMessage(string myMessage = null)
        {
            if (string.IsNullOrWhiteSpace(myMessage))
                myMessage = "Ocurrió un problema durante el proceso";

            ErrorToastMessage(message: myMessage);
        }

        protected void ShowRecordNotFoundToastMessage(string myMessage = null)
        {
            if (string.IsNullOrWhiteSpace(myMessage))
                myMessage = "No se encontró el registro";

            ErrorToastMessage(message: myMessage);
        }

        #endregion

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

        protected PaginationParameter GetDataTablePaginationParameter(string searchValue = null)
        {
            return new PaginationParameter
            {
                SortOrder = GetDataTableSortOrder(),
                SortField = GetDataTableSortField(),
                CurrentNumber = GetDataTableCurrentNumber(),
                RecordsPerPage = GetDataTableRecordsPerPage(),
                SearchValue = searchValue
            };
        }

        protected object GetDataTablePaginationObject<T>(int filterRecords, List<T> pagedList)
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

        #region Report Helpers

        [NonAction]
        protected static void CreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;
            //var fillColor2 = XLColor.FromTheme(XLThemeColor.Text2, 0.8);
            //var fillColor3 = XLColor.FromTheme(XLThemeColor.Text2, 0.6);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Nombre", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Cantidad", column);

            worksheet.SheetView.FreezeRows(position);
        }

        [NonAction]
        protected static void SetHeaderRowStyle(IXLWorksheet worksheet, string headerName, int column)
        {
            const int position = 1;
            var fillColor = XLColor.FromArgb(0x0c618c);
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);
            var fontColor = XLColor.White;
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            const XLAlignmentHorizontalValues alignmentHorizontal = XLAlignmentHorizontalValues.Left;

            worksheet.Column(column).Style.Alignment.Horizontal = alignmentHorizontal;
            worksheet.Cell(position, column).Value = headerName;
            worksheet.Cell(position, column).Style.Font.Bold = true;
            worksheet.Cell(position, column).Style.Font.FontColor = fontColor;
            worksheet.Cell(position, column).Style.Fill.BackgroundColor = fillColor;
            worksheet.Cell(position, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(position, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }

        [NonAction]
        protected static void SetInformationStyle(IXLWorksheet worksheet, int row, int column, string data)
        {
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);

            worksheet.Cell(row, column).Value = data;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorderColor = outsideBorderColor;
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
