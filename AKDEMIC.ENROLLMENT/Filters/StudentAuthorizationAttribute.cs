using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Filters
{
    public class StudentAuthorizationAttribute : TypeFilterAttribute
    {
        public StudentAuthorizationAttribute() : base(typeof(StudentAuthorizationAttributeImp)) { }

        private class StudentAuthorizationAttributeImp : IAsyncActionFilter
        {
            private readonly AkdemicContext _context;
            private readonly IConfigurationService _configurationService;
            protected readonly string _userId;
            protected readonly ClaimsPrincipal _principal;
            public StudentAuthorizationAttributeImp(
                    AkdemicContext context,
                    IConfigurationService configurationService,
                    IHttpContextAccessor httpContextAccessor,
                    UserManager<ApplicationUser> userManager
                )
            {
                _userId = userManager.GetUserId(httpContextAccessor.HttpContext.User);
                _principal = httpContextAccessor.HttpContext.User;
                _context = context;
                _configurationService = configurationService;
            }

            public async Task OnActionExecutionAsync(ActionExecutingContext context,
                                                   ActionExecutionDelegate next)
            {
                if (
                    _principal.IsInRole(ConstantHelpers.ROLES.STUDENTS)
                    )
                {
                    if (
                        context.Controller.GetType() != typeof(AKDEMIC.ENROLLMENT.Controllers.JsonController) &&
                        context.Controller.GetType() != typeof(AKDEMIC.ENROLLMENT.Controllers.PasswordChangeController) &&
                        context.Controller.GetType() != typeof(AKDEMIC.ENROLLMENT.Areas.Student.Controllers.StudentPortfolioController)
                        )
                    {
                        bool.TryParse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.REQUIRED_STUDENT_PORTFOLIO), out var requiredStudentPortfolio);
                        if (requiredStudentPortfolio)
                        {
                            var student = await _context.Students.Where(x => x.UserId == _userId && x.Status == ConstantHelpers.Student.States.ENTRANT).FirstOrDefaultAsync();
                            if (student != null)
                            {
                                var portfolioTypes = await _context.StudentPortfolioTypes.Where(x => x.CanUploadStudent)
                               .Select(x => new
                               {
                                   x.Id,
                                   HasFile = x.StudentPortfolios.Any(y => y.StudentId == student.Id)
                               })
                               .ToListAsync();

                                if (!portfolioTypes.Any(x => x.HasFile))
                                {
                                    context.Result = new RedirectToRouteResult(new RouteValueDictionary { { "area", "Student" }, { "controller", "StudentPortfolio" }, { "action", "Index" } });
                                    return;
                                }
                            }
                        }
                    }
                }

                var result = await next();
            }
        }
    }
}
