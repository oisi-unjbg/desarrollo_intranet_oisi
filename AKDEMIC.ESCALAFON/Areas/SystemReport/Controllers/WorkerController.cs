using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/trabajadores")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class WorkerController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public WorkerController(
            IDataTablesService dataTablesService,
            IUserService userService,
            ITeacherService teacherService
        ) : base(dataTablesService, userService)
        {
            _teacherService = teacherService;
        }

        /// <summary>
        /// Obtiene la vista inicial de reporte de trabajadores
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// obtiene una lista de los docentes mayores de 70 años
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("docentes/datatable/get")]
        public async Task<IActionResult> GetTeachersDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetOlderTeacherDatatable(sentParameters);

            return Ok(result);
        }

        /// <summary>
        /// obtiene una lista de los usuarios administrativos mayores de 70 años
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("administrativos/datatable/get")]
        public async Task<IActionResult> GetAdministrativesDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetOlderAdministrativeDatatable(sentParameters);

            return Ok(result);
        }
    }
}
