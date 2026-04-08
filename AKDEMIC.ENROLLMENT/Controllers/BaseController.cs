using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Filters;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [UserAuthorizationAttribute]
    [StudentAuthorizationAttribute]
    public class BaseController : Controller
    {
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IConfiguration _configuration;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected readonly IDataTablesService _dataTablesService;
        protected ITermService _termService;
        protected readonly IConfigurationService _configurationService;
        protected readonly IApplicationTermService _applicationTermService;
        protected readonly AkdemicContext _context;
        protected readonly IUserService _userService;

        public BaseController() { }
        public BaseController(UserManager<ApplicationUser> userManager, IUserService userService)
        {
            _userManager = userManager;
            _userService = userService;
        }

        public BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }

        public BaseController(IDataTablesService dataTablesService, ITermService termService)
        {
            _dataTablesService = dataTablesService;
            _termService = termService;
        }

        public BaseController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager) : this(dataTablesService)
        {
            _userManager = userManager;
        }
        public BaseController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager, ITermService termService)
        {
            _dataTablesService = dataTablesService;
            _userManager = userManager;
            _termService = termService;
        }
        public BaseController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager, ITermService termService, IUserService userService)
        {
            _dataTablesService = dataTablesService;
            _userManager = userManager;
            _termService = termService;
            _userService = userService;
        }
        public BaseController(ITermService termService)
        {
            _termService = termService;
        }
        public BaseController(ITermService termService, IConfigurationService configurationService)
        {
            _termService = termService;
            _configurationService = configurationService;
        }

        public BaseController(ITermService termService, IApplicationTermService applicationTermService)
        {
            _termService = termService;
            _applicationTermService = applicationTermService;
        }
        public BaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public BaseController(UserManager<ApplicationUser> userManager, ITermService termService)
        {
            _userManager = userManager;
            _termService = termService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, ITermService termService, IApplicationTermService applicationTermService)
        {
            _userManager = userManager;
            _termService = termService;
            _applicationTermService = applicationTermService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, IConfigurationService configurationService, ITermService termService)
        {
            _userManager = userManager;
            _termService = termService;
            _configurationService = configurationService;
        }
        public BaseController(IApplicationTermService applicationTermService)
        {
            _applicationTermService = applicationTermService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService, IConfigurationService configurationService)
        {
            _userManager = userManager;
            _configurationService = configurationService;
            _dataTablesService = dataTablesService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService, ITermService termService, IConfigurationService configurationService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _termService = termService;
            _configurationService = configurationService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService, IApplicationTermService applicationTermService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _applicationTermService = applicationTermService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, ITermService termService, IDataTablesService dataTablesService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _termService = termService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, ITermService termService, IDataTablesService dataTablesService, IApplicationTermService applicationTermService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _termService = termService;
            _applicationTermService = applicationTermService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, ITermService termService, IDataTablesService dataTablesService, IApplicationTermService applicationTermService, IConfigurationService configurationService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _termService = termService;
            _configurationService = configurationService;
            _applicationTermService = applicationTermService;
        }
        public BaseController(UserManager<ApplicationUser> userManager, ICloudStorageService cloudStorageService)
        {
            _userManager = userManager;
            _cloudStorageService = cloudStorageService;
        }

        public BaseController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ITermService termService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _termService = termService;
        }

        public BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ICloudStorageService cloudStorageService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _cloudStorageService = cloudStorageService;
        }

        public BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        public BaseController(AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ITermService termService,
            IConfigurationService configurationService,
            IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _configurationService = configurationService;
            _termService = termService;
        }

        #region General

        protected virtual bool DateTimeConflict(DateTime startA, DateTime endA, DateTime startB, DateTime endB)
        {
            return startA < endB && startB < endA;
        }

        protected virtual async Task<ApplicationTerm> GetActiveApplicationTerm()
        {
            return await _applicationTermService.GetActiveTerm();
        }

        protected virtual async Task<Term> GetActiveTerm()
        {
            return await _termService.GetActiveTerm();
        }

        protected virtual async Task<Guid?> GetActiveTermId()
        {
            var term = await _termService.GetActiveTerm();
            return term?.Id;
        }

        protected virtual async Task<ApplicationUser> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(HttpContext.User);
        }

        protected virtual string GetUserId()
        {
            return _userManager.GetUserId(User);
        }

        protected virtual bool InClassesPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && DateTime.Now >= term.ClassStartDate && DateTime.Now <= term.ClassEndDate;
        }

        protected virtual bool InEnrollmentPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && DateTime.Now >= term.EnrollmentStartDate && DateTime.Now <= term.EnrollmentEndDate;
        }

        protected virtual bool InPreClassesPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.INACTIVE) || (term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && term.ClassStartDate >= DateTime.Now && term.StartDate <= DateTime.Now);
        }

        protected virtual bool InPreEnrollmentPeriod(Term term)
        {
            return term.Status.Equals(ConstantHelpers.TERM_STATES.INACTIVE) || (term.Status.Equals(ConstantHelpers.TERM_STATES.ACTIVE) && term.EnrollmentStartDate >= DateTime.Now && term.StartDate <= DateTime.Now);
        }

        //protected virtual int SaveChanges()
        //{
        //    return _context.SaveChanges(User.Identity.Name);
        //}

        //protected virtual async Task<int> SaveChangesAsync()
        //{
        //    return await _context.SaveChangesAsync(User.Identity.Name);
        //}

        protected async Task<Guid?> GetActiveApplicationTermId()
        {
            var applicationTerm = await _applicationTermService.GetActiveTerm();
            return applicationTerm?.Id;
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

        //protected virtual async Task<bool> InClassesPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InClassesPeriod(term);
        //}

        //protected virtual async Task<bool> InEnrollmentPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InEnrollmentPeriod(term);
        //}

        //protected virtual async Task<bool> InPreClassesPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InPreClassesPeriod(term);
        //}

        //protected virtual async Task<bool> InPreEnrollmentPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InPreEnrollmentPeriod(term);
        //}

        #endregion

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
