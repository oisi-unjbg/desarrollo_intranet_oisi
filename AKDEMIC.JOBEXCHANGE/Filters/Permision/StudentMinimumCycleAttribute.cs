// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.JOBEXCHANGE.Filters.Permision
{
    public class StudentMinimumCycleAttribute : TypeFilterAttribute
    {
        public StudentMinimumCycleAttribute() : base(typeof(StudentMinimumCycleAttributeImp)) { }

        private class StudentMinimumCycleAttributeImp : IAsyncActionFilter
        {
            private readonly AkdemicContext _context;
            protected readonly string _userId;
            protected readonly ClaimsPrincipal _principal;
            public StudentMinimumCycleAttributeImp(
                    AkdemicContext context,
                    IHttpContextAccessor httpContextAccessor,
                    UserManager<ApplicationUser> userManager
                )
            {
                _userId = userManager.GetUserId(httpContextAccessor.HttpContext.User);
                _principal = httpContextAccessor.HttpContext.User;
                _context = context;
            }

            public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
            {
                var anyPending = false;

                if (_principal.IsInRole(ConstantHelpers.ROLES.STUDENTS))
                {
                    if (context.Controller.GetType() != typeof(AKDEMIC.JOBEXCHANGE.Controllers.JsonController) &&
                        context.Controller.GetType() != typeof(AKDEMIC.JOBEXCHANGE.Controllers.StudentGraduatedStaticSurveyController))
                    {
                        if (!anyPending)
                        {
                            var configuration = await _context.Configurations.Where(x => x.Key == ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE).FirstOrDefaultAsync();

                            if (configuration == null)
                            {
                                configuration = new ENTITIES.Models.Configuration
                                {
                                    Key = ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE,
                                    Value = ConstantHelpers.Configuration.JobExchangeManagement.DEFAULT_VALUES[ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE]
                                };
                            }

                            int minimunCycle = Convert.ToInt32(configuration.Value);

                            var student = await _context.Students.Where(x => x.UserId == _userId).FirstOrDefaultAsync();

                            if (student.CurrentAcademicYear < minimunCycle)
                            {
                                context.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "Account" }, { "action", "Logout" } });
                                anyPending = true;

                            }
                        }
                    }
                }
                if (anyPending)
                {
                    var result = next();
                }
                else
                {
                    var result = await next();
                }
            }
        }
    }
}
