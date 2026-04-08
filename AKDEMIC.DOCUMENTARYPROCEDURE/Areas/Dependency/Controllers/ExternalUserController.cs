using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/usuarios/externos")]
    public class ExternalUserController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IDependencyService _dependencyService;
        private readonly IExternalUserService _externalUserService;

        public ExternalUserController(
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IDependencyService dependencyService,
            IExternalUserService externalUserService
        ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _dependencyService = dependencyService;
            _externalUserService = externalUserService;
        }

        /// <summary>
        /// Obtiene el listado de usuarios externos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("get")]
        public async Task<IActionResult> GetExternalUsers()
        {
            var result = await _externalUserService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de usuarios externos para ser usado en select2 server-side
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/externos/usuarios/select2/get")]
        public async Task<IActionResult> GetExternalProcedureDependenciesSelect2(string searchValue)
        {
            var user = await _userManager.GetUserAsync(User);
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _externalUserService.GetUserExternalProcedureExternalUsersSelect2(requestParameters, user.Id, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }
    }
}
