using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;


namespace AKDEMIC.VIRTUALDIRECTORY.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IConfiguration _configuration;
        protected readonly UserManager<ApplicationUser> _userManager;
        private readonly IDataTablesService _dataTablesService;

        protected BaseController() { }

        protected BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        #region Pagination Methods

        protected virtual int GetDataTableCurrentNumber()
        {
            return Convert.ToInt32(Request.Query[CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.PAGING_FIRST_RECORD]);
        }

        protected virtual string GetDataTableSortField()
        {
            return Request.Query.ContainsKey(CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN)
                ? Request.Query[CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN].ToString()
                : null;
        }

        protected virtual object GetDataTablePaginationObject<T>(int filterRecords, List<T> pagedList)
        {
            return new
            {
                draw = ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.DRAW_COUNTER,
                recordsTotal = filterRecords,
                recordsFiltered = filterRecords,
                data = pagedList
            };
        }

        protected virtual string GetDataTableSortOrder()
        {
            return Request.Query.ContainsKey(CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION)
                ? Request.Query[CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION].ToString().ToLower()
                : CORE.Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;
        }

        protected virtual int GetDataTableRecordsPerPage()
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

        #endregion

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
