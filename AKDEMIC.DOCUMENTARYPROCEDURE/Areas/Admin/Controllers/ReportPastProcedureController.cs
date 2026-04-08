using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites-pasados")]
    public class ReportPastProcedureController : Controller
    {
        private readonly IUserInternalProcedureService _userInternalProcedureService;
        private readonly IDataTablesService _dataTablesService;

        public ReportPastProcedureController(
            IUserInternalProcedureService userInternalProcedureService,
            IDataTablesService dataTablesService)
        {
            _userInternalProcedureService = userInternalProcedureService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista donde se listan los trámites pasados
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de trámites pasados en base a los siguientes parámetros
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userInternalProcedureService.GetPastProcedure(sentParameters, search);
            return Ok(result);
        }
    }
}
