using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/roles")]
    [Authorize]
    public class RolesController : Controller
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        /// <summary>
        /// Obtiene los roles para el sistema de tutoría
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _roleService.GetAll();
            var result = data
                .Where(x => x.Name == ConstantHelpers.ROLES.TUTORING_STUDENT||
                            x.Name == ConstantHelpers.ROLES.TUTOR ||
                            x.Name == ConstantHelpers.ROLES.TUTORING_COORDINATOR)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();
            return Ok(new { items = result });
        }
    }
}
