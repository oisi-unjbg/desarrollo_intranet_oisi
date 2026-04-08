using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Hubs;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IConfiguration _configuration;
        protected readonly IConfigurationService _configurationService;
        protected readonly IHubContext<AkdemicHub> _hubContext;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected readonly IDataTablesService _dataTablesService;
        protected readonly IUserService _userService;
        protected Task<ApplicationUser> GetCurrentUserAsync() =>
            _userService.GetByUserName(HttpContext.User.Identity.Name);
        protected BaseController() { }

        protected BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }

        protected BaseController(IUserService userService, IDataTablesService dataTablesService)
        {
            _userService = userService;
            _dataTablesService = dataTablesService;
        }

        protected BaseController(IUserService userService, ICloudStorageService cloudStorageService)
        {
            _userService = userService;
            _cloudStorageService = cloudStorageService;
        }

        protected BaseController(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }

        protected BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
        }
        protected BaseController(IDataTablesService dataTablesService, IConfigurationService configurationService)
        {
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService, IConfigurationService configurationService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IUserService userService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userService = userService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _roleManager = roleManager;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, ICloudStorageService cloudStorageService)
        {
            _userManager = userManager;
            _cloudStorageService = cloudStorageService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IConfiguration configuration, IHubContext<AkdemicHub> hubContext)
        {
            _userManager = userManager;
            _configuration = configuration;
            _hubContext = hubContext;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IHubContext<AkdemicHub> hubContext)
        {
            _userManager = userManager;
            _hubContext = hubContext;
        }

        protected string GetUserId() => _userManager.GetUserId(User);


        //protected async Task<int> SaveChangesAsync()
        //{
        //    return await _context.SaveChangesAsync(User.Identity.Name);
        //}

        //protected async Task<Term> GetActiveTerm()
        //{
        //    var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);
        //    return term;
        //}

        #region NToastNotify

        protected void SuccessToastMessage(string message = CORE.Helpers.ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, string title = CORE.Helpers.ConstantHelpers.MESSAGES.SUCCESS.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.success('" + message + "', '" + title + "');</script>";
        }

        protected void InfoToastMessage(string message = CORE.Helpers.ConstantHelpers.MESSAGES.INFO.MESSAGE, string title = CORE.Helpers.ConstantHelpers.MESSAGES.INFO.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.info('" + message + "', '" + title + "');</script>";
        }

        protected void WarningToastMessage(string message = CORE.Helpers.ConstantHelpers.MESSAGES.WARNING.MESSAGE, string title = CORE.Helpers.ConstantHelpers.MESSAGES.WARNING.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.warning('" + message + "', '" + title + "');</script>";
        }

        protected void ErrorToastMessage(string message = CORE.Helpers.ConstantHelpers.MESSAGES.ERROR.MESSAGE, string title = CORE.Helpers.ConstantHelpers.MESSAGES.ERROR.TITLE)
        {
            TempData["Toastr"] = TempData["Toastr"] + "<script>toastr.options.closeButton = true; toastr.options.progressBar = true; toastr.error('" + message + "', '" + title + "');</script>";
        }

        #endregion

        #region Pagination Methods

        protected string GetDataTableSortOrder()
        {
            return Request.Query.ContainsKey(CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION)
                ? Request.Query[CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION].ToString().ToLower()
                : CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;
        }

        protected string GetDataTableSortField()
        {
            return Request.Query.ContainsKey(CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN)
                ? Request.Query[CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN].ToString()
                : null;
        }

        protected int GetDataTableCurrentNumber()
        {
            return Convert.ToInt32(Request.Query[CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.PAGING_FIRST_RECORD]);
        }

        protected int GetDataTableRecordsPerPage()
        {
            return Convert.ToInt32(Request.Query[CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.RECORDS_PER_DRAW]);
        }

        protected PaginationParameter GetDataTablePaginationParameter()
        {
            return new PaginationParameter
            {
                SortOrder = GetDataTableSortOrder(),
                SortField = GetDataTableSortField(),
                CurrentNumber = GetDataTableCurrentNumber(),
                RecordsPerPage = GetDataTableRecordsPerPage()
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



        [NonAction]
        protected static void CreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;
            //var fillColor2 = XLColor.FromTheme(XLThemeColor.Text2, 0.8);
            //var fillColor3 = XLColor.FromTheme(XLThemeColor.Text2, 0.6);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "Nro. Recibo", column);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "Tipo", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Cliente", column);

            worksheet.Column(++column).Width = 10;
            SetHeaderRowStyle(worksheet, "Cant. Items", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Fec. Pago", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Monto Total", column);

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

        public static string NumberToText(decimal num)
        {
            var dec = "";
            double nro;

            try
            {
                nro = Convert.ToDouble(num);
            }
            catch
            {
                return "";
            }

            var entero = Convert.ToInt64(Math.Truncate(nro));
            var decimales = Convert.ToInt32(Math.Round((nro - entero) * 100, 2));
            dec = " CON " + $"{decimales:00}" + "/100";

            var res = toText(Convert.ToDouble(entero)) + dec;
            return res;
        }

        private static string toText(double value)
        {
            var num2Text = "";
            value = Math.Truncate(value);
            if (value == 0) num2Text = "CERO";
            else if (value == 1) num2Text = "UNO";
            else if (value == 2) num2Text = "DOS";
            else if (value == 3) num2Text = "TRES";
            else if (value == 4) num2Text = "CUATRO";
            else if (value == 5) num2Text = "CINCO";
            else if (value == 6) num2Text = "SEIS";
            else if (value == 7) num2Text = "SIETE";
            else if (value == 8) num2Text = "OCHO";
            else if (value == 9) num2Text = "NUEVE";
            else if (value == 10) num2Text = "DIEZ";
            else if (value == 11) num2Text = "ONCE";
            else if (value == 12) num2Text = "DOCE";
            else if (value == 13) num2Text = "TRECE";
            else if (value == 14) num2Text = "CATORCE";
            else if (value == 15) num2Text = "QUINCE";
            else if (value < 20) num2Text = "DIECI" + toText(value - 10);
            else if (value == 20) num2Text = "VEINTE";
            else if (value < 30) num2Text = "VEINTI" + toText(value - 20);
            else if (value == 30) num2Text = "TREINTA";
            else if (value == 40) num2Text = "CUARENTA";
            else if (value == 50) num2Text = "CINCUENTA";
            else if (value == 60) num2Text = "SESENTA";
            else if (value == 70) num2Text = "SETENTA";
            else if (value == 80) num2Text = "OCHENTA";
            else if (value == 90) num2Text = "NOVENTA";
            else if (value < 100) num2Text = toText(Math.Truncate(value / 10) * 10) + " Y " + toText(value % 10);
            else if (value == 100) num2Text = "CIEN";
            else if (value < 200) num2Text = "CIENTO " + toText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) num2Text = toText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) num2Text = "QUINIENTOS";
            else if (value == 700) num2Text = "SETECIENTOS";
            else if (value == 900) num2Text = "NOVECIENTOS";
            else if (value < 1000) num2Text = toText(Math.Truncate(value / 100) * 100) + " " + toText(value % 100);
            else if (value == 1000) num2Text = "MIL";
            else if (value < 2000) num2Text = "MIL " + toText(value % 1000);
            else if (value < 1000000)
            {
                num2Text = toText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) num2Text = num2Text + " " + toText(value % 1000);
            }

            else if (value == 1000000) num2Text = "UN MILLON";
            else if (value < 2000000) num2Text = "UN MILLON " + toText(value % 1000000);
            else if (value < 1000000000000)
            {
                num2Text = toText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) num2Text = num2Text + " " + toText(value - Math.Truncate(value / 1000000) * 1000000);
            }

            else if (value == 1000000000000) num2Text = "UN BILLON";
            else if (value < 2000000000000) num2Text = "UN BILLON " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);

            else
            {
                num2Text = toText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) num2Text = num2Text + " " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }
            return num2Text;
        }
        protected async Task<string> GetConfigurationValue(string key)
        {
            var configuration = await _configurationService.GetByKey(key);

            if (configuration == null)
            {
                var value = CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];

                configuration = new AKDEMIC.ENTITIES.Models.Configuration
                {
                    Key = key,
                    Value = value
                };
                await _configurationService.Insert(configuration);
            }

            return configuration.Value;
        }
    }
}
