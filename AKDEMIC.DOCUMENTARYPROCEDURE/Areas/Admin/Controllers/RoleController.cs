using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    public class RoleController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IRoleService _roleService;

        public RoleController(IDataTablesService dataTablesService, IRoleService roleService)
        {
            _dataTablesService = dataTablesService;
            _roleService = roleService;
        }

        /// <summary>
        /// Obtiene el listado de roles en base a los siguientes parámetros
        /// </summary>
        /// <param name="pid">Identificador del procedimiento</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns></returns>
        [Route("tramites/{pid}/datatable/get")]
        public async Task<IActionResult> GetProcedureRolesDatatable(Guid pid, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _roleService.GetProcedureRolesDatatable(sentParameters, pid, searchValue);

            return Ok(result);
        }
    }
}
