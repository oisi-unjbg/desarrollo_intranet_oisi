using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Preuniversitary;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryTemaryViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/temarios")]
    public class PreuniversitaryTemaryController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IPreuniversitaryCourseService _preuniversitaryCourseService;
        private readonly IPreuniversitaryTemaryService _preuniversitaryTemaryService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;

        public PreuniversitaryTemaryController(
            IDataTablesService dataTablesService,
            IPreuniversitaryCourseService preuniversitaryCourseService,
            IPreuniversitaryTemaryService preuniversitaryTemaryService,
            IPreuniversitaryTermService preuniversitaryTermService
            ) 
        {
            _dataTablesService = dataTablesService;
            _preuniversitaryCourseService = preuniversitaryCourseService;
            _preuniversitaryTemaryService = preuniversitaryTemaryService;
            _preuniversitaryTermService = preuniversitaryTermService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid preuniversitaryTermId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryCourseService.GetCoursesToScheduleDatatable(parameters, preuniversitaryTermId);
            return Ok(result);
        }

        [HttpGet("{courseId}/periodo/{termId}/temas/get")]
        public async Task<IActionResult> GetTopics(Guid courseId, Guid termId)
        {

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryTemaryService.GetTemariesDatatable(parameters, courseId, termId);
            return Ok(result);
        }

        [HttpPost("{courseId}/periodo/{termId}/temas/crear/post")]
        public async Task<IActionResult> CreateTopic(Guid courseId, Guid termId, PreuniversitaryTemaryViewModel model)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");

            var temary = new PreuniversitaryTemary
            {
                PreuniversitaryCourseId = courseId,
                PreuniversitaryTermId = termId,
                Topic = model.Topic
            };

            await _preuniversitaryTemaryService.Insert(temary);
            return Ok();
        }

        [HttpPost("{courseId}/periodo/{termId}/temas/eliminar/post")]
        public async Task<IActionResult> DeleteTopic(Guid courseId, Guid termId, Guid id)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if (id == Guid.Empty)
                return BadRequest($"Temario con Id '{id}' no encontrado.");
            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");

            var temary = await _preuniversitaryTemaryService.Get(id);
            await _preuniversitaryTemaryService.Delete(temary);
            return Ok();
        }
    }
}