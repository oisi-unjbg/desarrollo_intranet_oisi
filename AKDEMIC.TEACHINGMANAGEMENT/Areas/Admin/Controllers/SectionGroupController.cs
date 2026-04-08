using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SectionGroupViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/gestion-grupos-seccion")]
    public class SectionGroupController : BaseController
    {
        private readonly ISectionGroupService _sectionGroupService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ISectionService _sectionService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _converter;
        private readonly ICourseService _courseService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly AkdemicContext _context;

        public SectionGroupController(
            ISectionGroupService sectionGroupService,
            IDataTablesService dataTablesService,
            ISectionService sectionService,
            ITeacherSectionService teacherSectionService,
            IStudentSectionService studentSectionService,
            IViewRenderService viewRenderService,
            IConverter converter,
            ICourseService courseService,
            ITmpEnrollmentService tmpEnrollmentService,
            IClassScheduleService classScheduleService,
            IWebHostEnvironment webHostEnvironment, 
            AkdemicContext context
            )
        {
            _sectionGroupService = sectionGroupService;
            _dataTablesService = dataTablesService;
            _sectionService = sectionService;
            _teacherSectionService = teacherSectionService;
            _studentSectionService = studentSectionService;
            _viewRenderService = viewRenderService;
            _converter = converter;
            _courseService = courseService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _classScheduleService = classScheduleService;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        public IActionResult Index()
            => View();

        //Grupos
        /// <summary>
        /// Listado de los sub-grupos 
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos de los sub-grupos</returns>
        [HttpGet("get-grupos")]
        public async Task<IActionResult> GetSectionGroupDatatable(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _sectionGroupService.GetSectionGroupDatatable(parameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles del sub-grupo
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Retorna un objeto con los datos del sub-grupo</returns>
        [HttpGet("get-grupo-seccion")]
        public async Task<IActionResult> GetSectionGroup(Guid id)
        {
            var entity = await _sectionGroupService.Get(id);
            return Ok(entity);
        }

        /// <summary>
        /// Método para agregar un sub-grupo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo sub-grupo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar el sub-grupo.</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> AddSectionGroup(SectionGroupViewModel model)
        {
            if (await _sectionGroupService.AnyByCode(model.Code))
                return BadRequest($"Ya se encuentra un grupo registrado con el codigo {model.Code}");

            var sectionGroup = new SectionGroup
            {
                Code = model.Code,
                Description = model.Description
            };

            await _sectionGroupService.Insert(sectionGroup);
            return Ok();
        }

        /// <summary>
        /// Método para editar el sub-grupo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del sub-grupo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar el sub-grupo.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditSectionGroup(SectionGroupViewModel model)
        {
            if (await _sectionGroupService.AnyByCode(model.Code, model.Id))
                return BadRequest($"Ya se encuentra un grupo registrado con el codigo {model.Code}");

            var entity = await _sectionGroupService.Get(model.Id.Value);
            entity.Code = model.Code;
            entity.Description = model.Description;
            await _sectionGroupService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar el sub-grupo
        /// </summary>
        /// <param name="id">Identificador del sub-grupo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el sub-grupo.</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _sectionGroupService.Get(id);

            if (entity is null)
                return BadRequest("No se ha encontrado el grupo seleccionada.");

            try
            {
                await _sectionGroupService.Delete(entity);
            }
            catch (Exception)
            {
                return BadRequest($"El grupo {entity.Code} tiene informacion relacionada.");
            }

            return Ok();
        }

        //Asignacion de Alumnos

        /// <summary>
        /// Obtiene las secciones habilitadas que tienen horarios con sub-grupos asignados
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con la información de las secciones para ser usado en tablas</returns>
        [HttpGet("get-secciones")]
        public async Task<IActionResult> GetSections(Guid? careerId, Guid? academicProgramId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _sectionService.GetSectionsToAssignSectionGroup(parameters, careerId, academicProgramId, searchValue, User);
            return Ok(result);
        }

        /// <summary>
        /// Vista donde se muestran detalles de la sección y los sub-grupos posibles.
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("asignacion/seccion/{sectionId}")]
        public async Task<IActionResult> Assignment(Guid sectionId)
        {
            ViewBag.SectionId = sectionId;
            var classSchedules = await _classScheduleService.GetAllBySection(sectionId);
            var section = await _sectionService.GetWithCourseTermAndCourse(sectionId);
            var model = new SectionViewModel
            {
                SectionId = sectionId,
                Course = section.CourseTerm.Course.FullName,
                Section = section.Code,
                Groups = classSchedules.Where(x => x.SectionGroupId.HasValue).GroupBy(x => x.SectionGroupId)
                .Select(x => new GroupViewModel
                {
                    GroupCode = x.Select(y => y.SectionGroup.Code).FirstOrDefault(),
                    SectionGroupId = x.Key.Value
                })
                .OrderBy(x => x.GroupCode)
                .ToList()
            };

            var sectionGroups = model.Groups.Select(x => x.SectionGroupId).ToList();

            if (sectionGroups.Any())
            {
                var studentSectionsToRemoveSectionGroup = await _context.StudentSections.Where(x => x.SectionId == sectionId && x.SectionGroupId.HasValue && !sectionGroups.Contains(x.SectionGroupId.Value)).ToListAsync();
                if (studentSectionsToRemoveSectionGroup.Any())
                {
                    studentSectionsToRemoveSectionGroup.ForEach(x => x.SectionGroupId = null);
                    await _context.SaveChangesAsync();
                }
            }

            return View(model);
        }

        /// <summary>
        /// Listado de alumnos de la sección
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <param name="sectionGroupId">Identificador del sub-grupo</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos de los alumnos para ser usado en tablas.</returns>
        [HttpGet("get-alumnos-seccion")]
        public async Task<IActionResult> GetStudentSections(Guid sectionId, Guid? sectionGroupId, string searchValue = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetStudentSectionsWithSectionGroupDatatable(parameters, sectionId, sectionGroupId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Método para agrupar alfabéticamente a los alumnos de la sección en sus respectivos sub-grupos asignados.
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no asignar a los alumnos a cada sub-grupo.</returns>
        [HttpPost("agrupar-alfabeticamente")]
        public async Task<IActionResult> GroupAlphabetically(Guid sectionId)
        {
            await _studentSectionService.GroupAlphabeticallyInSectionGroups(sectionId);
            return Ok();
        }

        /// <summary>
        /// Método para cambiar el sub-grupo de un alumno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del sub-grupo asignado al alumno</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no asignar al alumno al sub-grupo.</returns>
        [HttpPost("editar-alumno-seccion")]
        public async Task<IActionResult> EditStudentSection(StudentSectionViewModel model)
        {
            var studentSection = await _studentSectionService.Get(model.StudentSectionId);
            studentSection.SectionGroupId = model.SectionGroupId;
            await _studentSectionService.Update(studentSection);

            var tpmEnrollment = await _tmpEnrollmentService.GetByStudentAndSection(studentSection.StudentId, studentSection.SectionId);

            if (tpmEnrollment != null)
            {
                tpmEnrollment.SectionGroupId = model.SectionGroupId;
                await _tmpEnrollmentService.Update(tpmEnrollment);
            }


            return Ok();
        }

        /// <summary>
        /// Obtiene el sub-grupo al que pertece el alumno
        /// </summary>
        /// <param name="id">Identificador del alumno-sección</param>
        /// <returns>Retorna un objeto con los datos del sub-grupo asignado</returns>
        [HttpGet("get-alumno-seccion")]
        public async Task<IActionResult> GetStudentSection(Guid id)
        {
            var studentSection = await _studentSectionService.Get(id);
            var data = new
            {
                sectionGroupId = studentSection.SectionGroupId
            };

            return Ok(data);
        }

        [HttpGet("reporte-sub-grupo-seccion-excel/{sectionId}/{sectionGroupId}")]
        public async Task<IActionResult> GetReportExcelBySection(Guid sectionId, Guid sectionGroupId)
        {
            var section = await _context.Sections.Where(x => x.Id == sectionId).FirstOrDefaultAsync();
            var course = await _context.CourseTerms.Where(x => x.Id == section.CourseTermId).Select(x => x.Course).FirstOrDefaultAsync();
            var subGroup = await _context.SectionGroups.Where(x => x.Id == sectionGroupId).FirstOrDefaultAsync();

            var students = await _context.StudentSections
                .Where(x => x.SectionId == sectionId && x.SectionGroupId == sectionGroupId)
                .Select(x => new
                {
                    fullName = x.Student.User.FullName,
                    username = x.Student.User.UserName,
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre Completo");

            foreach (var item in students)
            {
                dt.Rows.Add(item.username, item.fullName);
            }

            dt.AcceptChanges();

            var fileName = $"Listado de alumnos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);

                var ws = wb.Worksheet(dt.TableName);
                ws.Row(1).InsertRowsAbove(7);

                ws.Cell(1, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(1, 1).Style.Font.FontSize = 12;
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A1:B1").Merge();

                ws.Cell(2, 1).Value = "Listado de alumnos";
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A2:B2").Merge();

                ws.Cell(4, 1).Value = "Curso";
                ws.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(4, 1).Style.Font.Bold = true;

                ws.Cell(4, 2).Value = course.FullName;
                ws.Cell(4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(4, 2).Style.Font.Bold = true;

                ws.Cell(5, 1).Value = "Sección";
                ws.Cell(5, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(5, 1).Style.Font.Bold = true;

                ws.Cell(5, 2).Value = $"'{section.Code}";
                ws.Cell(5, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(5, 2).Style.Font.Bold = true;

                ws.Cell(6, 1).Value = "Sub Grupo";
                ws.Cell(6, 1).Style.Font.Bold = true;
                ws.Cell(6, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Cell(6, 2).Value = $"'{subGroup.Code}";
                ws.Cell(6, 2).Style.Font.Bold = true;
                ws.Cell(6, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("reporte-sub-grupo-seccion-pdf/{sectionId}/{sectionGroupId}")]
        public async Task<IActionResult> GetReportPdfBySection(Guid sectionId , Guid sectionGroupId)
        {
            var model = new SectionGroupReportViewModel();
            var section = await _context.Sections.Where(x => x.Id == sectionId).FirstOrDefaultAsync();
            var course = await _context.CourseTerms.Where(x => x.Id == section.CourseTermId).Select(x => x.Course).FirstOrDefaultAsync();
            var subGroup = await _context.SectionGroups.Where(x => x.Id == sectionGroupId).FirstOrDefaultAsync();

            model.Section = section.Code;
            model.Course = course.FullName;
            model.SectionGroup = subGroup.Code;
            model.Img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var students = await _context.StudentSections
                .Where(x => x.SectionId == sectionId && x.SectionGroupId == sectionGroupId)
                .Select(x => new StudentSectionViewModel
                {
                    FullName = x.Student.User.FullName,
                    UserName = x.Student.User.UserName,
                })
                .ToListAsync();

            model.Students = students;

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"LISTADO DE ALUMNOS"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/SectionGroup/SectionGroupReportPDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
    }
}
