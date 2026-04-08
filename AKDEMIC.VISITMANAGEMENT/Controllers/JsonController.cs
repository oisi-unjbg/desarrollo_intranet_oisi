using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.VISITMANAGEMENT.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        private readonly IUserService _userService;
        private readonly ISelect2Service _select2Service;

        public JsonController(IDependencyService dependencyService,IUserService userService,ISelect2Service select2Service)
        {
            _dependencyService = dependencyService;
            _userService = userService;
            _select2Service = select2Service;
        }

        [HttpGet("get/dependencias")]
        public async Task<IActionResult> GetDependencies()
            => Ok(await _dependencyService.GetAllAsSelect2ClientSide());

        [HttpGet("get/usuarios-dependencia")]
        public async Task<IActionResult> GetUsersByDependency(Guid dependencyId,string search)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetUsersByDependencyIdSelect2(parameters, dependencyId, search);
            return Ok(result);
        }

        [HttpGet("get/jefe-dependencia")]
        public async Task<IActionResult> GetDependencyChief(Guid dependencyId)
        {
            var dependency = await _dependencyService.Get(dependencyId);
            var user = await _userService.Get(dependency.UserId);
            var result = new
            {
                userId = user?.Id,
                userName = user?.FullName
            };

            return Ok(result);
        }
    }
}