using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseComponentViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.TEACHERS + "," + ConstantHelpers.ROLES.ACADEMIC_ASSISTANT)]
    [Area("Admin")]
    [Route("admin/componentes-por-curso")]
    public class CourseComponentController : BaseController
    {
        private readonly IScoreInputScheduleService _scoreInputScheduleService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly IDataTablesService _dataTablesService;

        public CourseComponentController(UserManager<ApplicationUser> userManager, 
            IScoreInputScheduleService scoreInputScheduleService, 
            ICourseComponentService courseComponentService,
            IDataTablesService dataTablesService
            ) : base(userManager)
        {
            _scoreInputScheduleService = scoreInputScheduleService;
            _courseComponentService = courseComponentService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obitene el listado de componentes por cursose en base a los siguientes parámetros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con la informacion de los componentes por curso para ser usado en tablas.</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _courseComponentService.GetCourseComponentsDatatable(parameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los datos del componente por curso
        /// </summary>
        /// <param name="id">Identificador de la entidad</param>
        /// <returns>Retorna un objeto con los datos de la entidad.</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
            => Ok(await _courseComponentService.GetAsModelB(id));

        /// <summary>
        /// Agregar un nuevo componente por curso
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para crear un componente por curso</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no insertar el componente por curso.</returns>
        [HttpPost("nuevo")]
        public async Task<IActionResult> New(NewCourseComponentViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _courseComponentService.AnyByNameAsync(model.Name))
                return BadRequest("El nombre ingresado ya se encuentra registrado.");

            var coursecomponent = new CourseComponent
            {
                Name = model.Name,
                QuantityOfUnits = model.QuantityOfUnits
            };

            await _courseComponentService.InsertAsync(coursecomponent);

            return Ok();
        }

        /// <summary>
        /// Editar un nuevo componente por curso
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para editar el componente por curso</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar el componente por curso.</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(EditCourseComponentViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _courseComponentService.AnyByNameAsync(model.Name, model.Id))
                return BadRequest("El nombre ingresado ya se encuentra registrado.");

            var coursecomponent = await _courseComponentService.GetAsync(model.Id);
            coursecomponent.Name = model.Name;
            coursecomponent.QuantityOfUnits = model.QuantityOfUnits;

            await _courseComponentService.UpdateAsync(coursecomponent);

            return Ok();
        }

        /// <summary>
        /// Elimina el componente por curso
        /// </summary>
        /// <param name="id">Identificador del componente por curso</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el componente por curso.</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _scoreInputScheduleService.AnyByCourseComponentId(id))
                return BadRequest("El componente se encuentra en uso.");

            var component = await _courseComponentService.GetAsync(id);
            await _courseComponentService.DeleteAsync(component);
            return Ok();
        }
    }
}
