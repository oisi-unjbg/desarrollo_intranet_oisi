using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.SubstituteExamViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.ACADEMIC_SECRETARY)]
    [Area("CareerDirector")]
    [Route("coordinador-academico/solicitud-de-examen-sustitutorio")]
    public class SubstituteExamController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly ISubstituteExamService _substituteExamService;
        private readonly ICourseTermService _courseTermService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IStudentService _studentService;

        public SubstituteExamController(IDataTablesService dataTablesService,
            ISelect2Service select2Service, UserManager<ApplicationUser> userManager, ISubstituteExamService substituteExamService, ICourseTermService courseTermService, ITermService termService, IStudentSectionService studentSectionService, IStudentService studentService, ICareerService careerService) : base(userManager, termService, careerService)
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _substituteExamService = substituteExamService;
            _courseTermService = courseTermService;
            _studentSectionService = studentSectionService;
            _studentService = studentService;
        }

        /// <summary>
        /// Vista principal de las solicitud de examen sustitorio
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene el listado de solicitudes de examen sustitutorio
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            return Ok(await _substituteExamService.GetAcademicHistoryDatatable(sentParameters, termId));
        }

        /// <summary>
        /// Obtiene el detalle de la solicitud de examen sustitutorio
        /// </summary>
        /// <param name="id">Identificador de la solicitud de examen sustitutorio</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetExam(Guid id)
            => Ok(await _substituteExamService.GetAsModelA(id: id));

        /// <summary>
        /// Obtiene el listado de alumnos asignados al examen sustitutorio
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("alumnos")]
        public async Task<IActionResult> GetStudents()
        {
            var requestParameteres = _select2Service.GetRequestParameters();
            var searchedValue = _select2Service.GetSearchTerm();

            var user = await GetCurrentUserAsync();

            return Ok(await _studentService.GetStudentSelect2(requestParameteres, StudentsToSelect2Struct(), StudentsToSelect2Filter(), searchedValue, coordinatorId: user.Id));
        }
        /// <summary>
        /// Retorna una estructura del select
        /// </summary>
        /// <returns>Retorna un Expression</returns>
        private static Expression<Func<Student, Select2Structs.Result>> StudentsToSelect2Struct()
            => (x) => new Select2Structs.Result
            {
                Id = x.Id,
                Text = x.User.FullName
            };

        /// <summary>
        /// Retorna un filter para el query
        /// </summary>
        /// <returns>Retorna un Func</returns>
        private static Func<Student, string[]> StudentsToSelect2Filter()
            => (x) => new string[]
            {
                x.User.UserName,
                x.User.FullName
            };

        /// <summary>
        /// Obtiene el detalle de un alumno matriculado en una sección
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("alumnos/{studentId}/cursos")]
        public async Task<IActionResult> GetStudentCourses(Guid studentId)
        {
            var currentTerm = await GetActiveTerm();
            return Ok(await _studentSectionService.GetAllAsModelA(studentId: studentId, termId: currentTerm.Id, acta: true));
        }

        /// <summary>
        /// Método para agregar un nuevo examen sustitutorio
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para el nuevo examen sustitutorio</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("nuevo")]
        public async Task<IActionResult> New(NewSubstituteExamViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var currentTerm = await GetActiveTerm();

            if (!await _studentSectionService.AnyByTermIdCourseIdStudentIdAndValidSubstituteExam(currentTerm.Id, model.CourseId, model.StudentId))
                return BadRequest("El estudiante aún no ha concluido el ciclo o no cuenta con el promedio suficiente para rendir el examen sustitutorio.");

            if (await _substituteExamService.AnyByCourseIdTermIdAndStudentId(model.CourseId, currentTerm.Id, model.StudentId))
                return BadRequest("El estudiante ya cuenta con un examen sustitorio para el curso indicado.");

            // solo un susti por curso

            var substitueExam = new SubstituteExam
            {
                CourseTermId = (await _courseTermService.GetByFilters(courseId: model.CourseId, termId: currentTerm.Id)).Id,
                StudentId = model.StudentId,
                Underpin = model.Underpin,
                PaymentReceipt = model.PaymentReceipt,
                Status = ConstantHelpers.SUBSTITUTE_EXAM_STATUS.REGISTERED
            };

            await _substituteExamService.InsertAsync(substitueExam);

            return Ok("La solicitud ha sido generada satisfactoriamente.");
        }

        /// <summary>
        /// Méotodo para actualizar los examenes sustitutorio
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del examen sustitutorio</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(EditSubstituteExamViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var currentTerm = await GetActiveTerm();

            if (!await _studentSectionService.AnyByTermIdCourseIdStudentIdAndValidSubstituteExam(currentTerm.Id, model.CourseId, model.StudentId))
                return BadRequest("El estudiante aún no ha concluido el ciclo o no cuenta con el promedio suficiente para rendir el examen sustitutorio.");

            if (await _substituteExamService.AnyByCourseIdTermIdAndStudentId(model.CourseId, currentTerm.Id, model.StudentId, model.Id))
                return BadRequest("El estudiante ya cuenta con un examen sustitorio para el curso indicado.");

            var substituteExam = await _substituteExamService.GetAsync(model.Id);

            if (substituteExam.Status == ConstantHelpers.SUBSTITUTE_EXAM_STATUS.EVALUATED)
                return BadRequest("El examen se encuentra registrado como evaluado.");

            substituteExam.CourseTermId = (await _courseTermService.GetByFilters(courseId: model.CourseId, termId: currentTerm.Id)).Id;
            substituteExam.StudentId = model.StudentId;
            substituteExam.Underpin = model.Underpin;
            substituteExam.PaymentReceipt = model.PaymentReceipt;
            substituteExam.Status = ConstantHelpers.SUBSTITUTE_EXAM_STATUS.REGISTERED;
            await _substituteExamService.UpdateAsync(substituteExam);

            return Ok("La solicitud ha sido actualizada satisfactoriamente.");
        }

        /// <summary>
        /// Mëtodo para eliminar un examen sustitutorio
        /// </summary>
        /// <param name="id">Identificador del examen sustitutorio</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var substituteExam = await _substituteExamService.GetAsync(id);

            if (substituteExam.Status == ConstantHelpers.SUBSTITUTE_EXAM_STATUS.EVALUATED)
                return BadRequest("El examen se encuentra registrado como evaluado.");

            await _substituteExamService.DeleteAsync(substituteExam);

            return Ok("La solicitud ha sido eliminada satisfactoriamente.");
        }
    }
}
