using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologyViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Welfare")]
    [Route("welfare/psicologia_categorias")]
    public class PsychologyCategoryController : BaseController
    {
        public PsychologyCategoryController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager)
        {

        }

        /// <summary>
        /// Obtiene la vista inicial de la categoria de psicologias
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Lista todas las categorias psicologicas
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetListPsychologyCategories()
        {
            try
            {
                var result = await _context.PsychologyCategories.Select(a => new
                {
                    id = a.Id,
                    name = a.Name
                }).ToListAsync();
                return Ok(result);

            }
            catch (Exception)
            {
                return BadRequest("ERROR AL CARGAR LA LISTA DE CATEGORIAS");
            }
        }

        /// <summary>
        /// Crea una nueva categoria psicologica
        /// </summary>
        /// <param name="model">Modelo de la categoria psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreatePsychologyCategory(PsychologyCategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return await SavePsychologyCategory(model, (await _context.PsychologyCategories.AddAsync(new PsychologyCategory())).Entity);
        }

        /// <summary>
        /// Obtiene el detalle de una categoria psicologica
        /// </summary>
        /// <param name="id">Identificador de la categoria psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetPsychologyCategory(Guid id)
        {
            var category = await _context.PsychologyCategories
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).FirstOrDefaultAsync();

            if (category == null)
                return BadRequest("Sucedio un error");

            return Ok(category);
        }

        /// <summary>
        /// Edita la categoria psicologica
        /// </summary>
        /// <param name="model">Modelo que contiene la categoria psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditPsychologyCategory(PsychologyCategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = await _context.PsychologyCategories.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            if (category == null)
                return BadRequest("Sucedio un error");
            category.Name = model.Name;
            await SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Edita la categoria psicologica
        /// </summary>
        /// <param name="model">Modelo que contiene el cambio</param>
        /// <param name="psychologycategory">Entidad a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        private async Task<IActionResult> SavePsychologyCategory(PsychologyCategoryViewModel model, PsychologyCategory psychologycategory)
        {
            psychologycategory.Name = model.Name;
            await SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Elimina la categoria psicologica
        /// </summary>
        /// <param name="id">Identificador de la categoria psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeletePsychologyCategory(Guid id)
        {
            var category = await _context.PsychologyCategories.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (category == null)
                return BadRequest("Sucedio un error");
            _context.PsychologyCategories.Remove(category);
            await SaveChangesAsync();
            return Ok();
        }

    }
}
