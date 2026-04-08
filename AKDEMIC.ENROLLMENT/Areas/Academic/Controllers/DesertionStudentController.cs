using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Academic.ViewModels.DesertionStudentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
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
    [Route("academico/alumnos-abandono")]
    public class DesertionStudentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IPaymentService _paymentService;
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;
        private readonly IConfigurationService _configurationService;

        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public DesertionStudentController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IStudentService studentService,
            IPaymentService paymentService,
            ICareerService careerService,
            IFacultyService facultyService,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userManager, dataTablesService)
        {
            _studentService = studentService;
            _paymentService = paymentService;
            _careerService = careerService;
            _facultyService = facultyService;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;

            _configurationService = configurationService;
        }

        /// <summary>
        /// Retorna el index del controlador de alumnos en abandono
        /// </summary>
        /// <returns>Vista inicial del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna el listado de alumnos en abandono filtrado por el usuario
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Listado de estudiantes filtrado</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetDesertionStudentDatatable(sentParameters, faculty, career, search, User);
            return Ok(result);
        }

        ///// <summary>
        ///// Función para rehabilitar un estudiante en abandono. Se cambia el estado de abandono por uno de irregular
        ///// </summary>
        ///// <param name="id">Id del estudiante</param>
        ///// <returns>Código de estado HTTP</returns>
        //[HttpPost("habilitar")]
        //public async Task<IActionResult> ChangeStudentStatus(Guid id)
        //{
        //    var student = await _studentService.Get(id);
        //    student.Status = ConstantHelpers.Student.States.IRREGULAR;
        //    await _studentService.Update(student);
        //    await _paymentService.GenerateStudentReentryPayments(student.Id);
        //    return Ok();
        //}

        /// <summary>
        /// Genera el reporte Excel de estudiantes en abandono
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Documento Excel de alumnos en abandono</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> Excel(Guid faculty, Guid career, string search)
        {
            var students = await _studentService.GetStudentToExcelDesertion(faculty, career, search, User);

            var dt = new DataTable
            {
                TableName = "Generación de data"
            };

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

            string fileName = "Reporte En Abandono.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte PDF de estudiantes en abandono
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Documento Excel de alumnos en abandono</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid faculty, Guid career, string search)
        {
            var students = await _studentService.GetStudentToExcelDesertion(faculty, career, search, User);

            var careerName = "-";
            if (career != Guid.Empty)
                careerName = (await _careerService.Get(career)).Name;

            var facultyName = "-";
            if (faculty != Guid.Empty)
                facultyName = (await _facultyService.Get(faculty)).Name;


            var model = new ReportPdfViewModel
            {
                Career = careerName,
                Faculty = facultyName,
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
                DocumentTitle = $"REPORTE DE ALUMNOS EN ABANDONO"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/DesertionStudent/ReportPdf.cshtml", model);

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

            return File(fileByte, "application/pdf", "Reporte Alumnos Abandono.pdf");
        }

    }
}
