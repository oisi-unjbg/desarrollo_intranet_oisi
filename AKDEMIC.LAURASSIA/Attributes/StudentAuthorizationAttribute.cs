// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Attributes
{
    public class StudentAuthorizationAttribute : TypeFilterAttribute
    {
        public StudentAuthorizationAttribute() : base(typeof(StudentAuthorizationAttributeImp)) { }

        private class StudentAuthorizationAttributeImp : IAsyncActionFilter
        {
            protected readonly string _userId;
            private readonly AkdemicContext _context;
            protected readonly ClaimsPrincipal _principal;
            public StudentAuthorizationAttributeImp(AkdemicContext context, IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager)
            {
                _userId = userManager.GetUserId(httpContextAccessor.HttpContext.User);
                _principal = httpContextAccessor.HttpContext.User;
                _context = context;
            }

            public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
            {
                var anyPending = false;

                if (DateTime.UtcNow < AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.BlockDateTimeUTC)
                {
                    if (context.Controller.GetType() == typeof(AKDEMIC.LAURASSIA.Controllers.Web.Course.EvaluationsController))
                    {
                        context.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                        {
                            action = "Index",
                            controller = "Home"
                        }));
                        return;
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

            private void SweetMessage(MessageType error, object p1, object p2)
            {
                throw new NotImplementedException();
            }
        }
    }
}
