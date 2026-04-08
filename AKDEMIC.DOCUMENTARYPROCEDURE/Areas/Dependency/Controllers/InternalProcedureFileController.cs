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
    [Route("dependencia/tramites/internos/archivos")]
    public class InternalProcedureFileController : Controller
    {
        private readonly IInternalProcedureFileService _internalProcedureFileService;

        public InternalProcedureFileController(IInternalProcedureFileService internalProcedureFileService)
        {
            _internalProcedureFileService = internalProcedureFileService;
        }

        /// <summary>
        /// Método para obtener el listado de archivos de un trámite interno
        /// </summary>
        /// <param name="ipid">Identificador del trámite interno</param>
        /// <returns>Listado de archivos de un trámite interno</returns>
        [HttpGet("{ipid}/get")]
        public async Task<IActionResult> GetInternalProcedureFilesByInternalProcedure(Guid ipid)
        {
            var result = await _internalProcedureFileService.GetInternalProcedureFilesByInternalProcedure(ipid);

            return Ok(result);
        }
    }
}
