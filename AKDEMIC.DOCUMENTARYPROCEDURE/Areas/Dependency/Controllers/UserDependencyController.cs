using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/dependencias/usuarios")]
    public class UserDependencyController : BaseController
    {
        private readonly IUserDependencyService _userDependencyService;

        public UserDependencyController(UserManager<ApplicationUser> userManager, IUserDependencyService userDependencyService) : base(userManager)
        {
            _userDependencyService = userDependencyService;
        }

        /// <summary>
        /// Obtiene el listado de dependencias asociadas al usuario logueado
        /// </summary>
        /// <returns>Listado de dependencias</returns>
        [Route("usuarios/get")]
        public async Task<IActionResult> GetUserDependenciesByUser()
        {
            var userId = _userManager.GetUserId(User);
            var result = await _userDependencyService.GetUserDependenciesByUser(userId);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencias asociadas al usuario logueado para ser usado en select
        /// </summary>
        /// <returns>Listado de dependencias</returns>
        [Route("usuarios/select2/get")]
        public async Task<IActionResult> GetSelect2UserDependenciesByUser()
        {
            var userId = _userManager.GetUserId(User);
            var data = await _userDependencyService.GetUserDependenciesByUser(userId);
            var result = data.Select(x => new {
                id = x.DependencyId,
                text = x.Dependency.Name
            }).ToList();
            return Ok(new {
                items = result
            });
        }
    }
}
