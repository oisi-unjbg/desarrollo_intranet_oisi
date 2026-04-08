using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class UserReportController : BaseController
    {
        private readonly IScaleResolutionService _scaleResolutionService;

        public UserReportController(
            IDataTablesService dataTablesService,
            IUserService userService,
            IScaleResolutionService scaleResolutionService
        ) :base(dataTablesService, userService)
        {
            _scaleResolutionService = scaleResolutionService;
        }

        /// <summary>
        /// Obtiene la vista inicial de reporte de usuarios
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la lista de contratos que tiene un usuario
        /// </summary>
        /// <param name="userId">Identificador de usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetUserReport(string userId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleResolutionService.GetAllUserReportDatatable(sentParameters, userId);

            return Ok(result);
        }
    }
}
