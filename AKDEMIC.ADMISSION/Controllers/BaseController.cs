using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;   
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Controllers
{
    public class BaseController : Controller
    {
        //protected readonly AkdemicContext _context;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly RoleManager<ApplicationRole> _roleManager;
        protected readonly ICloudStorageService _cloudStorageService;
        protected readonly IDataTablesService _dataTablesService;
        protected readonly IConfigurationService _configurationService;
        private IDataTablesService dataTablesService;
        protected readonly IOptions<CloudStorageCredentials> _storageCredentials;

        protected BaseController() { }

        public BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }

        //protected BaseController(AkdemicContext context)
        //{
        //    _context = context;
        //}
        
        protected BaseController(IOptions<CloudStorageCredentials> storageCredentials)
        {
            _storageCredentials = storageCredentials;
        }

        protected BaseController(/*AkdemicContext context,*/ UserManager<ApplicationUser> userManager)
        {
            //_context = context;
            _userManager = userManager;
        }
        protected BaseController(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }
        protected BaseController(/*AkdemicContext context,*/ UserManager<ApplicationUser> userManager, IConfigurationService configurationService)
        {
            _configurationService = configurationService;
            _userManager = userManager;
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
        protected BaseController(UserManager<ApplicationUser> userManager, IConfigurationService configurationService,  IDataTablesService dataTablesService)
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
        }
        public BaseController(IConfigurationService configurationService, IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
        }

        public BaseController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService) 
        {
            _userManager = userManager;
            _dataTablesService = dataTablesService;
        }

        protected async Task<string> GetConfigurationValue(string key)
        {
            var configuration = await _configurationService.GetByKey(key);

            if (configuration == null)
            {
                var value = CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key] :
                CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES[key] :
                CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key] :
                CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];

                configuration = new Configuration
                {
                    Key = key,
                    Value = value
                };

                await _configurationService.Insert(configuration);
            }

            return configuration.Value;
        }
        //protected async Task<int> GetIntConfigurationValue(string key)
        //{
        //    var configuration = await _context.Configurations.FirstOrDefaultAsync(x => x.Key == key);

        //    if (configuration == null)
        //    {
        //        configuration = new Configuration
        //        {
        //            Key = key,
        //            Value = CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key]
        //        };

        //        await _context.Configurations.AddAsync(configuration);
        //        await _context.SaveChangesAsync();
        //    }

        //    return int.Parse(configuration.Value);
        //}

        //protected async Task<Term> GetActiveTerm()
        //{
        //    var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);
        //    return term;
        //}

        //protected async Task<ApplicationTerm> GetActiveApplicationTerm()
        //{
        //    ApplicationTerm term = await _context.ApplicationTerms.Include(x => x.Term).FirstOrDefaultAsync(x => x.Status.Equals(CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE));
        //    return term;
        //}

        //protected async Task<Guid?> GetActiveTermId()
        //{
        //    Term term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);
        //    return term?.Id;
        //}

        //protected async Task<Guid?> GetActiveApplicationTermId()
        //{
        //    var applicationTerm = await _context.ApplicationTerms.FirstOrDefaultAsync(x => x.Status.Equals(CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE));
        //    return applicationTerm?.Id;
        //}

        //protected int SaveChanges()
        //{
        //    return _context.SaveChanges(User.Identity.Name);
        //}

        //protected async Task<int> SaveChangesAsync()
        //{
        //    return await _context.SaveChangesAsync(User.Identity.Name);
        //}

        //protected async Task<bool> InPreEnrollmentPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InPreEnrollmentPeriod(term);
        //}

        //protected async Task<bool> InEnrollmentPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InEnrollmentPeriod(term);
        //}

        //protected async Task<bool> InPreClassesPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InPreClassesPeriod(term);
        //}

        //protected async Task<bool> InClassesPeriod(Guid termId)
        //{
        //    var term = await _context.Terms.FindAsync(termId);
        //    return InClassesPeriod(term);
        //}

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
    }
}
