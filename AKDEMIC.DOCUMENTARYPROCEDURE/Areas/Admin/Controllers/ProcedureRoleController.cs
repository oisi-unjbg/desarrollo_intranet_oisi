using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/roles")]
    public class ProcedureRoleController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;

        private readonly IProcedureRoleService _procedureRoleService;
        private readonly IRoleService _roleService;

        public ProcedureRoleController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IProcedureRoleService procedureRoleService,
            IRoleService roleService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _procedureRoleService = procedureRoleService;
            _roleService = roleService;
        }

        /// <summary>
        /// Obtiene el listado de los roles para asociar al trámite para ser usado en tablas
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/get")]
        public async Task<IActionResult> GetProcedureRoles(Guid pid, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var roles = new List<string>
            {
                ConstantHelpers.ROLES.STUDENTS,
                ConstantHelpers.ROLES.TEACHERS,
                ConstantHelpers.ROLES.CAREER_DIRECTOR,
                ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR,
                ConstantHelpers.ROLES.DEPENDENCY,   
                ConstantHelpers.ROLES.DEAN,
                ConstantHelpers.ROLES.EXTERNAL_USER
            };

            var result = await _roleService.GetProcedureRolesDatatable(sentParameters, pid, searchValue, roles);
            return Ok(result);
        }


        /// <summary>
        /// Obtiene el listado de los roles asociados al trámite para ser usado en tablas
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/get-asignados")]
        public async Task<IActionResult> GetAssignedProcedureRoles(Guid pid)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _procedureRoleService.GetProcedureRolesAssignedDatatable(sentParameters, pid);

            return Ok(result);
        }

        /// <summary>
        /// Método para editar los roles asignados al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los roles actualizados </param>
        /// <returns>Retora un Ok o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateProcedureRoles(ProcedureRoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var validRoleToProcedure = await _procedureRoleService.ValidRoleToProcedure(model.ProcedureId, model.RoleId);

            if (validRoleToProcedure)
            {
                var result = await _procedureRoleService.ToggleProcedureRole(model.ProcedureId, model.RoleId);
                return Ok(result);
            }

            return BadRequest("El rol no es válido para el trámite.");
        }
    }
}
