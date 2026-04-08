using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Filters.Permision;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [StudentMinimumCycleAttribute(Order = 0)]
    [StudentGraduatedAttribute(Order = 1)]
    public class BaseController : Controller
    {
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IConfiguration _configuration;
        protected readonly ITermService _termService;
        protected readonly IUserService _userService;
        protected readonly IRoleService _roleService;
        protected readonly ICoordinatorCareerService _coordinatorCareerService;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected Task<ApplicationUser> GetCurrentUserAsync() => _userManager.GetUserAsync(User);
        protected const string DataTableBaseOrder = Helpers.ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;
        protected BaseController() { }

        protected BaseController(IConfiguration configuration, UserManager<ApplicationUser> userManager, IUserService userService)
        {
            _configuration = configuration;
            _userManager = userManager;
            _userService = userService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, ICoordinatorCareerService coordinatorCareerService, ICloudStorageService cloudStorageService)
        {
            _userManager = userManager;
            _coordinatorCareerService = coordinatorCareerService;
            _cloudStorageService = cloudStorageService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService, ICoordinatorCareerService coordinatorCareerService)
        {
            _userManager = userManager;
            _userService = userService;
            _coordinatorCareerService = coordinatorCareerService;
        }

        protected BaseController(IConfiguration configuration, UserManager<ApplicationUser> userManager, IUserService userService, IRoleService roleService)
        {
            _configuration = configuration;
            _userManager = userManager;
            _userService = userService;
            _roleService = roleService;
        }

        protected BaseController(IConfiguration configuration, UserManager<ApplicationUser> userManager, IUserService userService, IRoleService roleService, ICoordinatorCareerService coordinatorCareerService)
        {
            _configuration = configuration;
            _userManager = userManager;
            _userService = userService;
            _roleService = roleService;
            _coordinatorCareerService = coordinatorCareerService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService)
        {
            _userManager = userManager;
            _userService = userService;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService, ITermService termService)
        {
            _userManager = userManager;
            _userService = userService;
            _termService = termService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService, ITermService termService, ICoordinatorCareerService coordinatorCareerService)
        {
            _userManager = userManager;
            _userService = userService;
            _termService = termService;
            _coordinatorCareerService = coordinatorCareerService;
        }
        protected BaseController(ITermService termService)
        {
            _termService = termService;
        }
        protected BaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected BaseController(ICloudStorageService cloudStorageService)
        {
            _cloudStorageService = cloudStorageService;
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

        public BaseController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        protected BaseController(UserManager<ApplicationUser> userManager, ICloudStorageService cloudStorageService)
        {
            _userManager = userManager;
            _cloudStorageService = cloudStorageService;
        }
        protected BaseController(UserManager<ApplicationUser> userManager, IUserService userService, IRoleService roleService, ICloudStorageService cloudStorageService)
        {
            _userManager = userManager;
            _userService = userService;
            _roleService = roleService;
            _cloudStorageService = cloudStorageService;
        }

        public BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public BaseController(UserManager<ApplicationUser> userManager, IRoleService roleService)
        {
            _userManager = userManager;
            _roleService = roleService;
        }

        protected async Task<Term> GetActiveTerm() => await _termService.GetActiveTerm();
        protected async Task<bool> InPreEnrollmentPeriod(Guid termId)
        {
            Term term = await _termService.Get(termId);
            return InPreEnrollmentPeriod(term);
        }
        protected async Task<bool> InEnrollmentPeriod(Guid termId)
        {
            Term term = await _termService.Get(termId);
            return InEnrollmentPeriod(term);
        }
        protected async Task<bool> InPreClassesPeriod(Guid termId)
        {
            Term term = await _termService.Get(termId);
            return InPreClassesPeriod(term);
        }
        protected async Task<bool> InClassesPeriod(Guid termId)
        {
            Term term = await _termService.Get(termId);
            return InClassesPeriod(term);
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
        protected virtual string GetUserId() => _userManager.GetUserId(User);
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

        protected async Task<Tuple<bool, List<Guid>>> VerifyCoordinatorUser()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);
            var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(userId);
            var booleanDecision = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR);
            if (booleanDecision)
            {
                return new Tuple<bool, List<Guid>>(booleanDecision, coordinatorCareer.Select(x => x.CareerId).ToList());
            }
            else
            {
                return new Tuple<bool, List<Guid>>(booleanDecision, null);
            }
        }
    }
}
