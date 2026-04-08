using System;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/proxima-matriculas")]
    public class NextEnrollmentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly ICareerService _careerService;

        public NextEnrollmentController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager,
            IStudentService studentService, ICareerService careerService) : base(dataTablesService, userManager)
        {
            _studentService = studentService;
            _careerService = careerService;
        }
        /// <summary>
        /// Retorna la vista de estudiantes activos para matricularse
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes activos que podrán matricularse filtrados por facultad,  escuela y ciclo académico
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="academicYear">Ciclo académico</param>
        /// <returns>Objeto con la lista estudiantes</returns>
        [HttpGet("proximos-alumnos-matriculados/get")]
        public async Task<IActionResult> GetStudents(Guid faculty, Guid career, int? academicYear)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetNextEnrollmentStudentsDatatable(sentParameters, faculty, career, academicYear, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de ciclos académicos de la escuela indicada
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <returns>Objeto con lista de ciclos</returns>
        [HttpGet("ciclos/get")]
        public async Task<IActionResult> GetStudentAcademicYears(Guid faculty, Guid career)
        {
            var result = await _studentService.GetStudentAcademicYearsSelectClientSide(faculty, career);
            return Ok(new { items = result });
        }
    }
}
