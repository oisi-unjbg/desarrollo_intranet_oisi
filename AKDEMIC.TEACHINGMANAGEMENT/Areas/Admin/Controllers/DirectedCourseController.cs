using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.DirectedCourseViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using System.IO;
using System.Linq;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN+ "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Route("admin/cursos-dirigidos")]
    public class DirectedCourseController : BaseController
    {
        private readonly IDirectedCourseService _directedCourseService;
        private readonly IDirectedCourseStudentService _directedCourseStudentService;
        private readonly ISectionService _sectionService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly ICourseTermService _courseTermService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly AkdemicContext _context;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public DirectedCourseController(IDataTablesService dataTablesService,
            IDirectedCourseService directedCourseService,
            IUserService userService,
            ICourseTermService courseTermService,
            ITeacherSectionService teacherSectionService,
            AkdemicContext context,
            IDirectedCourseStudentService directedCourseStudentService,
            ISectionService sectionService,
            IOptions<CloudStorageCredentials> storageCredentials) : base()
        {
            _userService = userService;
            _courseTermService = courseTermService;
            _teacherSectionService = teacherSectionService;
            _context = context;
            _dataTablesService = dataTablesService;
            _directedCourseService = directedCourseService;
            _directedCourseStudentService = directedCourseStudentService;
            _sectionService = sectionService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Vista principal de los curso dirigidos
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public async Task<IActionResult> Index()
        {
            var term = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Name).FirstOrDefaultAsync();
            ViewBag.Term = term;
            return View();
        }

        /// <summary>
        /// Obtiene el listado de los curso dirigidos para ser usado en tablas
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDataTable(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _sectionService.GetDirectedSectionsDatatable(sentParameters, search, User);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el docente asignado del curso dirigido
        /// </summary>
        /// <param name="id">Identificador de la sección<param>
        /// <returns>Retorna un Ok con los datos del docente</returns>
        [HttpGet("get-docente-asignado")]
        public async Task<IActionResult> GetDirectedCourseDetail(Guid id)
        {
            var teacherSection = await _context.TeacherSections.Where(x => x.SectionId == id)
                .Select(x => new
                {
                    id = x.Teacher.UserId,
                    text = x.Teacher.User.FullName
                })
                .FirstOrDefaultAsync();

            var resolution = await _context.Resolutions.Where(x => x.TableName == "Section" && x.KeyValue == id)
                .Select(x => new
                {
                    x.FilePath,
                    x.Number
                })
                .FirstOrDefaultAsync();

            var result = new
            {
                teacherSection,
                resolution
            };

            return Ok(result);
        }

        /// <summary>
        /// Asigna un docente a un curso dirigido
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del curso dirigido</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no asignar al docente.</returns>
        [HttpPost("asignar-docente")]
        public async Task<IActionResult> DirectedCourseTeacher(DirectedCourseTeacherViewModel model)
        {
            var section = await _sectionService.Get(model.Id);

            if (!section.IsDirectedCourse)
                return BadRequest("Solo se permite actualizar secciones de cursos dirigidos.");

            if (model.ResolutionFile != null && string.IsNullOrEmpty(model.ResolutionNumber))
                return BadRequest("Es necesario ingresar el número de resolución.");

            var teacherSections = await _context.TeacherSections.Where(x => x.SectionId == section.Id).ToListAsync();

            if (teacherSections.Any())
            {
                _context.TeacherSections.RemoveRange(teacherSections);
            }

            if (!string.IsNullOrEmpty(model.TeacherId))
            {
                var teacherSection = new TeacherSection
                {
                    TeacherId = model.TeacherId,
                    SectionId = section.Id,
                    IsPrincipal = true
                };

                await _context.TeacherSections.AddAsync(teacherSection);
            }

            if (model.ResolutionFile != null || !string.IsNullOrEmpty(model.ResolutionNumber))
            {
                var user = await _userService.GetUserByClaim(User);

                var resolution = await _context.Resolutions.Where(x => x.TableName == "Section" && x.KeyValue == section.Id).FirstOrDefaultAsync();

                if (resolution is null)
                {
                    resolution = new Resolution
                    {
                        TableName = "Section",
                        IssueDate = DateTime.UtcNow,
                        UserName = user.UserName,
                        KeyValue = section.Id,
                        Description = "Resolución Curso Dirigido"
                    };

                    await _context.Resolutions.AddAsync(resolution);
                }

                resolution.Number = model.ResolutionNumber;

                if (model.ResolutionFile != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    resolution.FilePath = await storage.UploadFile(model.ResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
                    Path.GetExtension(model.ResolutionFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
