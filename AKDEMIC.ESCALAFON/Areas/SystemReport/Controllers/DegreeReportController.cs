

using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/grados-academicos")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class DegreeReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IWorkerMasterDegreeService _workerMasterDegreeService;
        private readonly IWorkerDoctoralDegreeService _workerDoctoralDegreeService;

        public DegreeReportController(
            IDataTablesService dataTablesService,
            IUserService userService,
            IWorkerMasterDegreeService workerMasterDegreeService,
            IWorkerDoctoralDegreeService workerDoctoralDegreeService
            )
        {
            _dataTablesService = dataTablesService;
            _userService = userService;
            _workerMasterDegreeService = workerMasterDegreeService;
            _workerDoctoralDegreeService = workerDoctoralDegreeService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de grados academicos de los usuarios
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
            => View();


        /// <summary>
        /// Obtiene la tabla según el tipo de estudio escogido Maestria/Doctorado
        /// </summary>
        /// <param name="type">Identificador del tipo de estudio Maestria/Doctroado</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("get-datatable")]
        public async Task<IActionResult> Get(byte type, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            if(type == 1)
            {
                var result = await _userService.GetUserWithMasterDegreeDatatable(parameters, searchValue);
                return Ok(result);
            } 
            else 
            {
                var result = await _userService.GetUserWithDoctoralDegreeDatatable(parameters, searchValue);
                return Ok(result);
            }
        }

        /// <summary>
        /// Obtiene la lista de estudios que tiene el usuario por tipo de estudio Maestria/Doctorado
        /// </summary>
        /// <param name="type">Identificador del tipo de estudio Maestria/Doctroado</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("detalles/datatable")]
        public async Task<IActionResult> GetDetailsUsers(byte type , string userId)
        {
            if (type == 1)
            {
                var paginationParameter = GetDataTablePaginationParameter();
                var pagedList = await _workerMasterDegreeService.GetWorkerMasterDegreesByPaginationParameters(userId, paginationParameter);
                var filterRecords = await _workerMasterDegreeService.GetWorkerMasterDegreesQuantity(userId);
                var result = GetDataTablePaginationObject(filterRecords, pagedList);
                return Ok(result);
            }
            else
            {
                var paginationParameter = GetDataTablePaginationParameter();
                var pagedList = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesByPaginationParameters(userId, paginationParameter);
                var filterRecords = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesQuantity(userId);
                var result = GetDataTablePaginationObject(filterRecords, pagedList);
                return Ok(result);
            }
        }
    }
}
