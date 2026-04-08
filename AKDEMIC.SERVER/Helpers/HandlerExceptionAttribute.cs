using System;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AKDEMIC.SERVER.Helpers
{
    public class HandlerExceptionAttribute : ExceptionFilterAttribute
    {
        public Type Type { get; set; }
        public HttpStatusCode Status { get; set; }

        public override void OnException(ExceptionContext context)
        {
            var ex = context.Exception;
            if (ex.GetType() == typeof(ArgumentNullException))
            {
                context.Result = new BadRequestObjectResult(new { Error = context });
            }
        }
    }
}
