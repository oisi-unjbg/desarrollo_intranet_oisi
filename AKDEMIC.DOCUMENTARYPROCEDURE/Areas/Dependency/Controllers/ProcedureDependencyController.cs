using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/tramites/dependencias")]
    public class ProcedureDependencyController : Controller
    {
        private readonly IProcedureDependencyService _procedureDependencyService;

        public ProcedureDependencyController(IProcedureDependencyService procedureDependencyService)
        {
            _procedureDependencyService = procedureDependencyService;
        }

        /// <summary>
        /// Método para obtener el listado de dependencias asociadas a trámites
        /// </summary>
        /// <returns>Listado de dependencias</returns>
        [Route("activos/get")]
        public async Task<IActionResult> GetActiveProcedureDependencies()
        {
            var result = await _procedureDependencyService.GetActiveProcedureDependencies();

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de dependencias asociadas a un trámite
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Listado de dependencias</returns>
        [Route("{pid}/get")]
        public async Task<IActionResult> GetProcedureDependenciesByProcedure(Guid pid)
        {
            var result = await _procedureDependencyService.GetProcedureDependenciesByProcedure(pid);

            return Ok(result);
        }
    }
}
