using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.DirectedCourseEnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/matricula-cursos-dirigidos")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    public class DirectedCourseEnrollmentController : BaseController
    {
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IPaymentService _paymentService;
        private readonly ICourseService _courseService;
        private readonly ICourseTermService _courseTermService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IStudentObservationService _studentObservationService;
        private readonly ISectionService _sectionService;
        private readonly IAdminEnrollmentService _adminEnrollmentService;

        public DirectedCourseEnrollmentController(IDataTablesService dataTablesService,
           ITermService termService,
            IStudentService studentService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IEnrollmentTurnService enrollmentTurnService,
            ICourseService courseService, ICourseTermService courseTermService, IStudentSectionService studentSectionService,
            ISectionService sectionService, IStudentObservationService studentObservationService,
            IPaymentService paymentService, IAdminEnrollmentService adminEnrollmentService, UserManager<ApplicationUser> userManager) : base(dataTablesService, userManager)
        {
            _termService = termService;
            _studentService = studentService;
            _storageCredentials = storageCredentials;
            _enrollmentTurnService = enrollmentTurnService;
            _courseService = courseService;
            _paymentService = paymentService;
            _courseTermService = courseTermService;
            _studentSectionService = studentSectionService;
            _sectionService = sectionService;
            _studentObservationService = studentObservationService;
            _adminEnrollmentService = adminEnrollmentService;
        }
        /// <summary>
        /// Retorna la vista inicial de la Matrícula en Cursos Dirigidos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de cursos con secciones dirigidas habilitadas según los filtros del usuario
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="curriculumId">Id del plan</param>
        /// <param name="cycle">Id del ciclo</param>
        /// <param name="search">Término a filtrar</param>
        /// <param name="programId">Id del programa académico</param>
        /// <returns>Lista de cursos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? careerId, Guid? curriculumId, int? cycle, string search, Guid? programId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _courseService.GetCoursesDatatable(sentParameters, careerId, programId, curriculumId, cycle, search);

            return Ok(result);
        }

        /// <summary>
        /// Muestra la vista de edición de un curso 
        /// </summary>
        /// <param name="id">Id del curso</param>
        /// <returns>Vista de edición</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var course = await _courseService.GetCourseEditTemplate(id);
            var model = new EditViewModel
            {
                AcademicProgram = course.AcademicProgram,
                Career = course.Career,
                Course = course.Course,
                CourseId = course.CourseId
            };

            return View(model);
        }

        [HttpGet("{id}/editar/get-alumnos")]
        public async Task<IActionResult> GetStudentSections(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetDirectedCourseStudentsDatatableClientSide(id, term.Id);
            //var result = await _directedCourseStudentService.GetStudentsByCourseAndTerm(id, term.Id);
            return Ok(result);
        }

        [HttpGet("buscar-alumno")]
        public async Task<IActionResult> SearchStudent(Guid courseId, string search)
        {
            var students = await _studentService.SearchEnabledStudentForCourseByTerm(search, courseId, User);
            return Ok(new { items = students });
        }

        [HttpPost("{id}/editar/asignar-alumno")]
        public async Task<IActionResult> CreateStudentSection(Guid id, StudentSectionViewModel model)
        {
            var term = await _termService.GetActiveTerm();
            var student = await _studentService.Get(model.StudentId);

            var courseTerm = await _courseTermService.GetFirstByCourseAndeTermId(model.CourseId, term.Id);
            if (courseTerm == null)
            {
                courseTerm = new CourseTerm
                {
                    CourseId = model.CourseId,
                    TermId = term.Id,
                    //CoordinatorId = model.TeacherId
                };
                await _courseTermService.InsertAsync(courseTerm);
            }

            //verificar si este estudiante esta en el curso dirigido
            var activeRequest = await _studentSectionService.GetByStudentAndCourseTerm(student.Id, courseTerm.Id);
            if (activeRequest != null && activeRequest.Status != ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                return BadRequest("Cuenta con una solicitud pendiente del curso dirigido");

            //verificar si ha solicitado mas de 2 vecs
            var attempts = await _studentSectionService.CountDirectedCourseAttempts(student.Id, model.CourseId);
            if (attempts >= 2) return BadRequest("Ya solicito el curso dirigido 2 veces o más");

            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);
            if (enrollmentTurn != null)
            {
                enrollmentTurn.ConfirmationDate = DateTime.UtcNow;
                enrollmentTurn.IsConfirmed = true;
            }
            else
            {
                var credits = await _enrollmentTurnService.GetStudentCreditsWithoutTurn(student.Id);
                enrollmentTurn = new EnrollmentTurn
                {
                    TermId = term.Id,
                    StudentId = student.Id,
                    ConfirmationDate = DateTime.UtcNow,
                    IsConfirmed = true,
                    Time = DateTime.UtcNow,
                    CreditsLimit = credits,
                    IsOnline = false
                };
            }

            var userId = _userManager.GetUserId(User);

            var observation = new StudentObservation
            {
                Observation = $"Matrícula en curso dirigido con resolución {model.Resolution}",
                StudentId = model.StudentId,
                Type = ConstantHelpers.OBSERVATION_TYPES.OBSERVATION,
                UserId = userId,
                TermId = term != null ? term.Id : (Guid?)null
            };

            if (model.ResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                observation.File = await storage.UploadFile(model.ResolutionFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INTRANET_FILES,
                    Path.GetExtension(model.ResolutionFile.FileName), ConstantHelpers.FileStorage.SystemFolder.INTRANET);
            }
            await _studentObservationService.Insert(observation);

            var adminEnrollment = new AdminEnrollment
            {
                StudentId = model.StudentId,
                TermId = term.Id,
                UserId = userId,
                WasApplied = true
            };
            await _adminEnrollmentService.Insert(adminEnrollment);

            var sections = await _sectionService.GetAllByCourseAndTerm(model.CourseId, term.Id);

            var directedCourseSection = sections.FirstOrDefault(x => x.IsDirectedCourse);
            if (directedCourseSection == null)
            {
                directedCourseSection = new Section
                {
                    CourseTermId = courseTerm.Id,
                    Code = "DIRIGIDO",
                    IsDirectedCourse = true,
                    Vacancies = 99
                };

                await _sectionService.InsertAsync(directedCourseSection);
            }

            var studentSection = new StudentSection
            {
                StudentId = student.Id,
                SectionId = directedCourseSection.Id
            };

            await _studentSectionService.Insert(studentSection);
            await _paymentService.InsertDirectedCourseStudentPayment(studentSection.Id, student.UserId);
            return Ok();
        }

        [HttpPost("editar/remover-alumno")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            //await _directedCourseStudentService.DeleteById(id);
            await _studentSectionService.DeleteById(id);
            await _paymentService.DeleteDirectedCourseStudentPayments(id);
            return Ok();
        }
    }
}
