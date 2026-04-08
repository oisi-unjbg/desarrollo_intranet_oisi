using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CareerParallelCourseViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/cursos-paralelos")]
    public class CareerParallelCourseController : BaseController
    {
        private readonly ICareerParallelCourseService _careerParallelCourseService;

        public CareerParallelCourseController(IDataTablesService dataTablesService, ICareerParallelCourseService careerParallelCourseService) : base(dataTablesService)
        {
            _careerParallelCourseService = careerParallelCourseService;
        }

        /// <summary>
        /// Retorna la vista inicial de la gestión de cursos paralelos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de cursos paralelos permitidos según los filtros del usuario
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de cursos paralelos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _careerParallelCourseService.GetDataDatatable(sentParameters, faculty, career, search);
            return Ok(result);
        }
        /// <summary>
        /// Método para agregar cursos paralelos a una escuela
        /// </summary>
        /// <param name="model">Objeto indicando los parámetros</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(ParallelCourseViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise los campos ingresas");

            var parallelCourse = new CareerParallelCourse
            {
                CareerId = model.CareerId,
                AcademicYear = model.AcademicYear,
                Quantity = model.Quantity,
                AppliesForAdmin = model.AppliesForAdmin,
                AppliesForStudents = model.AppliesForStudents
            };

            var exist = await _careerParallelCourseService.CheckParallelCourseExist(parallelCourse);
            if (exist) return BadRequest("Ya presenta una configuración para la escuela en el ciclo indicado");


            await _careerParallelCourseService.Insert(parallelCourse);
            return Ok();
        }
        /// <summary>
        /// Método para editar el curso paralelo de una escuela
        /// </summary>
        /// <param name="model">Objeto con los valores actualizados</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Update(ParallelCourseViewModel model)
        {
            var parallelCourse = await _careerParallelCourseService.Get(model.Id);

            parallelCourse.CareerId = model.CareerId;
            parallelCourse.AcademicYear = model.AcademicYear;
            parallelCourse.Quantity = model.Quantity;
            parallelCourse.AppliesForAdmin = model.AppliesForAdmin;
            parallelCourse.AppliesForStudents = model.AppliesForStudents;

            var exist = await _careerParallelCourseService.CheckParallelCourseExist(parallelCourse);
            if (exist) return BadRequest("Ya presenta una configuración para la escuela en el ciclo indicado");

            await _careerParallelCourseService.Update(parallelCourse);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar la asignación de cursos paralelos
        /// </summary>
        /// <param name="id">Id del registro</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _careerParallelCourseService.DeleteById(id);
            return Ok();
        }
    }
}
