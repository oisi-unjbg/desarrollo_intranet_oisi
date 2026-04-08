using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/tramites")]
    public class ProcedureController : Controller
    {
        private readonly IProcedureService _procedureService;

        public ProcedureController(IProcedureService procedureService)
        {
            _procedureService = procedureService;
        }

        /// <summary>
        /// Método para obtener el listado de procedimientos
        /// </summary>
        /// <returns>Listado de procedimientos</returns>
        [Route("get")]
        public async Task<IActionResult> GetProcedures()
        {
            var result = await _procedureService.GetProcedures();

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de procedimientos para ser usado en select
        /// </summary>
        /// <param name="term">Texto de búsqueda</param>
        /// <returns>Listado de procedimientos</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetProcedureSelect2(string term)
        {
            var procedures = await _procedureService.GetProcedures();
            string[] termSplits = null;
            List<object> result = new List<object>();

            if (!string.IsNullOrEmpty(term))
            {
                termSplits = term.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            }

            foreach (var procedure in procedures)
            {
                if (termSplits != null)
                {
                    for (var i = 0; i < termSplits.Length; i++)
                    {
                        var termSplit = termSplits[i];

                        if (procedure.Name.Contains(termSplit))
                        {
                            result.Add(new
                            {
                                id = procedure.Id,
                                text = procedure.Name
                            });
                        }
                    }
                }
                else
                {
                    result.Add(new
                    {
                        id = procedure.Id,
                        text = procedure.Name
                    });
                }
            }

            return Ok(new
            {
                results = result
            });
        }
    }
}
