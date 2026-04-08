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
    [Route("admin/tramites/externos/usuarios")]
    public class UserExternalProcedureController : Controller
    {
        private readonly IUserExternalProcedureService _userExternalProcedureService;

        public UserExternalProcedureController(IUserExternalProcedureService userExternalProcedureService)
        {
            _userExternalProcedureService = userExternalProcedureService;
        }

        /// <summary>
        /// OBtiene el listado de usuarios externos en base a los siguientes parámetros
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un OK</returns>
        [Route("dependencias/{did}/get")]
        public async Task<IActionResult> GetUserExternalProceduresByDependency(Guid did)
        {
            var userExternalProcedures = await _userExternalProcedureService.GetUserExternalProceduresByDependency(did);

            return Ok(userExternalProcedures);
        }
    }
}
