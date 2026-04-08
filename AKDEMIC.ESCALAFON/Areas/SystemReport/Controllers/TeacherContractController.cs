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
    [Route("reportes/docentes-contratos-por-años")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class TeacherContractController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public TeacherContractController(
            IDataTablesService dataTablesService,
            IUserService userService,
            ITeacherService teacherService
        ) : base(dataTablesService, userService)
        {
            _teacherService = teacherService;
        }

        /// <summary>
        /// Obtiene Vista inicial del reporte de docente contrato por años
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los docentes que que tienen contrato por filtros
        /// </summary>
        /// <param name="year">Año</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetTeachersContract(int year, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeacherContractsDatatable(sentParameters,year, searchValue);
            return Ok(result);
        }
    }
}
