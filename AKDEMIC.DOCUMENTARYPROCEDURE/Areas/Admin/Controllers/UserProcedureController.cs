using System;
using System.Threading.Tasks;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.OFFICE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/usuarios")]
    public class UserProcedureController : Controller
    {
        private readonly IUserProcedureService _userProcedureService;

        public UserProcedureController(IUserProcedureService userProcedureService)
        {
            _userProcedureService = userProcedureService;
        }

        /// <summary>
        /// Obtiene el listado de los usuarios-trámites internos de los usuarios
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [Route("get")]
        public async Task<IActionResult> GetUserProcedures()
        {
            var userProcedures = await _userProcedureService.GetUserProcedures();

            return Ok(userProcedures);
        }

        /// <summary>
        /// Obtiene el listado de los usuarios-trámites internos de los usuarios en base los siguientes parámeotrs
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un Ok</returns>
        [Route("dependencias/{did}/get")]
        public async Task<IActionResult> GetUserProceduresByDependency(Guid did)
        {
            var userProcedures = await _userProcedureService.GetUserProceduresByDependency(did);

            return Ok(userProcedures);
        }

        /// <summary>
        /// Obtiene el listado de usuarios-tramites internos en base a los siguientes parámetros
        /// </summary>
        /// <param name="pid">Identificador del procedimiento</param>
        /// <returns></returns>
        [Route("tramites/{pid}/get")]
        public async Task<IActionResult> GetUserProceduresByProcedure(Guid pid)
        {
            var userProcedures = await _userProcedureService.GetUserProceduresByProcedure(pid);

            return Ok(userProcedures);
        }
    }
}
