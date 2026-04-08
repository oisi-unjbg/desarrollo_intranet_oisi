using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("tramites/internos")]
    public class InternalProcedureController : Controller
    {
        private readonly IInternalProcedureService _internalProcedureService;

        public InternalProcedureController(IInternalProcedureService internalProcedureService)
        {
            _internalProcedureService = internalProcedureService;
        }


        /// <summary>
        /// Obtiene los trámites hijos de un trámite externo
        /// </summary>
        /// <param name="uepid">Identificador del trámite externo</param>
        /// <returns>Listado de los trámites hijos</returns>
        [HttpGet("tramites/externos/usuarios/{uepid}/hijos/get")]
        public async Task<IActionResult> GetChildInternalProceduresByUserExternalProcedure(Guid uepid)
        {
            var result = await _internalProcedureService.GetChildInternalProceduresByUserExternalProcedure(uepid);

            return Ok(result);
        }
    }
}
