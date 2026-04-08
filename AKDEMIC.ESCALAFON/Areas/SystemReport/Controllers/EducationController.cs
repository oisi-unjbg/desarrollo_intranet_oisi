using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/educacion")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class EducationController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWorkerTrainingService _workerTrainingService;
        private readonly IUserService _userService;

        public EducationController(
            IDataTablesService dataTablesService,
            IWorkerTrainingService workerTrainingService,
            IUserService userService
            )
        {
            _dataTablesService = dataTablesService;
            _workerTrainingService = workerTrainingService;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene la vista inicial de capacitaciones
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("capacitaciones")]
        public IActionResult Training()
            => View();

        /// <summary>
        /// Obtiene una lista de los usuarios que tienen capacitacioens
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("capacitaciones/usuarios/get")]
        public async Task<IActionResult> GetWorkerTrainingReport(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var users = await _userService.GetUsersWithTrainingDatatable(parameters, searchValue);
            return Ok(users);
        }

        /// <summary>
        /// Obtiene una lista de las capacitaciones que tiene un usuario en especifico
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("capacitaciones/detalles/get")]
        public async Task<IActionResult> GetWorkerTrainingDetail(string userId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerTrainingService.GetWorkerTrainingDatatble(parameters, userId, null);
            return Ok(result);
        }
    }
}
