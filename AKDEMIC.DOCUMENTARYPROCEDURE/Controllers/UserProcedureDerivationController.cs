using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("tramites/usuarios/derivaciones")]
    public class UserProcedureDerivationController : Controller
    {
        private readonly IUserProcedureDerivationService _userProcedureDerivationService;

        public UserProcedureDerivationController(IUserProcedureDerivationService userProcedureDerivationService)
        {
            _userProcedureDerivationService = userProcedureDerivationService;
        }

        /// <summary>
        /// Obtiene el listado de derivaciones de los trámites de usuario
        /// </summary>
        /// <param name="upid">Identificador del trámite de usuario</param>
        /// <returns></returns>
        [Route("{upid}/get")]
        public async Task<IActionResult> GetUserProcedureDerivationByUserProcedure(Guid upid)
        {
            var result = await _userProcedureDerivationService.GetUserProcedureDerivationsByUserProcedure(upid);

            return Ok(result);
        }
    }
}
