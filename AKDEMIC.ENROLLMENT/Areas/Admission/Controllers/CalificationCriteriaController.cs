using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admission.Models.CalificationCriteriaViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Controllers
{
    [Authorize]
    [Area("Admission")]
    [Route("admision/criterios-calificacion")]
    public class CalificationCriteriaController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICalificationCriteriaService _calificationCriteriaService;
        public CalificationCriteriaController(
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            ICalificationCriteriaService calificationCriteriaService) : base( userManager)
        {
            _dataTablesService = dataTablesService;
            _calificationCriteriaService = calificationCriteriaService;
        }
        /// <summary>
        /// Retorna la lista de criterios de calificación de los exámenes de admmisión
        /// </summary>
        /// <param name="searchValue">Término a buscar</param>
        /// <returns>Objeto con la lista de criterios</returns>
        [Route("get")]
        public async Task<IActionResult> GetCalificationCriterias(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _calificationCriteriaService.GetCalificationsCriteriasDatatable(parameters, searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información detallada de un criterio de calificación
        /// </summary>
        /// <param name="id">Id del criterio</param>
        /// <returns>Objeto con los parámetros del criterio</returns>
        [Route("get/{id}")]
        public async Task<IActionResult> GetCalificationCriteria(Guid id)
        {
            var result = await _calificationCriteriaService.GetCalificationCriteriaById(id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión de criterios de calificación
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Método para insertar un nuevo criterio de calificación según los parámetros del usuario
        /// </summary>
        /// <param name="model">Parámetros del nuevo criterio</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Add(CalificationCriteriaViewModel model)
        {
            var calificationCriteria = new CalificationCriteria
            {
                Name = model.Name,
                Score = model.Score
            };
            await _calificationCriteriaService.InsertCalificationCriteria(calificationCriteria);
            return Ok();
        }

        /// <summary>
        /// Método para editar un criterio de calificación con los nuevos datos ingresados por el usuario
        /// </summary>
        /// <param name="model">Parámetros actualizados del criterio</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Update(CalificationCriteriaViewModel model)
        {
            var calificationCriteriaAny = true;
            if (model.Id != null)
            {
                calificationCriteriaAny = await _calificationCriteriaService.GetAnyCalificationCriterias(model.Id);
            }
            if (calificationCriteriaAny)
            {
                var calificationCriteria = await _calificationCriteriaService.GetCalificationCriteriaById(model.Id);
                calificationCriteria.Name = model.Name;
                calificationCriteria.Score = model.Score;
                await _calificationCriteriaService.UpdateCalificationCriteria(calificationCriteria);
                return Ok(calificationCriteria);
            }
            else
            {
                return BadRequest();
            }
        }
        /// <summary>
        /// Método para eliminar un criterio de calificación
        /// </summary>
        /// <param name="model">Modelo con el Id del criterio</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(CalificationCriteria model)
        {
            var calificationCriteriaAny = true;
            if (model.Id != null)
            {
                calificationCriteriaAny = (await _calificationCriteriaService.GetAllCalificationCriterias()).Any(x => x.Id == model.Id);
            }
            if (calificationCriteriaAny)
            {

                var calificationCriteria = await _calificationCriteriaService.GetCalificationCriteriaById(model.Id);
                await _calificationCriteriaService.DeleteCalificationCriteria(calificationCriteria);
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

    }
}
