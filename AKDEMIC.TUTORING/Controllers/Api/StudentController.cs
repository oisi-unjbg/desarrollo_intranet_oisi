using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/alumnos")]
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IConfigurationService _configurationService;
        private readonly ISelect2Service _select2Service;

        public StudentController(IStudentService studentService, IAcademicYearCourseService academicYearCourseService,
            IConfigurationService configurationService,
            ISelect2Service select2Service)
        {
            _studentService = studentService;            
            _academicYearCourseService = academicYearCourseService;
            _configurationService = configurationService;
            _select2Service = select2Service;
        }

        /// <summary>
        /// Obtiene los estudiantes regulares
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _studentService.GetAllSelectByStatus(ConstantHelpers.Student.States.REGULAR);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los estudiantes regulares por filtros
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="page">Pagina</param>
        /// <param name="type">Tipo de solicitud</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("select2/get")]
        public async Task<IActionResult> GetSelect2(string search, int page, string type)
        {
            var result = await _studentService.GetStudentSelect2(
                new Select2Structs.RequestParameters
                {
                    CurrentPage = page,
                    Query = search,
                    SearchTerm = search,
                    RequestType = type
                },
                x => new Select2Structs.Result
                {
                    Id = x.Id,
                    Text = x.User.FullName,
                    Disabled = false
                },
                null,
                search,
                ConstantHelpers.Student.States.REGULAR);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista del detalle de la situación académica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="aid">Ciclo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/situacion/nivel/{aid}/get")]
        public async Task<IActionResult> GetAcademicYearDetail(Guid id, byte? aid)
        {
            if (id == Guid.Empty)
            {
                return BadRequest($"No se pudo encontrar un usuario con el id {id}.");
            }

            if (!aid.HasValue)
            {
                return BadRequest($"Debe seleccionar un año académico.");
            }

            object result = await _academicYearCourseService.GetAcademicYearDetailByStudentIdAndAcademicYearId(id, aid.Value);
            return Ok(result);
        }
        /// <summary>
        /// Obtiene los estudiantes por escuela profesional y filtros
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="page">pagina</param>
        /// <param name="type">Tipo de consulta</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("carreras/{id}/select2/get")]
        public async Task<IActionResult> GetTeacherByCareer(string search, int page, string type, Guid? id = null)
        {
            var quantityCurrentAcademicYear = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_CURRENT_ACADEMIC_YEAR));

            var parameter = _select2Service.GetRequestParameters();
            var result = await _studentService.GetStudentsByCareerSelect2(parameter, quantityCurrentAcademicYear, id, search, ConstantHelpers.Student.States.UNBEATEN);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la lista de semestres academicos
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("semestre/get")]
        public async Task<IActionResult> GetAcademicYearAll()
        {
            var result = await _academicYearCourseService.GetAllSelect2();
            return Ok(new { items = result });
        }
    }
}
