using AKDEMIC.CORE.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize]
    [Route("inicio")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            
            return View();
        }
    }
}
