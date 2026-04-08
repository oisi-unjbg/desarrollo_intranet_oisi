using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.SummerEnrollmentViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/matricula-verano")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    public class SummerEnrollmentController : BaseController
    {
        private readonly ISectionService _sectionService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IAcademicProgramService _academicProgramService;

        public SummerEnrollmentController(IDataTablesService dataTablesService, ISectionService sectionService, ITermService termService, ITeacherSectionService teacherSectionService,
            IStudentSectionService studentSectionService, IStudentService studentService, IAcademicProgramService academicProgramService) : base(dataTablesService)
        {
            _sectionService = sectionService;
            _termService = termService;
            _teacherSectionService = teacherSectionService;
            _studentSectionService = studentSectionService;
            _studentService = studentService;
            _academicProgramService = academicProgramService;
        }
        /// <summary>
        /// Retorna la vista inicial de la matrícula de verano
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de secciones disponibles en el periodo académico
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="curriculumId">Id del plan</param>
        /// <param name="cycle">Ciclo del curso</param>
        /// <param name="courseId">Id del curso</param>
        /// <param name="search">Término a filtrar</param>
        /// <param name="programId">Id del programa académico</param>
        /// <returns>Lista de secciones disponibles</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? careerId, Guid? curriculumId, int? cycle, Guid? courseId, string search, Guid? programId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var term = await _termService.GetActiveTerm();
            if (term == null)
                term = new Term();
            var result = await _sectionService.GetSummerEnrollmentDataTable(sentParameters, term.Id, careerId, curriculumId, programId, cycle, courseId, search, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de gestión de la sección indicada donde se listan los estudiantes matriculados
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Vista de gestión de la sección</returns>
        [HttpGet("{sectionId}/editar")]
        public async Task<IActionResult> Edit(Guid sectionId)
        {
            var section = await _sectionService.GetSectionWithTermAndCareer(sectionId);
            var teachers = await _teacherSectionService.GetAllBySection(sectionId);

            var academicProgram = new AcademicProgram
            {
                Name = "---"
            };

            if (section.CourseTerm.Course.AcademicProgramId.HasValue && section.CourseTerm.Course.AcademicProgramId != Guid.Empty)
            {
                academicProgram = await _academicProgramService.Get(section.CourseTerm.Course.AcademicProgramId.Value);
            }

            var model = new EditViewModel
            {
                AcademicProgram = academicProgram.Name,
                Career = section.CourseTerm.Course.Career.Name,
                Course = $"{section.CourseTerm.Course.Code}-{section.CourseTerm.Course.Name}",
                Group = section.Code,
                SectionId = section.Id,
                Teachers = teachers.Count() > 0 ? string.Join(", ", teachers.Select(x => x.Teacher.User.FullName).ToList()) : "---",
                //Cycle = 
            };

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en la sección
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("{sectionId}/editar/get-alumnos")]
        public async Task<IActionResult> GetStudentSections(Guid sectionId)
        {
            var result = await _studentSectionService.GetSummerEnrolledBySection(sectionId);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de estudiantes que pueden llevar este curso y no están matriculados según el término ingresado por el usuario
        /// </summary>
        /// <param name="courseId">Id del curso</param>
        /// <param name="search">Término a buscar en código y nombres de estudiantes</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("buscar-alumno")]
        public async Task<IActionResult> SearchStudent(Guid sectionId, string term)
        {
            var section = await _sectionService.GetWithCourseTermAndCourse(sectionId);
            var students = await _studentService.SearchEnabledStudentForCourseByTerm(term, section.CourseTerm.CourseId, User);
            return Ok(new { items = students });
        }
        /// <summary>
        /// Método para asignar un estudiante a la sección, matriculandolo al momento
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <param name="model">Parámetros con los datos del estudiante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{sectionId}/editar/asignar-alumno")]
        public async Task<IActionResult> CreateStudentSection(Guid sectionId, StudentSectionViewModel model)
        {
            var studentSection = new StudentSection
            {
                SectionId = model.SectionId,
                StudentId = model.StudentId
            };

            var result = await _studentSectionService.InsertWithValidations(studentSection);

            if (!result.Item1) return BadRequest(result.Item2);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un estudiante de la sección
        /// </summary>
        /// <param name="id">Id de la relación de estudiante con la sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/remover-alumno")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            await _studentSectionService.DeleteById(id);
            return Ok();
        }
    }
}
