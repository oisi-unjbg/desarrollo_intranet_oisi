using System;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentReservationViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.ENTITIES.Models.Enrollment;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.IO;
using System.Data;
using Microsoft.AspNetCore.Hosting;
using ClosedXML.Excel;
using AKDEMIC.CORE.Extensions;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using DinkToPdf.Contracts;
using System.Linq;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        CORE.Helpers.ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR
        )]
    [Area("Admin")]
    [Route("admin/reserva-matricula")]
    public class EnrollmentReservationController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IEnrollmentReservationService _enrollmentReservationService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;
        private readonly IConfigurationService _configurationService;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITermService _termService;

        public EnrollmentReservationController(IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials,
            IEnrollmentReservationService enrollmentReservationService,
            IUserProcedureService userProcedureService,
            ICareerService careerService,
            IFacultyService facultyService,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            ITermService termService) : base(dataTablesService, userManager)
        {
            _enrollmentReservationService = enrollmentReservationService;
            _userProcedureService = userProcedureService;
            _careerService = careerService;
            _facultyService = facultyService;
            _configurationService = configurationService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _termService = termService;
        }

        /// <summary>
        /// Retorna la vista inicial de la reserva de matrículas
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de reservas de matrícula activas
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <returns>Lista de reservas de matrícula</returns>
        [HttpGet("activas/get")]
        public async Task<IActionResult> GetActive(Guid term, Guid faculty, Guid career)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _enrollmentReservationService.GetEnrollmentReservationsDatatable(sentParameters, null, term, faculty, career, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de solicitudes de reservas de matrícula
        /// </summary>
        /// <returns>Vista de solicitudes</returns>
        [HttpGet("solicitudes")]
        public IActionResult Requests() => View();
        /// <summary>
        /// Retorna la lista de solicitudes de reservas de matrícula
        /// </summary>
        /// <returns>Objeto con la lista de solicitudes</returns>
        [HttpGet("solicitudes/get")]
        public async Task<IActionResult> GetRequests()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userProcedureService.GetEnrollmentReservationRequestsDatatable(sentParameters, null, null, null);
            return Ok(result);
        }
        /// <summary>
        /// Método para aceptar las solicitudes de reserva de matrícula y actualiza el estado del trámite
        /// </summary>
        /// <param name="id">Id del trámite de usuario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("aceptar")]
        public async Task<IActionResult> AcceptUserProcedure(Guid id)
        {
            if (id == Guid.Empty) return BadRequest();

            var userProcedure = await _userProcedureService.Get(id);

            var enrollmentReservation = new EnrollmentReservation
            {
                UserProcedureId = userProcedure.Id
            };
            userProcedure.Status = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.STATUS.ACCEPTED;

            await _enrollmentReservationService.Insert(enrollmentReservation);
            await _userProcedureService.Update(userProcedure);

            return Ok();
        }
        /// <summary>
        /// Método para denegar la solicitud de reserva de la matrícula
        /// </summary>
        /// <param name="model">Parámetros del trámite a rechazar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("denegar")]
        public async Task<IActionResult> DenyUserProcedure(EnrollmentReservationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var userProcedure = await _userProcedureService.Get(model.Id);
            userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.NOT_APPLICABLE;

            await _userProcedureService.Update(userProcedure);

            return Ok();
        }
        /// <summary>
        /// Genera el reporte de reservas de matrícula en formato Excel
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid term, Guid faculty, Guid career)
        {
            var reservations = await _enrollmentReservationService.GetEnrollmentReservationsExcel(term, faculty, career, User);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Periodo Académico");
            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Fecha Matrícula");
            dt.Columns.Add("Inicio Reserva");
            dt.Columns.Add("Fin Reserva");

            foreach (var item in reservations)
                dt.Rows.Add(item.Term, item.UserName, item.FullName, item.Career, item.Faculty, item.EnrollmentDate, item.StartDate, item.EndDate);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Reporte de Reserva de Matriculas.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet("Listado de Reservas de Matrícula", img);
                ws.AddHeaderToWorkSheet("Listado de Reservas de Matrícula", null, 8);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Método para modificar la reserva de matrícula del estudiante
        /// </summary>
        /// <param name="model">Parámetros de la reserva de matrícula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar-reserva")]
        public async Task<IActionResult> EditEnrollmentReservation(EnrollmentReservationViewModel model)
        {
            var entity = await _enrollmentReservationService.Get(model.Id);
            var storage = new CloudStorageService(_storageCredentials);

            entity.FileURL = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ENROLLMENT_RESERVATION,
                Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INTRANET);

            await _enrollmentReservationService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Genera el reporte de reservas de matrícula en formato PDF
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid term, Guid faculty, Guid career)
        {
            var students = await _enrollmentReservationService.GetEnrollmentReservationsExcel(term, faculty, career, User);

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
                Term = term != Guid.Empty ? (await _termService.Get(term)).Name : "-",
                Students = students
                    .Select(x => new ReportPdfDetailViewModel
                    {
                        Code = x.UserName,
                        Career = x.Career,
                        Faculty = x.Faculty,
                        FullName = x.FullName,
                        EndDate = x.EndDate,
                        EnrollmentDate = x.EnrollmentDate,
                        StartDate = x.StartDate,
                        Term = x.Term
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
                DocumentTitle = $"REPORTE DE RESERVAS DE MATRICULA"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/EnrollmentReservation/ReportPdf.cshtml", model);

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

            return File(fileByte, "application/pdf", "Reporte Reservas Matricula.pdf");
        }
    }
}
