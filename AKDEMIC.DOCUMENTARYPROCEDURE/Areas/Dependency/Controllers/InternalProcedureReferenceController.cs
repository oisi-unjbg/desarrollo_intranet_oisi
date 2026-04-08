using System;
using System.Threading.Tasks;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.OFFICE)]
    [Area("Dependency")]
    [Route("dependencia/tramites/internos/referencias")]
    public class InternalProcedureReferenceController : Controller
    {
        private readonly IInternalProcedureReferenceService _internalProcedureReferenceService;

        public InternalProcedureReferenceController(IInternalProcedureReferenceService internalProcedureReferenceService)
        {
            _internalProcedureReferenceService = internalProcedureReferenceService;
        }

        /// <summary>
        /// Método para obtener el listado de referencias del trámite interno
        /// </summary>
        /// <param name="ipid">Identificador del trámite interno</param>
        /// <returns>Listado de referencias del trámite interno</returns>
        [HttpGet("{ipid}/get")]
        public async Task<IActionResult> GetInternalProcedureReferencesByInternalProcedure(Guid ipid)
        {
            var result = await _internalProcedureReferenceService.GetInternalProcedureReferencesByInternalProcedure(ipid);

            return Ok(result);
        }
    }
}
