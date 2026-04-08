using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.SectionChangeViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/cambio-seccion")]
    public class SectionChangeController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly ISectionService _sectionService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITermService _termService;

        private readonly AkdemicContext _context;

        public SectionChangeController(
            IStudentSectionService studentSectionService,
            ISectionService sectionService,
            IDataTablesService dataTablesService,
            ITermService termService,
            AkdemicContext context
            )
        {
            _studentSectionService = studentSectionService;
            _sectionService = sectionService;
            _dataTablesService = dataTablesService;
            _context = context;
            _termService = termService;
        }

        #region -- Index --
        /// <summary>
        /// Vista inicial de la gestión de cambios de sección
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var term = await _termService.GetActiveTerm();
            if (term != null) return View((object)term.Name);
            return View((object)"");
        }
        /// <summary>
        /// Retorna la lista de secciones disponibles en el periodo
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="searchValue">Término a filtrar</param>
        /// <param name="withStudentsInProcess">Flag para mostrar secciones con alumnos pendientes de nota final</param>
        /// <returns>Objeto con lista de secciones</returns>
        [HttpGet("secciones/datatable")]
        public async Task<IActionResult> SectionDatatable(Guid? termId, Guid? facultyId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, string searchValue, bool withStudentsInProcess)
        {
            if (!termId.HasValue)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) return BadRequest();
                termId = term.Id;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledSectionsByTermDatatable(sentParameters, termId.Value, facultyId, careerId, academicProgramId, curriculumId, searchValue, User, null, withStudentsInProcess);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de cambio de sección para periodos antiguos
        /// </summary>
        /// <returns>Vista de cambio de sección en periodos antiguos</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
        [HttpGet("cambio-periodos-antiguos")]
        public IActionResult IndexAdmin()
        {
            if (!User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN))
                return RedirectToAction("Index", "SectionChange", new { area = "Admin" });

            return View();
        }

        #endregion

        #region -- Details --
        /// <summary>
        /// Retorna la vista detalle de la sección
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Vista del detalle de sección</returns>
        [HttpGet("seccion/{sectionId}/matriculados")]
        public async Task<IActionResult> Section(Guid sectionId)
        {
            var sectionCourse = await _sectionService.GetWithIncludes(sectionId);
            var model = new SectionViewModel
            {
                CourseTermId = sectionCourse.CourseTermId,
                Faculty = sectionCourse.CourseTerm.Course?.Career?.Faculty?.Name,
                Career = sectionCourse.CourseTerm.Course?.Career?.Name,
                Course = $"{sectionCourse.CourseTerm.Course?.Code} - {sectionCourse.CourseTerm.Course?.Name}",
                Section = sectionCourse.Code,
                Credits = sectionCourse.CourseTerm.Course?.Credits.ToString(),
                Vacancies = sectionCourse.Vacancies,
                EnrolledStudents = sectionCourse.StudentSections == null ? 0 : sectionCourse.StudentSections.Count(),
                AcademicProgram = sectionCourse.CourseTerm.Course.AcademicProgramId.HasValue ? sectionCourse.CourseTerm.Course.AcademicProgram.Name : "-"
            };
            ViewBag.SectionId = sectionId;
            return View(model);
        }
        /// <summary>
        /// Retorna la vista de detalle de una sección de un periodo antiguo
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Vista del detalle de la sección</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
        [HttpGet("cambio-periodos-antiguos/seccion/{sectionId}/matriculados")]
        public async Task<IActionResult> OldSection(Guid sectionId)
        {
            var sectionCourse = await _sectionService.GetWithIncludes(sectionId);
            var model = new SectionViewModel
            {
                CourseTermId = sectionCourse.CourseTermId,
                AdminView = true,
                TermFinished = sectionCourse.CourseTerm.Term.Status != ConstantHelpers.TERM_STATES.ACTIVE,
                Faculty = sectionCourse.CourseTerm.Course?.Career?.Faculty?.Name,
                Career = sectionCourse.CourseTerm.Course?.Career?.Name,
                Course = $"{sectionCourse.CourseTerm.Course?.Code} - {sectionCourse.CourseTerm.Course?.Name}",
                Section = sectionCourse.Code,
                Credits = sectionCourse.CourseTerm.Course?.Credits.ToString(),
                Vacancies = sectionCourse.Vacancies,
                EnrolledStudents = sectionCourse.StudentSections == null ? 0 : sectionCourse.StudentSections.Count(),
                AcademicProgram = sectionCourse.CourseTerm.Course.AcademicProgramId.HasValue ? sectionCourse.CourseTerm.Course.AcademicProgram.Name : "-"
            };
            ViewBag.SectionId = sectionId;
            return View("Section", model);
        }
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en la sección
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <param name="searchValue">Término a filtrar</param>
        /// <param name="studentSectionStatus">Estado del estudiante en la sección</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("seccion/{sectionId}/matriculados/datatable")]
        public async Task<IActionResult> SectionEnrolledReportDatatable(Guid sectionId, string searchValue, int? studentSectionStatus)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledStudentsBySectionDatatable(sentParameters, sectionId, searchValue, studentSectionStatus);
            return Ok(result);
        }
        /// <summary>
        /// Método para realizar el cambio de sección del estudiante
        /// </summary>
        /// <param name="model">Parámetros del estudiante y la sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("seccion/{sectionId}/cambiar-secciones")]
        public async Task<IActionResult> ChangeSections(StudentSectionChangeViewModel model)
        {
            var errorMessage = string.Empty;
            var studentSections = await _context.StudentSections.Where(x => x.SectionId == model.CurrentSectionId).ToArrayAsync();
            var courseTermId = await _context.CourseTerms.Where(x => x.Sections.Any(y => y.Id == model.CurrentSectionId)).Select(x => x.Id).FirstOrDefaultAsync();
            var tpmEnrollments = await _context.TmpEnrollments.Where(x => x.SectionId == model.CurrentSectionId).ToArrayAsync();

            //filter
            model.Details = model.Details.Where(x => x.NewSectionId != model.CurrentSectionId).ToList();

            if (!model.Details.Any())
                return BadRequest("<li>No ha realizado modificaciones en las secciones de los alumnos</li>");

            var sections = await _context.Sections.Where(x => x.CourseTermId == courseTermId)
                .Select(x => new
                {
                    x.Id,
                    TotalVacancies = x.Vacancies,
                    x.Code,
                    Available = (Convert.ToInt32(x.Vacancies) - x.StudentSections.Count())
                })
                .ToArrayAsync();

            var group = model.Details
                .GroupBy(x => x.NewSectionId)
                .Select(x => new
                {
                    count = x.Count(),
                    sectionId = x.Key
                })
                .ToArray();

            foreach (var item in group)
            {
                var section = sections.Where(x => x.Id == item.sectionId).FirstOrDefault();
                if (item.count > section.Available)
                {
                    errorMessage += "<li>";
                    errorMessage += $"La <strong>sección {section.Code}</strong> solo tiene disponible {section.Available} {(section.Available == 1 ? "vacante" : "vacantes")}, ";
                    errorMessage += $"sin embargo se estan enviando {item.count} estudiantes";
                    errorMessage += "</li>";
                }
            }

            if (!string.IsNullOrEmpty(errorMessage))
                return BadRequest(errorMessage);

            foreach (var item in model.Details)
            {
                var studentSection = studentSections.Where(x => x.StudentId == item.StudentId).FirstOrDefault();

                var tmpEnrollment = tpmEnrollments.Where(x => x.StudentId == item.StudentId).FirstOrDefault();

                if (tmpEnrollment != null)
                    tmpEnrollment.SectionId = item.NewSectionId;

                studentSection.SectionId = item.NewSectionId;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Método para crear una nueva sección del curso
        /// </summary>
        /// <param name="model">Parámetros de la nueva sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("agregar-seccion")]
        public async Task<IActionResult> AddSection(SectionViewModel model)
        {
            if (await _context.Sections.AnyAsync(y => y.CourseTermId == model.CourseTermId && y.Code == model.Code))
                return BadRequest("Ya existe una sección con el mismo código.");

            var section = new Section
            {
                CourseTermId = model.CourseTermId,
                Code = model.Code,
                Vacancies = (byte)model.Vacancies
            };

            await _sectionService.InsertAsync(section);
            return Ok();
        }
        /// <summary>
        /// Retorna la lista de secciones disponibles del curso a mostrar en la tabla
        /// </summary>
        /// <param name="sectionId">Id de la sección actual</param>
        /// <returns>Objeto con lista de secciones</returns>
        [HttpGet("curso/secciones-detalles")]
        public async Task<IActionResult> GetSections(Guid sectionId)
        {
            var section = await _sectionService.Get(sectionId);
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _sectionService.GetSectionsByCourseTermIdDatatable(parameters, section.CourseTermId);
            return Ok(result);
        }

        #endregion

        #region -- JSON --
        /// <summary>
        /// Retorna la lista de secciones disponibles para el cambio de sección
        /// </summary>
        /// <param name="sectionId">Id de la seccíón</param>
        /// <returns>Lista de secciones disponibles</returns>
        [HttpGet("obtener-secciones-disponibles/{sectionId}")]
        public async Task<IActionResult> GetSectionsAvailable(Guid sectionId)
        {
            var section = await _sectionService.Get(sectionId);
            var sectionsAvailable = await _sectionService.GetAvailableSectionsByCourseTermIdSelectClientSide(section.CourseTermId, sectionId);

            if (!sectionsAvailable.Any(y => y.Id == sectionId))
            {
                var result = sectionsAvailable.ToList();
                result.Add(new Select2Structs.Result
                {
                    Id = section.Id,
                    Text = section.Code,
                    Selected = true
                });

                result = result.OrderBy(x => x.Text).ToList();
                return Ok(result);
            }

            sectionsAvailable = sectionsAvailable.OrderBy(x => x.Text).ToList();
            return Ok(sectionsAvailable);
        }
        /// <summary>
        /// Retorna la lista de códigos de sección disponibles para crear una nueva sección
        /// </summary>
        /// <param name="courseTermId">Id del curso en el periodo</param>
        /// <returns>Lista de códigos de sección</returns>
        [HttpGet("obtener-codigo-seccion-disponibles/{courseTermId}")]
        public async Task<IActionResult> GetSectionCodesAvailable(Guid courseTermId)
        {
            var codes = await _context.SectionCodes.Select(x => x.Description).ToListAsync();
            var sections = await _context.Sections.Where(x => x.CourseTermId == courseTermId).Select(x => x.Code).ToListAsync();

            var result = codes.Where(x => !sections.Any(y => y == x))
                .Select(x => new Select2Structs.Result
                {
                    Id = x,
                    Text = x
                })
                .ToList();

            return Ok(result);
        }


        #endregion
    }
}
