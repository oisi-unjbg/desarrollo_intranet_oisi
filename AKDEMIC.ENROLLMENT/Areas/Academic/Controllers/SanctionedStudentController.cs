using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Academic.ViewModels.SanctionedStudentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Academic")]
    [Route("academico/alumnos-sancionados")]
    public class SanctionedStudentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IPaymentService _paymentService;
        private readonly IConfigurationService _configurationService;
        private readonly IStudentObservationService _studentObservationService;
        private readonly ITermService _termService;
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;

        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public SanctionedStudentController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IStudentService studentService,
            IAcademicSummariesService academicSummariesService,
            IConfigurationService configurationService,
            IStudentObservationService studentObservationService,
            ITermService termService,
            ICareerService careerService,
            IFacultyService facultyService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userManager, dataTablesService)
        {
            _studentService = studentService;
            _academicSummariesService = academicSummariesService;
            _configurationService = configurationService;
            _studentObservationService = studentObservationService;
            _termService = termService;
            _careerService = careerService;
            _facultyService = facultyService;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista inicial de alumnos sancionados
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de alumnos sancionados según los filtros del usuario
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <param name="term">Id del periodo académico</param>
        /// <returns>Lista de alumnos sancionados</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career, string search, Guid term)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);

            var result = await _studentService.GetSanctionedStudentDatatable(sentParameters, User, userId, faculty, career, search, term);

            return Ok(result);
        }

        ///// <summary>
        ///// Método para habilitar un alumno sancionado una vez cumple con el periodo de tiempo inhabilitado
        ///// </summary>
        ///// <param name="id">Id del estudiante</param>
        ///// <returns>Código de estado HTTP</returns>
        //[HttpPost("habilitar")]
        //public async Task<IActionResult> ChangeStudentStatus(Guid id)
        //{
        //    var userName = _userManager.GetUserName(User);

        //    if (userName == "superadmin" && ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNICA)
        //    {
        //        //ignora validaciones
        //    }
        //    else
        //    {
        //        var isValid = await _studentService.IsSanctionedStudentValidToStudy(id);
        //        if (!isValid)
        //        {
        //                return BadRequest("No se ha cumplido el plazo de 2 semestres");
        //        }
        //    }

        //    var student = await _studentService.Get(id);
        //    student.Status = CORE.Helpers.ConstantHelpers.Student.States.IRREGULAR;
        //    await _studentService.Update(student);
        //    var term = await _termService.GetActiveTerm();

        //    var observation = new StudentObservation
        //    {
        //        StudentId = id,
        //        Observation = "Levantamiento de la sanción del estudiante por desaprobar un curso por 3ra vez",
        //        UserId = _userManager.GetUserId(User),
        //        Type = ConstantHelpers.OBSERVATION_TYPES.OBSERVATION,
        //        TermId = term != null ? term.Id : (Guid?)null
        //    };
        //    await _studentObservationService.Insert(observation);

        //    var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
        //    if (enrollmentPaymentMethod == 1)
        //        await _paymentService.UpdateStudentEnrollmentPayments(student.Id);

        //    return Ok();
        //}

        /// <summary>
        ///  Reporte Excel de estudiantes sancionados según los filtros del usuario
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <param name="term">Id del periodo académico</param>
        /// <returns>Documento Excel de alumnos sancionados</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> Excel(Guid faculty, Guid career, string search, Guid term)
        {
            var students = await _studentService.GetStudentToExcelSantioned(term, faculty, career, search, User);

            var dt = new DataTable();

            dt.TableName = "Generación de data";

            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Periodo");

            foreach (var item in students)
            {
                dt.Rows.Add(item.Code, item.Name, item.Faculty, item.Career, item.Year, item.LastTerm);
            }

            dt.AcceptChanges();

            string fileName = "Reporte Sancionados.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        ///  Reporte PDF de estudiantes sancionados según los filtros del usuario
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <param name="term">Id del periodo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid faculty, Guid career, string search, Guid term)
        {
            var students = await _studentService.GetStudentToExcelSantioned(term, faculty, career, search, User);

            var careerName = "-";
            if (career != Guid.Empty)
                careerName = (await _careerService.Get(career)).Name;

            var facultyName = "-";
            if (faculty != Guid.Empty)
                facultyName = (await _facultyService.Get(faculty)).Name;

            var model = new ReportPdfViewModel
            {
                Faculty = facultyName,
                Career = careerName,
                Term = (await _termService.Get(term)).Name,
                Students = students
                    .Select(x => new ReportPdfDetailViewModel
                    {
                        Code = x.Code,
                        AcademicYear = x.Year,
                        Career = x.Career,
                        Faculty = x.Faculty,
                        FullName = x.Name,
                        LastTerm = x.LastTerm
                    }).ToList()
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
            model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE ALUMNOS SANCIONADOS"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/SanctionedStudent/ReportPdf.cshtml", model);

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
                    Right = "Pág: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte Alumnos Sancionados.pdf");
        }

    }
}
