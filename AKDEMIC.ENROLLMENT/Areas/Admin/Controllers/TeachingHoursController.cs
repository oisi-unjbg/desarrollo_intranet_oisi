using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.TeachingHoursViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Matricula;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/horas-pedagogicas")]
    public class TeachingHoursController : BaseController
    {
        private readonly ITeachingHoursRangeService _teachingHoursRangeService;
        private readonly IDataTablesService _dataTablesService;

        public TeachingHoursController(ITeachingHoursRangeService teachingHoursRangeService,
            IDataTablesService dataTablesService) : base()
        {
            _teachingHoursRangeService = teachingHoursRangeService;
            _dataTablesService = dataTablesService;
        }
        /// <summary>
        /// Retorna la lista completa de horarios o la información de uno si se especifica
        /// </summary>
        /// <param name="id">Id del rango de horario</param>
        /// <returns>Lista de horarios</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetHours(Guid? id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teachingHoursRangeService.GetTeachingHoursRangeDatatable(parameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista inicial de la gestion de horas pedagógicas
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Método para insertar un nuevo rango de horarios
        /// </summary>
        /// <param name="model">Parámetros del nuevo horario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("save/post")]
        public async Task<IActionResult> Index(SetRangeHoursViewModel model)
        {
            if (model.EndTime < model.StartTime)
            {
                return BadRequest();
            }

            var obj = new TeachingHoursRange();

            if (model.Id.HasValue)
            {
                obj = await _teachingHoursRangeService.Get(model.Id);

                if (obj == null) return BadRequest();
            }

            obj.StartTime = model.StartTime;
            obj.EndTime = model.EndTime;

            await _teachingHoursRangeService.Insert(obj);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar un rango de horarios. Se validará que no este en uso
        /// </summary>
        /// <param name="id">Id del rango de horas</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/remove/post")]
        public async Task<IActionResult> RemoveEquipment(Guid id)
        {
            try
            {
                await _teachingHoursRangeService.DeleteById(id);
                return Ok();
            }
            catch
            {
                return BadRequest("El bloque de horas ya se encuentra asignado.");
            }
        }
    }
}
