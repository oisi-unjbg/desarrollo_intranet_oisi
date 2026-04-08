using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.TeacherDedicationViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spire.Xls;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/dedicacion-docente")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class TeacherDedicationController : BaseController
    {
        private readonly ITeacherDedicationService _teacherDedicationService;

        public TeacherDedicationController(
            IDataTablesService dataTablesService,
            ITeacherDedicationService teacherDedicationService
        ):base(dataTablesService)
        {
            _teacherDedicationService = teacherDedicationService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la informacion de la dedicacion de los docentes existentes en el sistema
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuelve un objeto para poblar la tabla segun los filtros</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherDedicationService.GetAllDedicationDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agregar una Dedicacion Docente
        /// </summary>
        /// <param name="viewModel">Model de la dedicacion docente</param>
        /// <returns>devuelve un ok o badrequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(TeacherDedicationViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            if (viewModel.MaxLessonHours < viewModel.MinLessonHours) return BadRequest("El mínimo de horas lectivas no puede ser mayor que el máximo de horas lectivas");
            if (viewModel.MaxNoLessonHours < viewModel.MinNoLessonHours) return BadRequest("El mínimo de horas no lectivas no puede ser mayor que el máximo de horas no lectivas");

            var teacherDedication = new TeacherDedication
            {
                Name = viewModel.Name,
                WorkerLaborRegimeId = viewModel.WorkerLaborRegimenId,
                Status = viewModel.Status,
                MaxLessonHours = viewModel.MaxLessonHours,
                MinLessonHours = viewModel.MinLessonHours,

                MaxNoLessonHours = viewModel.MaxNoLessonHours,
                MinNoLessonHours = viewModel.MinNoLessonHours
            };

            await _teacherDedicationService.InsertAsync(teacherDedication);

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de uan dedicacion docente
        /// </summary>
        /// <param name="id">Identificador de la dedicacion docente</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var teacherDedication = await _teacherDedicationService.GetByIdAsync(id);
            if (teacherDedication == null) return BadRequest("No se encontró la Dedicación Docente");

            var result = new
            {
                teacherDedication.Id,
                teacherDedication.Name,
                teacherDedication.Status,
                teacherDedication.WorkerLaborRegimeId,
                teacherDedication.MaxLessonHours,
                teacherDedication.MinLessonHours,

                teacherDedication.MaxNoLessonHours,
                teacherDedication.MinNoLessonHours
            };
            return Ok(result);
        }

        /// <summary>
        /// Actualiza un dedicacion docente
        /// </summary>
        /// <param name="viewModel">Model de Dedicacion Docente</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(TeacherDedicationViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var teacherDedication = await _teacherDedicationService.GetByIdAsync(viewModel.Id);

            if (teacherDedication == null) return BadRequest("No se encontró la Dedicación Docente");

            teacherDedication.Name = viewModel.Name;
            teacherDedication.Status = viewModel.Status;
            teacherDedication.WorkerLaborRegimeId = viewModel.WorkerLaborRegimenId;
            teacherDedication.MaxLessonHours = viewModel.MaxLessonHours;
            teacherDedication.MaxNoLessonHours = viewModel.MaxNoLessonHours;
            teacherDedication.MinLessonHours = viewModel.MinLessonHours;
            teacherDedication.MinNoLessonHours = viewModel.MinNoLessonHours;

            await _teacherDedicationService.UpdateAsync(teacherDedication);

            return Ok();
        }

        /// <summary>
        /// Elimina la dedicacion docente
        /// </summary>
        /// <param name="id">Identificador de la Dedicacion Docente</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var teacherDedication = await _teacherDedicationService.GetByIdAsync(id);
            if (teacherDedication == null) return BadRequest("No se encontró la Dedicación Docente");
            await _teacherDedicationService.DeleteAsync(teacherDedication);
            return Ok();
        }
    }
}
