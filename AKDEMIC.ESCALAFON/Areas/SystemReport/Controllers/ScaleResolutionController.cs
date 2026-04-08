using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reporte/resolucion-escalafonario")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class ScaleResolutionController : BaseController
    {
        private readonly IScaleResolutionService _scaleResolutionService;
        public ScaleResolutionController(
            IDataTablesService dataTablesService,
            IScaleResolutionService scaleResolutionService
        ) : base(dataTablesService)
        {
            _scaleResolutionService = scaleResolutionService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de docentes que segun los filtros
        /// </summary>
        /// <param name="startDate">Fecha de inicio de la resolucion</param>
        /// <param name="endDate">Fecha de fin de la resolucion</param>
        /// <param name="scaleResolutionTypeId">Identificador Tipo de Resolucion</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("docentes/datatable/get")]
        public async Task<IActionResult> GetTeachers(string search,string startDate, string endDate,Guid? scaleResolutionTypeId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleResolutionService.GetAllTeacherReportDatatable(sentParameters, search, startDate, endDate, scaleResolutionTypeId);
            return Ok(result);
        }
    }
}
