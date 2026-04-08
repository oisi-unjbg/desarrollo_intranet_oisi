using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT)]
    [Area("ProcurementsOffice")]
    [Route("oficinaadquisicion/usuarios")]
    public class UserController : Controller
    {
        private readonly ISelect2Service _select2Service;
        private readonly IUserService _userService;

        public UserController(ISelect2Service select2Service, IUserService userService)
        {
            _select2Service = select2Service;
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("select2/get")]
        public async Task<IActionResult> GetUsersSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _userService.GetUsersSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(users);
        }
    }
}