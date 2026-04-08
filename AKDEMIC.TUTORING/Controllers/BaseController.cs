using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;

namespace AKDEMIC.TUTORING.Controllers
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
        protected readonly IDataTablesService _dataTablesService;

        protected Task<ApplicationUser> GetCurrentUserAsync() =>
            _userService.GetByUserName(HttpContext.User.Identity.Name);

        protected DataTablesStructs.SentParameters GetDatatableSentParameters() 
            => _dataTablesService.GetSentParameters();

        protected const string DataTableBaseOrder =
            Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;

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

        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService, IDataTablesService dataTablesService)
        {
            _userManager = userManager;
            _userService = userService;
            _dataTablesService = dataTablesService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService, IDataTablesService dataTablesService, IRoleService roleService)
        {
            _userManager = userManager;
            _userService = userService;
            _dataTablesService = dataTablesService;
            _roleService = roleService;
        }


        protected BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }

        protected BaseController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager)
        {
            _dataTablesService = dataTablesService;
            _userManager = userManager;
        }

        protected BaseController(ITermService termService)
        {
            _termService = termService;
        }

        protected BaseController(ITermService termService, IDataTablesService dataTablesService)
        {
            _termService = termService;
            _dataTablesService = dataTablesService;
        }

        protected BaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected BaseController(IUserService userService)
        {
            _userService = userService;
        }

        protected BaseController(IUserService userService, IDataTablesService dataTablesService)
        {
            _userService = userService;
            _dataTablesService = dataTablesService;
        }
        protected BaseController(IUserService userService, IRoleService roleService, IDataTablesService dataTablesService)
        {
            _userService = userService;
            _roleService = roleService;
            _dataTablesService = dataTablesService;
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


        protected BaseController(ITermService termService, IUserService userService, IDataTablesService dataTablesService)
        {
            _termService = termService;
            _userService = userService;
            _dataTablesService = dataTablesService;
        }
        protected BaseController(ITermService termService, IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager)
        {
            _termService = termService;
            _dataTablesService = dataTablesService;
            _userManager = userManager;
        }

        protected BaseController(ITermService termService, IUserService userService, IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager)
        {
            _termService = termService;
            _userService = userService;
            _dataTablesService = dataTablesService;
            _userManager = userManager;
        }

        protected BaseController(ITermService termService, IUserService userService, IRoleService roleService)
        {
            _termService = termService;
            _userService = userService;
            _roleService = roleService;
        }
        protected virtual async Task<Guid?> GetActiveTermId()
        {
            return (await _termService.GetActiveTerm()).Id;
        }

        protected async Task<Term> GetActiveTerm() => await _termService.GetActiveTerm();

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

    }
}
