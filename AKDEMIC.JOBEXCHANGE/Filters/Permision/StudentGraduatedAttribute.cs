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
    public class StudentGraduatedAttribute : TypeFilterAttribute
    {
        public StudentGraduatedAttribute() : base(typeof(StudentGraduatedAttributeImp)) { }

        private class StudentGraduatedAttributeImp : IAsyncActionFilter
        {
            private readonly AkdemicContext _context;
            protected readonly string _userId;
            protected readonly ClaimsPrincipal _principal;
            public StudentGraduatedAttributeImp(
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
