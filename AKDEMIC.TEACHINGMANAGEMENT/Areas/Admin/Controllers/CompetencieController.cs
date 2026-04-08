using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CompentencieViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/competencias")]
    public class CompetencieController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IConfigurationService _configurationService;
        private readonly ICompetencieService _competencieService;

        public CompetencieController(
            IDataTablesService dataTablesService,
            IConfigurationService configurationService,
            ICompetencieService competencieService
            )
        {
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
            _competencieService = competencieService;
        }

        /// <summary>
        /// Vista principal para la gestión de competencias (solo se habilita si la variable de configuracion 'TM_ENABLED_CURRICULUM_COMPETENCIE' esta activada)
        /// </summary>
        /// <returns>Returna la vista</returns>
        public async Task<IActionResult> Index()
        {
            var curriculumCompetencie = Boolean.Parse(await _configurationService.GetValueByKey(AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.ENABLED_CURRICULUM_COMPETENCIE));
            if (!curriculumCompetencie)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = ""});
            }
            return View();
        }

        /// <summary>
        /// Obtiene el listado de competencias en base a los parámetros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _competencieService.GetCompetenciesDatatable(parameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agregar una nueva competencia
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para crear una competencia</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no insertar la competencia.</returns>
        [HttpPost("nuevo")]
        public async Task<IActionResult> Add(CompetencieViewModel model)
        {
            if (await _competencieService.AnyByName(model.Name))
                return BadRequest($"Ya existe una competencia con el nombre '{model.Name}'");

            var entity = new Competencie
            {
                Name = model.Name,
                Type = model.Type
            };

            await _competencieService.Insert(entity);

            return Ok();
        }

        /// <summary>
        /// Obtiene los datos de una competencia.
        /// </summary>
        /// <param name="id">Identificador de la competencia.</param>
        /// <returns>Retorna un objeto con los datos de la competencia.</returns>
        [HttpGet("get-detalle")]
        public async Task<IActionResult> GetDetail(Guid id)
        {
            var entity = await _competencieService.Get(id);
            return Ok(entity);
        }

        /// <summary>
        /// Edita una competencia
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para editar una competencia</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la competencia.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(CompetencieViewModel model)
        {
            if (await _competencieService.AnyByName(model.Name, model.Id))
                return BadRequest($"Ya existe una competencia con el nombre '{model.Name}'");

            var entity = await _competencieService.Get(model.Id.Value);
            entity.Name = model.Name;

            await _competencieService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Elimina una competencia
        /// </summary>
        /// <param name="id">Identificador de la competencia</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la competencia.</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var entity = await _competencieService.Get(id);
                await _competencieService.Delete(entity);

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("El registro tiene información relacionada.");
            }
        }

    }
}
