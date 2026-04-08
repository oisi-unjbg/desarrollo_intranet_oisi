using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Area("Admin")]
    [Route("admin/sugerencias")]
    public class TutoringSuggestionsController : BaseController
    {
        private readonly ITutoringSuggestionService _tutoringSuggestionService;

        public TutoringSuggestionsController(ITutoringSuggestionService tutoringSuggestionService,
            IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _tutoringSuggestionService = tutoringSuggestionService;
        }

        /// <summary>
        /// Obtiene la vista inicial de sugerencias
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de las sugerencias de tutoría según filtros
        /// </summary>
        /// <param name="status">Indicador del estado</param>
        /// <param name="role">Indicador del Rol</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(byte? status = null, string role = null, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSuggestionService.GetTutoringSuggestionsDatatable(sentParameters, status, search, role);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la sugerencia de la tutoría
        /// </summary>
        /// <param name="id">Identificador de la sugerencia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró una sugerencia con el Id '{id}'");
            var tutoringSuggestion = await _tutoringSuggestionService.Get(id);
            tutoringSuggestion.Status = ConstantHelpers.TUTORING.STATUSSUGGESTION.READ;
            await _tutoringSuggestionService.Update(tutoringSuggestion);
            return Ok(tutoringSuggestion);
        }
    }
}
