using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.DirectedCourseViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + ","+ConstantHelpers.ROLES.TEACHERS)]
    [Route("admin/cursos-dirigidos")]
    public class DirectedCourseController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly ITermService _termService;
        public DirectedCourseController(IDataTablesService dataTablesService,
            ITermService termService, IAcademicHistoryService academicHistoryService,
            IStudentSectionService studentSectionService) : base(dataTablesService)
        {
            _termService = termService;
            _academicHistoryService = academicHistoryService;
            _studentSectionService = studentSectionService;
        }

        /// <summary>
        /// Retorna la vista inicial de Cursos Dirigidos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en un curso dirigido
        /// </summary>
        /// <param name="search">Término a filtrar en la lista</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            //var result = await _directedCourseService.GetDataDatatable(sentParameters, searchValue: search, user: User);
            var result = await _studentSectionService.GetDirectedCourseStudentsDataDatatable(sentParameters, searchValue: search, user: User);
            return Ok(result);
        }
        /// <summary>
        /// Método para indicar la nota obtenida la nota del estudiante en el curso dirigido
        /// </summary>
        /// <param name="model">Parámetros de la nota</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("calificar")]
        public async Task<IActionResult> DirectedCourseGrade(GradeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Verifique la información ingresada");
            }
            var studentSection = await _studentSectionService.Get(model.Id);
            var term = await _termService.GetActiveTerm();
            var finalGrade = (int)Math.Round(model.Grade, 0, MidpointRounding.AwayFromZero);

            studentSection.FinalGrade = finalGrade;
            studentSection.Status = model.Grade >= term.MinGrade
                ? ConstantHelpers.Student.Procedures.DirectedCourse.States.APPROVED
                : ConstantHelpers.Student.Procedures.DirectedCourse.States.DISAPPROVED;

            await _studentSectionService.Update(studentSection);

            var academicHistory = new AcademicHistory
            {
                Approved = finalGrade >= term.MinGrade,
                CourseId = studentSection.Section.CourseTerm.CourseId,
                Grade = finalGrade,
                Observations = "Curso Dirigido",
                StudentId = studentSection.StudentId,
                TermId = studentSection.Section.CourseTerm.TermId,
                Try = studentSection.Try,
                Validated = true,
                Type = ConstantHelpers.AcademicHistory.Types.DIRECTED,
                CurriculumId = studentSection.Student.CurriculumId
            };

            await _academicHistoryService.Insert(academicHistory);

            return Ok();
        }
    }
}
