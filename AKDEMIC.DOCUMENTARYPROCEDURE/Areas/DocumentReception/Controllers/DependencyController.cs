using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("DocumentReception")]
    [Route("mesa-partes/dependencias")]
    public class DependencyController : Controller
    {
        private readonly ISelect2Service _select2Service;
        private readonly IDependencyService _dependencyService;
        private readonly IConfigurationService _configurationService;

        public DependencyController(ISelect2Service select2Service, IDependencyService dependencyService, IConfigurationService configurationService) : base()
        {
            _select2Service = select2Service;
            _dependencyService = dependencyService;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <returns>Listado de dependencias</returns>
        [Route("get")]
        public async Task<IActionResult> GetDependencies()
        {
            var result = await _dependencyService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de dependencias para ser usado en select
        /// </summary>
        /// <param name="searchValue"></param>
        /// <returns>Listado de dependencias</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetDependenciesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }
    }
}
