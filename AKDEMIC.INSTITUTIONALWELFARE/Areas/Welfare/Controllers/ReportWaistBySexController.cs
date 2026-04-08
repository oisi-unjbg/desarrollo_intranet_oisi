using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.NUTRITION)]
    [Area("Welfare")]
    [Route("welfare/reporte_cintura")]
    public class ReportWaistBySexController : BaseController
    {
        private readonly INutritionalRecordService _nutritionalRecordService;

        public ReportWaistBySexController(
            IDataTablesService dataTablesService,
            INutritionalRecordService nutritionalRecordService
            ) : base(dataTablesService)
        {
            _nutritionalRecordService = nutritionalRecordService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de cintura de los estudiantes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el reporte por filtros del tamaño de cintura
        /// </summary>
        /// <param name="n_minimo">minimo de cintura</param>
        /// <param name="n_maximo">maximo de cintura</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{n_minimo}/{n_maximo}")]
        public async Task<IActionResult> GetReportWaist(decimal n_minimo, decimal n_maximo)
        {
            var result = await _nutritionalRecordService.GetReportWaist(n_minimo, n_maximo);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del reporte del tamaño del brazo segun los filtros
        /// </summary>
        /// <param name="n_minimo">minimo de brazo</param>
        /// <param name="n_maximo">maximo de brazo</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("detalle")]
        public async Task<IActionResult> GetReportArmsDetails(decimal n_minimo = -1, decimal n_maximo = -1)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nutritionalRecordService.GetDatatableArmsDetail(parameters, n_minimo, n_maximo);
            return Ok(result);
        }
    }
}
