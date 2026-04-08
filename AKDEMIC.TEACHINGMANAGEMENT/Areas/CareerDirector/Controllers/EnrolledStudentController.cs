using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Controllers
{
    [Authorize(Roles = AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.TEACHERS + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_SECRETARY+ "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("CareerDirector")]
    [Route("coordinador-academico/alumnos-segun-condicion")]
    public class EnrolledStudentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly ISectionService _sectionService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IAcademicProgramCurriculumService _academicProgramCurriculumService;

        public EnrolledStudentController(
           IViewRenderService viewRenderService,
           IDataTablesService dataTablesService,
           IConverter dinkConverter,
           ICourseService courseService,
           ISectionService sectionService,
           ITermService termService,
           UserManager<ApplicationUser> userManager,
           IAcademicProgramCurriculumService academicProgramCurriculumService,
           IAcademicProgramService academicProgramService,
           IStudentService studentService, IWebHostEnvironment hostingEnvironment) : base(userManager)
        {
            _academicProgramCurriculumService = academicProgramCurriculumService;
            _academicProgramService = academicProgramService;
            _studentService = studentService;
            _courseService = courseService;
            _sectionService = sectionService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista prinicpal del reporte de estudiantes matriculados
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de alumnos
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="faculty">Identificador de la facultad</param>
        /// <param name="career">Identificador de la escuela profesional</param>
        /// <param name="year">Ciclo</param>
        /// <param name="type">Tipo</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, int year, int? type, Guid? academicProgramId)
        {
            if (term == Guid.Empty)
            {
                var termActive = await _termService.GetActiveTerm();
                term = termActive.Id;
            }
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentDatatableEnrolledStudent(sentParameters, User, userId, term, faculty, career, year, type, academicProgramId);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte que contiene el listado de alumnos matriculados 
        /// </summary>
        /// <param name="term">Periodo académico</param>
        /// <param name="faculty">identificador de la facultad</param>
        /// <param name="career">Identificador de la escuela profesional</param>
        /// <param name="year">Ciclo</param>
        /// <param name="type">Tipo</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <returns>Retorna un archivo en EXCEL</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid term, Guid faculty, Guid career, int year, int? type, Guid? academicProgramId)
        {
            var userId = _userManager.GetUserId(User);
            var students = await _studentService.GetEnrolledStudentsExcelReport(User, userId, term, faculty, career, year, type,academicProgramId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Créditos");

            foreach (var item in students)
                dt.Rows.Add(item.Code, item.Name, item.Career, item.Faculty, item.AcademicYear, item.Credits);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Reporte de Estudiantes Matriculados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

    }
}
