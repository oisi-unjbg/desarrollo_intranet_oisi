using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentRectificationViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/rectificacion-matricula")]
    public class EnrollmentRectificationController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITermService _termService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly ICareerService _careerService;
        private readonly ISectionService _sectionService;
        private readonly IAdminEnrollmentService _adminEnrollmentService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IDirectedCourseService _directedCourseService;
        private readonly IDirectedCourseStudentService _directedCourseStudentService;
        private readonly IPaymentService _paymentService;
        private readonly IExtraordinaryEvaluationStudentService _extraordinaryEvaluationStudentService;

        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public EnrollmentRectificationController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
                   IOptions<CloudStorageCredentials> storageCredentials,
                   IStudentService studentService,
                   ITmpEnrollmentService tmpEnrollmentService,
                   ICareerService careerService,
                   ITermService termService,
                   IStudentSectionService studentSectionService,
                   IAcademicYearCourseService academicYearCourseService,
                   ISectionService sectionService,
                   IAdminEnrollmentService adminEnrollmentService,
                   IDirectedCourseService directedCourseService,
                   IDirectedCourseStudentService directedCourseStudentService,
                   IEnrollmentTurnService enrollmentTurnService,
                   IExtraordinaryEvaluationStudentService extraordinaryEvaluationStudentService,
                   IPaymentService paymentService) : base(dataTablesService, userManager)
        {
            _storageCredentials = storageCredentials;

            _studentService = studentService;
            _studentSectionService = studentSectionService;
            _termService = termService;
            _academicYearCourseService = academicYearCourseService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _careerService = careerService;
            _sectionService = sectionService;
            _adminEnrollmentService = adminEnrollmentService;
            _enrollmentTurnService = enrollmentTurnService;
            _directedCourseService = directedCourseService;
            _directedCourseStudentService = directedCourseStudentService;
            _paymentService = paymentService;
            _extraordinaryEvaluationStudentService = extraordinaryEvaluationStudentService;
        }
        /// <summary>
        /// Vista inicial de la gestión de rectificación de matrículas
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes disponibles para una recitificación de matrícula
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">id de la facultad</param>
        /// <param name="career">Id de la escuela profesional</param>
        /// <param name="type">Estado del estudiante</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, int? type, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsWithCreditsDataDatatable(sentParameters, term, faculty, career, type, search, true, User);
            return Ok(result);
        }
        /// <summary>
        /// Método para buscar estudiantes por código o nombre y los retorna en formato para elementos Select2
        /// </summary>
        /// <param name="term">Término a buscar</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term)
        {
            var students = await _studentService.SearchStudentByTerm(term, null, User);
            return Ok(new { items = students });
        }
        /// <summary>
        /// Retorna la lista de cursos matriculados del estudiante en el periodo
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Lista de cursos</returns>
        [HttpGet("alumnos/detalle/{studentId}/{termId}")]
        public async Task<IActionResult> GetStudentSections(Guid studentId, Guid termId)
        {
            var studentSections = await _studentSectionService.GetAll(studentId, termId);
            var result = studentSections.Select(ss => new
            {
                code = ss.Section.CourseTerm.Course.Code,
                course = ss.Section.CourseTerm.Course.Name,
                section = ss.Section.Code,
                credits = ss.Section.CourseTerm.Course.Credits
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Retorna la vista de edición de la matrícula de un estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Vista de edición de matrícula</returns>
        [HttpGet("alumno/editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var term = await _termService.GetActiveTerm();

            if (term == null)
            {
                ErrorToastMessage("No cuenta con un periodo académico activo");
                return RedirectToAction("Index");
            }

            var student = await _studentService.GetStudentWithCareerAndUser(id);
            var turn = await _enrollmentTurnService.GetStudentTurn(student.Id, term.Id);

            var hasStudentSections = await _studentSectionService.HasStudentSections(id, term.Id);

            if (!hasStudentSections)
            {
                ErrorToastMessage("El estudiante debe tener una matrícula realizada, para poder usar la rectificación de matrícula");
                return RedirectToAction("Index");
            }

            var isCustomEnrollment = false;
            if (turn != null) isCustomEnrollment = turn.IsRectificationActive;

            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(id, term.Id);

            var hasPendingChanges = await _tmpEnrollmentService.HasPendingRectificationChanges(id);
            var maxCredits = enrollmentTurn != null ? enrollmentTurn.CreditsLimit : await _enrollmentTurnService.GetStudentCreditsWithoutTurn(id);

            var credits = await _studentService.GetApprovedCreditsByStudentId(id);

            var model = new EditViewModel
            {
                Id = student.Id,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                RectificationAvailable = term.RectificationStartDate.Date <= DateTime.UtcNow.Date && DateTime.UtcNow.Date <= term.RectificationEndDate.Date,
                IsCustomEnrollment = isCustomEnrollment,
                Observations = isCustomEnrollment ? turn.Observations : "",
                HasPendingChanges = hasPendingChanges,
                Curriculum = student.Curriculum.Code,
                CurriculumId = student.CurriculumId,
                MaxCredits = maxCredits,
                ApprovedCredits = credits,
                AcademicProgram = student.AcademicProgramId.HasValue ? student.AcademicProgram.Name : "",
                CareerNumber = student.CareerNumber,
            };

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de cursos disponibles del estudiante para su matrícula
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos</returns>
        [HttpGet("alumno/{id}/cursos-disponibles")]
        public async Task<IActionResult> GetAvailableCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetAvailableCoursesStudentDatatable(sentParameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el horario del estudiante en formato para FullCalendar
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Objeto con horario del estudiante</returns>
        [HttpGet("alumno/{id}/horario")]
        public async Task<IActionResult> GetStudentSchedule(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _tmpEnrollmentService.GetStudentDataFullCalendar(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la matrícula temporal del estudiante en los cursos
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos temporales</returns>
        [HttpGet("alumno/{id}/cursos")]
        public async Task<IActionResult> GetStudentTmpEnrollments(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _tmpEnrollmentService.GetStudentDataDatatableClientSide(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos matriculados del estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos matriculados</returns>
        [HttpGet("alumno/{id}/cursos-matriculados")]
        public async Task<IActionResult> GetStudentCourses(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetStudentSectionDatatableClientSide(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos dirigidos matriculados
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos dirigidos</returns>
        [HttpGet("alumno/{id}/cursos-dirigidos")]
        public async Task<IActionResult> GetStudentDirectedCourses(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _directedCourseService.GetAllByStudentAndTerm(term.Id, id);
            return Ok(result);
        }
        /// <summary>
        /// Método para eliminar un curso dirigido del estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="directedcourseid">Id de la matrícula del estudiante</param>
        /// <returns></returns>
        [HttpPost("alumno/{id}/cursos-dirigidos/eliminar/{directedcourseid}")]
        public async Task<IActionResult> DeleteDirectedCourseStudent(Guid id, Guid directedcourseid)
        {
            var term = await _termService.GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var directedcoursestudent = await _studentSectionService.Get(directedcourseid);
            var section = await _sectionService.GetWithCourseTermAndCourse(directedcoursestudent.SectionId);
            var activityLog = $"Eliminar curso dirigido: {section.CourseTerm.Course.Code} - {section.CourseTerm.Course.Name}; " + Environment.NewLine;

            var adminEnrollment = await _adminEnrollmentService.GetAdminPendingEnrollmentRectification(id, userId, term.Id);
            await _studentSectionService.DeleteById(directedcourseid);
            await _paymentService.DeleteDirectedCourseStudentPayments(directedcourseid);

            if (adminEnrollment != null)
            {
                adminEnrollment.IsRectification = true;
                adminEnrollment.ActivityLog = adminEnrollment.ActivityLog + activityLog;
                await _adminEnrollmentService.Update(adminEnrollment);
            }
            else
            {
                adminEnrollment = new AdminEnrollment
                {
                    UserId = userId,
                    StudentId = id,
                    TermId = term.Id,
                    ActivityLog = activityLog,
                    IsRectification = true
                };
                await _adminEnrollmentService.Insert(adminEnrollment);
            }

            return Ok();
        }
        /// <summary>
        /// Retorna la lista de secciones disponibles del curso. Indica si existen cruces o si ya estan seleccionadas.
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Lista de secciones</returns>
        [HttpGet("curso/{courseId}/secciones/{studentId}")]
        public async Task<IActionResult> GetCourseSections(Guid studentId, Guid courseId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var term = await _termService.GetActiveTerm();
            var data = await _sectionService.GetStudentAvailableSectionsDatatable(sentParameters, studentId, courseId, term.Id);

            //var result = GetDataTablePaginationObject(data.coun, data);
            return Ok(data);
        }
        /// <summary>
        /// Retorna la información del curso seleccionado
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>objeto con la información del curso</returns>
        [HttpGet("curso/{courseId}/informacion/{studentId}")]
        public async Task<IActionResult> GetCourseInformation(Guid studentId, Guid courseId)
        {
            var student = await _studentService.Get(studentId);

            var academicYearCourse = await _academicYearCourseService
                .GetWithCourseAndCurriculum(courseId, student.CurriculumId);

            var result = new
            {
                code = academicYearCourse.Course.Code,
                course = academicYearCourse.Course.Name,
                curriculum = $"{academicYearCourse.Curriculum.Year}-{academicYearCourse.Curriculum.Code}",
                academicyear = academicYearCourse.AcademicYear
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para asignar una nueva matrícula temporal al estudiante
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Id del curso</returns>
        [HttpPost("alumno/seccion/asignar")]
        public async Task<IActionResult> CreateTmpEnrollment(Guid studentId, string sectionId)
        {
            if (string.IsNullOrEmpty(sectionId)) return BadRequest("Debe seleccionar una sección");
            var identifiers = sectionId.Split('|');

            var tmpEnrollment = new TmpEnrollment
            {
                SectionId = new Guid(identifiers[0]),
                StudentId = studentId,
                IsAdminRectification = true
            };

            if (identifiers.Count() == 2)
            {
                if (new Guid(identifiers[1]) != Guid.Empty)
                    tmpEnrollment.SectionGroupId = new Guid(identifiers[1]);
            }
            var result = await _tmpEnrollmentService.Insert(tmpEnrollment);
            if (!result.Item1) return BadRequest(result.Item2);

            var section = await _sectionService.GetWithCourseTermCareer(tmpEnrollment.SectionId);
            var activityLog = $"Asignar curso temporal: {section.CourseTerm.Course.Name} - {section.CourseTerm.Course.Code}; " + System.Environment.NewLine;

            var term = await _termService.GetActiveTerm();
            var userId = _userManager.GetUserId(User);
            var adminEnrollment = await _adminEnrollmentService.GetAdminPendingEnrollmentRectification(studentId, userId, term.Id);
            if (adminEnrollment != null)
            {
                adminEnrollment.IsRectification = true;
                adminEnrollment.ActivityLog = adminEnrollment.ActivityLog + activityLog;
                await _adminEnrollmentService.Update(adminEnrollment);
            }
            else
            {
                adminEnrollment = new AdminEnrollment
                {
                    UserId = userId,
                    StudentId = studentId,
                    TermId = term.Id,
                    ActivityLog = activityLog,
                    IsRectification = true
                };
                await _adminEnrollmentService.Insert(adminEnrollment);
            }
            return Ok(section.CourseTerm.CourseId);
        }
        /// <summary>
        /// Método para eliminar la matrícula de un estudiante en una sección
        /// </summary>
        /// <param name="id">Id de la matrícula en la sección</param>
        /// <returns>Id del curso eliminado</returns>
        [HttpPost("alumno/seccion/eliminar")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            var userId = _userManager.GetUserId(User);
            var result = await _tmpEnrollmentService.DeleteWithValidations(id, userId);
            if (!result.Item1) return BadRequest(result.Item2);

            var tmpEnrollment = await _tmpEnrollmentService.Get(id);
            var section = await _sectionService.GetWithCourseTermCareer(tmpEnrollment.SectionId);

            return Ok(section.CourseTerm.CourseId);
        }
        /// <summary>
        /// Método para confirmar la rectificación de matrícula del estudiante
        /// </summary>
        /// <param name="model">Parámetros del estudiante</param>
        /// <returns></returns>
        [HttpPost("alumno/confirmar")]
        public async Task<IActionResult> ConfirmEnrollment(ConfirmViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Debe completar los campos requeridos");

            var term = await _termService.GetActiveTerm();

            var fileName = "";
            var fileUrl = "";

            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                fileName = model.File.FileName;
                fileUrl = await storage.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ADMIN_ENROLLMENT,
                    Path.GetExtension(model.File.FileName), ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);
            }

            var userId = _userManager.GetUserId(User);
            var result = await _studentSectionService.ConfirmEnrollmentRectification(model.Id, term.Id, userId, fileName, fileUrl, model.Observations);

            if (!result.Item1) return BadRequest(result.Item2);
            return Ok();
        }
        /// <summary>
        /// Retorna la lista de observaciones de la matrícula del estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de observaciones</returns>
        [HttpGet("observaciones/{id}")]
        public async Task<IActionResult> GetAdminObservations(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _adminEnrollmentService.GetDataDatatableClientSide(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Método para descargar el archivo adjunto de la observación
        /// </summary>
        /// <param name="id">Id de la observación</param>
        /// <returns>Archivo</returns>
        [HttpGet("observaciones/{id}/descargar")]
        public async Task DownloadAdminEnrollment(Guid id)
        {
            var file = await _adminEnrollmentService.FindById(id);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = file.FileUrl.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ADMIN_ENROLLMENT, storageName);

                // Download file
                var fileName = file.Filename;

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }
        /// <summary>
        /// Retorna el historial académico del estudiante hasta la fecha
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de notas</returns>
        [HttpGet("alumno/{id}/historial-academico")]
        public async Task<IActionResult> GetCurriculumCourses(Guid id)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumCoursesDatatable(sentParameters, id);

            return Ok(result);
        }
    }
}
