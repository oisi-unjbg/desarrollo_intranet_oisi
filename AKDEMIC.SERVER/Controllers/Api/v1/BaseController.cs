using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using OpenIddict.Core;
using OpenIddict.EntityFrameworkCore.Models;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVER.Services;

namespace AKDEMIC.SERVER.Controllers.Api.v1
{
    public class BaseController : Controller
    {
        protected readonly AkdemicContext context;
        protected readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<ApplicationRole> roleManager;
        //protected readonly OpenIddictApplicationManager<OpenIddictApplication> applicationOidcManager;
        protected readonly IWebHostEnvironment hostingEnvironment;
        protected Task<ApplicationUser> GetCurrentUserAsync() => userManager.GetUserAsync(HttpContext.User);

        protected BaseController(AkdemicContext _context)
        {
            context = _context;
        }

        protected BaseController(AkdemicContext _context,
            UserManager<ApplicationUser> _userManager)
        {
            context = _context;
            userManager = _userManager;
        }

        protected BaseController(AkdemicContext _context,
            RoleManager<ApplicationRole> _roleManager,
            UserManager<ApplicationUser> _userManager)
        {
            context = _context;
            userManager = _userManager;
            roleManager = _roleManager;
        }

        protected BaseController(AkdemicContext _context,
            UserManager<ApplicationUser> _userManager,
            IWebHostEnvironment _hostingEnvironment)
        {
            context = _context;
            userManager = _userManager;
            hostingEnvironment = _hostingEnvironment;
        }

        //protected BaseController(AkdemicContext _context,
        //    UserManager<ApplicationUser> _userManager,
        //    //OpenIddictApplicationManager<OpenIddictApplication> _applicationOidcManager,
        //    IWebHostEnvironment _hostingEnvironment)
        //{
        //    context = _context;
        //    userManager = _userManager;
        //    hostingEnvironment = _hostingEnvironment;
        //    //applicationOidcManager = _applicationOidcManager;
        //}
    }
}
