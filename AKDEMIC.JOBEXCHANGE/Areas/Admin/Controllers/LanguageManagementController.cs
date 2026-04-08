using System;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.LanguageManagementViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.ENTITIES.Models.JobExchange;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-de-idiomas")]
    public class LanguageManagementController : BaseController
    {
        private readonly ILanguageService _languageService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentLanguageService _studentLanguageService;
        private readonly IJobOfferLanguageService _jobOfferLanguageService;

        public LanguageManagementController(
            IDataTablesService dataTablesService,
            ILanguageService languageService,
            IStudentLanguageService studentLanguageService,
            IJobOfferLanguageService jobOfferLanguageService
        ) : base()
        {
            _languageService = languageService;
            _dataTablesService = dataTablesService;
            _studentLanguageService = studentLanguageService;
            _jobOfferLanguageService = jobOfferLanguageService;
        }
        /// <summary>
        /// Obtiene la lista vista inicial de gestion de idiomas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de idiomas
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-idiomas")]
        public async Task<IActionResult> GetLanguages(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _languageService.GetLanguageDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Guarda un nuevo Idioma
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo idioma</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-idiomas")]
        public async Task<IActionResult> SaveLanguages(LanguageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar el idioma");
            }

            var newLanguage = new Language
            {
                Name = model.Description
            };
            await _languageService.Insert(newLanguage);
            return Ok();
        }

        /// <summary>
        /// Elimina el idioma
        /// </summary>
        /// <param name="id">Identificador del idioma</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-idioma/{id}")]
        public async Task<IActionResult> DeleteLanguage(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El idioma seleccionado no existe");
            }
            var language = await _languageService.Get(id);
            if (!await _jobOfferLanguageService.ExistByLanguage(id) && !await _studentLanguageService.ExistByLanguage(id))
            {
                await _languageService.Delete(language);
                return Ok();
            }
            else
            {
                return BadRequest("Existe data relacionada");
            }
        }

        /// <summary>
        /// Obtiene el idioma
        /// </summary>
        /// <param name="id">Identificador del idioma</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400/returns>
        [HttpGet("obtener-idioma/{id}")]
        public async Task<IActionResult> GetLanguage(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El idioma seleccionado no existe");
            }
            var language = await _languageService.Get(id);
            return Ok(language);
        }

        /// <summary>
        /// Edita un idioma
        /// </summary>
        /// <param name="model">Modelo del idioma</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-idioma")]
        public async Task<IActionResult> EditLanguage(LanguageViewModel model)
        {
            var language = await _languageService.Get(model.Id);
            language.Name = model.Description;
            await _languageService.Update(language);
            return Ok();
        }
    }
}
