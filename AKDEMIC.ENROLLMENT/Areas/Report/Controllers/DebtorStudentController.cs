using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.AdmittedPostulantViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/alumnos-sin-pago")]
    public class DebtorStudentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IPaymentService _paymentService;

        public DebtorStudentController(
            IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IWebHostEnvironment hostingEnvironment,
            ITermService termService,
            IStudentService studentService,
            IFacultyService facultyService,
            ICareerService careerService,
            IPaymentService paymentService) : base(dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _termService = termService;
            _studentService = studentService;

            _facultyService = facultyService;
            _careerService = careerService;
            _paymentService=paymentService;
        }

        /// <summary>
        /// Retorna la vista inicial del reporte de estudiantes con deudas de matrícula
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes con deudas de matrícula
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, Guid facultyId, Guid careerId, Guid academicProgramId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetDebtorStudentsReportDatatable(sentParameters, termId, facultyId, careerId, academicProgramId, User);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de estudiantes con deudas de matrícula en formato PDF
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte/pdf")]
        public async Task<IActionResult> PdfReport(Guid termId, Guid facultyId, Guid careerId, Guid academicProgramId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var students = await _studentService.GetDebtorStudentsDataPdf(termId, facultyId, careerId, academicProgramId, User);

            var model = new PdfReportViewModel();
            model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            if (facultyId != Guid.Empty) model.Faculty = (await _facultyService.Get(facultyId)).Name;
            else model.Faculty = "Todas";

            if (careerId != Guid.Empty) model.Career = (await _careerService.Get(careerId)).Name;
            else model.Career = "Todas";

            model.Term = (await _termService.Get(termId)).Name;

            model.Students = students
                .Select(x => new StudentReportViewModel
                {
                    Code = x.Code,
                    Name = x.Name,
                    Document = x.Document,
                    AdmissionType = x.AdmissionType,
                    Career = x.Career,
                    Debt=x.Debt,
                    Faculty=x.Faculty
                }).ToList();

            //return View(model);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte Ingresantes"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/DebtorStudentS/PdfReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }
        /// <summary>
        /// Retorna la lista de pagos pendientes del estudiante
        /// </summary>
        /// <param name="userId">Id de usuario del estudiante</param>
        /// <returns>Lista de deudas</returns>
        [HttpGet("detalle")]
        public async Task<IActionResult> GetHistory(string userId)
        {
            var payments = await _paymentService.GetAllByUser(userId, ConstantHelpers.PAYMENT.STATUS.PENDING, ConstantHelpers.PAYMENT.TYPES.ENROLLMENT);
            var count = payments.Count();

            var obj = payments.Select(x => new
            {
                code = x.Concept.Code,
                description = x.Concept.Description,
                amount = x.Concept.Amount
            })
                .ToList();
            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = obj,
                DrawCounter = 1,
                RecordsFiltered = count,
                RecordsTotal = count
            };
            return Ok(result);
        }
    }
}
