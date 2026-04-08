using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("tramites/requisitos")]
    public class ProcedureRequirementController : Controller
    {
        private readonly IProcedureRequirementService _procedureRequirementService;

        public ProcedureRequirementController(IProcedureRequirementService procedureRequirementService)
        {
            _procedureRequirementService = procedureRequirementService;
        }

        /// <summary>
        /// Método para obtener el listado de requerimientos de un trámite de usuario
        /// </summary>
        /// <param name="upid">Identificador del trámite de usuario</param>
        /// <returns>Listado de requerimientos</returns>
        [Route("tramites/usuarios/{upid}/get")]
        public async Task<IActionResult> GetProcedureRequirementsByUserProcedure(Guid upid)
        {
            var result = await _procedureRequirementService.GetProcedureRequirementsByUserProcedure(upid);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de requerimientos de un expediente
        /// </summary>
        /// <param name="uprid">identificador del expediente</param>
        /// <returns>Listado de requerimientos</returns>
        [Route("tramites/usuarios/expedientes/{uprid}/get")]
        public async Task<IActionResult> GetProcedureRequirementsByUserProcedureRecord(Guid uprid)
        {
            var result = await _procedureRequirementService.GetProcedureRequirementsByUserProcedureRecord(uprid);

            return Ok(result);
        }
    }
}
