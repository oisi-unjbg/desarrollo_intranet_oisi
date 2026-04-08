using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/tramites/usuarios/derivaciones/archivos")]
    public class UserProcedureDerivationFileController : Controller
    {
        private readonly IUserProcedureDerivationFileService _userProcedureDerivationFileService;

        public UserProcedureDerivationFileController(IUserProcedureDerivationFileService userProcedureDerivationFileService)
        {
            _userProcedureDerivationFileService = userProcedureDerivationFileService;
        }

        /// <summary>
        /// Obtiene el listado de archivos de las derivaciones del trámite
        /// </summary>
        /// <param name="upid">Identificador del trámite del usuario</param>
        /// <returns>Listado de archivos</returns>
        [Route("{upid}/get")]
        public async Task<IActionResult> GetUserProcedureDerivationFilesByUserProcedure(Guid upid)
        {
            var result = await _userProcedureDerivationFileService.GetUserProcedureDerivationFilesByUserProcedurept2(upid);

            return Ok(result);
        }
    }
}
