using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/clasificadores")]
    public class ClassifierController : Controller
    {
        private readonly ISelect2Service _select2Service;
        private readonly IClassifierService _classifierService;

        public ClassifierController(ISelect2Service select2Service, IClassifierService classifierService)
        {
            _select2Service = select2Service;
            _classifierService = classifierService;
        }

        /// <summary>
        /// Método para obtener los clasificadores 
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok con la información de los clasificadores</returns>
        [Route("get")]
        public async Task<IActionResult> GetClassifiers(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _classifierService.GetClassifiers();

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de clasificadores para ser usado en select2
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok con la información de los clasificadores</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetClassifiersSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _classifierService.GetClassifiersSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }
    }
}
