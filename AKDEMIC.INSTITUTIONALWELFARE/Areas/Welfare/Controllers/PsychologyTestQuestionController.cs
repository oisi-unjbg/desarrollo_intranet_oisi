using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologyViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Welfare")]
    [Route("welfare/preguntas-categoria")]
    public class PsychologyTestQuestionController : BaseController
    {
        public PsychologyTestQuestionController(AkdemicContext context) : base(context) { }

        /// <summary>
        /// Obtiene la vista inicial de preguntas-categoria
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene las preguntas de un categoria del examen
        /// </summary>
        /// <param name="cid">Identificador de la categoria</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("list")]
        public async Task<IActionResult> GetQuestions(Guid cid)
        {
            var query = _context.PsychologyTestQuestions.AsQueryable();
            if (cid != Guid.Empty)
                query = query.Where(x => x.CategoryId == cid);
            
            var result = await query.Select(x => new
            {
                id = x.Id,
                category = x.Category.Name,
                question = x.Question,
                state = x.State
            }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la lista de categorias psicologicas
        /// </summary>
        /// <returns>Retorna una lista en formato para select</returns>
        [HttpGet("list/category")]
        public async Task<IActionResult> GetPsychologyCategories()
        {
            var result = await (
                from a in _context.PsychologyCategories
                select new
                {
                    id = a.Id,
                    text = a.Name
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Agrega una pregunta al test psicologico
        /// </summary>
        /// <param name="model">Modelo que contiene la pregunta para el test psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreatePsychologyTestQuestion(PsychologyTestQuestionViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return await SavePsychologyTestQuestion(model, (await _context.PsychologyTestQuestions.AddAsync(new PsychologyTestQuestion())).Entity);
        }


        /// <summary>
        /// Obtiene la pregunta del test psicologico
        /// </summary>
        /// <param name="id">Identificador de la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetPsychologyTestQuestion(Guid id)
        {
            var question = await _context.PsychologyTestQuestions
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    questions = x.Question,
                    categoryId = x.CategoryId,
                    state = x.State
                })
                .FirstOrDefaultAsync();

            if (question == null)
                return BadRequest("Sucedio un error");

            return Ok(question);
        }

        /// <summary>
        /// Edita la pregunta del test psicologica
        /// </summary>
        /// <param name="model">Modelo que contiene la pregunta del test psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditPsychologyTestQuestion(PsychologyTestQuestionViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var question = await _context.PsychologyTestQuestions
                .Where(x => x.Id == model.Id)
                .FirstOrDefaultAsync();

            if (question == null)
                return BadRequest("Sucedio un error");
            question.Question = model.Question;
            question.State = model.State;
            await SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Guarda la pregunta del test psicologico
        /// </summary>
        /// <param name="model">Modelo que contiene la pregunta</param>
        /// <param name="psychologytestquestioncategory">Entidad a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        private async Task<IActionResult> SavePsychologyTestQuestion(PsychologyTestQuestionViewModel model, PsychologyTestQuestion psychologytestquestioncategory)
        {
            psychologytestquestioncategory.Question = model.Question;
            psychologytestquestioncategory.CategoryId = model.CategoryId;
            await SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Elimina la pregunta  del test psicologico especificada
        /// </summary>
        /// <param name="id">Identificador de la pregunta del test psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeletePsychologyTestQuestion(Guid id)
        {
            var question = await _context.PsychologyTestQuestions
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (question == null)
                return BadRequest("Sucedio un error");
            _context.PsychologyTestQuestions.Remove(question);
            await SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Cambia el estado de la pregunta del test psicologico especificada
        /// </summary>
        /// <param name="id">Identificador de la pregunta del test psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/estado")]
        public async Task<IActionResult> StatePsychologyTestQuestion(Guid id)
        {
            var question = await _context.PsychologyTestQuestions
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (question == null)
                return BadRequest("Sucedio un error");
            question.State = !question.State;
            await SaveChangesAsync();
            return Ok();
        }
    }
}
