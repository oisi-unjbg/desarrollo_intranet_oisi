using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologicalDiagnosticViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Welfare")]
    [Route("welfare/diagnosticos-psicologicos")]
    public class PsychologicalDiagnosticController : BaseController
    {
        public PsychologicalDiagnosticController(AkdemicContext context) : base(context) { }

        /// <summary>
        /// Obtiene la vista inicial de los diagnosticos psicologicos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la lista de diagnosticos psicologicos
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPsychologicalDiagnostics()
        {
            var result = await _context.PsychologicalDiagnostics
                .Select(x => new
                {
                    id = x.Id,
                    description = x.Description,
                    code = x.Code
                }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion de un diagnostico psicologico en especifico
        /// </summary>
        /// <param name="id">Identificador del diagnoticos</param>
        /// <returns></returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> GetDiagnosticId(Guid id)
        {
            var diagnostic = await _context.PsychologicalDiagnostics.FirstOrDefaultAsync(x => x.Id == id);

            if (diagnostic == null)
                return BadRequest("Sucedio un error");

            var result = new
            {
                diagnostic.Id,
                diagnostic.Description,
                diagnostic.Code
            };
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo diagnostico psicologico
        /// </summary>
        /// <param name="model">Modelo que contiene el diagnostico psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateDiagnostic(PsychologicalDiagnosticViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            var newDiagnostic = new PsychologicalDiagnostic
            {
                Description = model.Description,
                Code = model.Code
            };
            await _context.PsychologicalDiagnostics.AddAsync(newDiagnostic);
            await SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Edita el diagnostico psicologico
        /// </summary>
        /// <param name="model">Modelo que contiene el diagnostico psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> UpdateDiagnostic(PsychologicalDiagnosticViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            var diagnostic = await _context.PsychologicalDiagnostics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (diagnostic == null)
                return BadRequest("Sucedio un error");
            diagnostic.Code = model.Code;
            diagnostic.Description = model.Description;
            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Elimina un diagonistico psicologico
        /// </summary>
        /// <param name="model">Modelo que contiene el diagnostico psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteForum(PsychologicalDiagnosticViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            var diagnostic = await _context.PsychologicalDiagnostics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (diagnostic == null)
                return BadRequest("Sucedio un error");
            _context.PsychologicalDiagnostics.Remove(diagnostic);
            await _context.SaveChangesAsync();
            return Ok();

        }
    }
}
