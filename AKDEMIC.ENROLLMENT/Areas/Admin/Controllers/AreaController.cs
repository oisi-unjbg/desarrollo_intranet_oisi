using System;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.AreaViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/areas")]
    public class AreaController : BaseController
    {
        private readonly IAreaService _areaService;
        private readonly ICourseService _courseService;

        public AreaController(IAreaService areaService, IDataTablesService dataTablesService, ICourseService courseService) : base(dataTablesService)
        {
            _areaService = areaService;
            _courseService = courseService;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión de áreas
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            AreaViewModel model = new AreaViewModel();
            return View(model);
        }

        /// <summary>
        /// Retorna la lista completa de Áreas existentes filtrados por Estado.
        /// </summary>
        /// <param name="search">Texto a filtrar en la lista</param>
        /// <returns>Lista de áreas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAreas(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _areaService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el detalle de un Área en base a su Id.
        /// </summary>
        /// <param name="id">Id del Área.</param>
        /// <returns>Información del área</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetArea(Guid id)
        {
            var data = await _areaService.Get(id);

            var result = new
            {
                id = data.Id,
                name = data.Name,
                isSpecialty = data.IsSpecialty
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para crear una nueva Área.
        /// </summary>
        /// <param name="model">Objeto con los datos del Área.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateArea(AreaFieldsViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var currentArea = await _areaService.GetByName(model.Name);
            if (currentArea != null)
            {
                if (currentArea.DeletedAt.HasValue)
                    return BadRequest("Ya existe un area eliminada con el mismo nombre. Deberá restaurarla contactando a la oficina correspondiente.");
                else
                    return BadRequest("Ya existe un area creada con el mismo nombre.");
            }

            var area = new Area();
            area.Name = model.Name;
            area.IsSpecialty = model.IsSpecialty;

            await _areaService.Insert(area);
            return Ok();
        }
        /// <summary>
        /// Método para editar un área existente según los nuevos parámetros enviados
        /// </summary>
        /// <param name="model">Objeto con los datos del área.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditArea(AreaViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentArea = await _areaService.GetByName(model.Fields.Name);
            if (currentArea != null && currentArea.Id != model.Id)
            {
                if (currentArea.DeletedAt.HasValue)
                    return BadRequest("Ya existe un area eliminada con el mismo nombre. Deberá restaurarla contactando a la oficina correspondiente.");
                else
                    return BadRequest("Ya existe un area creada con el mismo nombre.");
            }

            var area = await _areaService.Get(model.Id);

            area.Name = model.Fields.Name;
            area.IsSpecialty = model.Fields.IsSpecialty;

            await _areaService.Update(area);
            return Ok();
        }
        /// <summary>
        /// Método para activar/desactivar un Área.
        /// </summary>
        /// <param name="id">Id del Área a activar/desactivar.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteArea(Guid id)
        {
            var hasCourses = await _courseService.AnyInArea(id);
            if (hasCourses) return BadRequest("El área posse cursos relacionados");

            await _areaService.DeleteById(id);
            return Ok();
        }
    }
}
