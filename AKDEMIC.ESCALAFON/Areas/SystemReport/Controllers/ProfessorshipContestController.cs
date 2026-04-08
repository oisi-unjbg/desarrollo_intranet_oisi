using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ProfessorshipContest;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/concurso-catedra")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class ProfessorshipContestController : BaseController
    {
        private readonly IFacultyService _facultyService;
        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;

        public ProfessorshipContestController(
            IFacultyService facultyService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IScaleExtraContractFieldService scaleExtraContractFieldService,
            IWebHostEnvironment environment
        ) 
        {
            _facultyService = facultyService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
            _hostingEnvironment = environment;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de concurso de catedra
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Crea un reporte en formato PDF
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("descargar/reporte")]
        public async Task<IActionResult> DownloadPDF(Guid? facultyId)
        {
            if (facultyId == null) return BadRequest();
            var faculty = await _facultyService.Get(facultyId.Value);

            if (faculty == null) return BadRequest();

            var viewModel = new ProfessorshipContestPdfViewModel
            {
                Faculty = faculty.Name,
                ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images\themes\{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
            };

            var data = await _scaleExtraContractFieldService.GetTeacherDataReportViewModel(facultyId.Value);
            viewModel.Teachers = data.Select(x => new TeacherDataViewModel
            {
                Name = x.Name,
                PaternalSurname = x.PaternalSurname,
                MaternalSurname = x.MaternalSurname,
                FullName = x.FullName,
                EntryDate = x.EntryDate,
                WorkerCategory = x.WorkerCategory,
                DoctoralDegree = x.DoctoralDegree,
                ProfessionalTitle = x.ProfessionalTitle,
                MasterDegree = x.MasterDegree,
                Dedication = x.Dedication,
                PromotionDate = x.PromotionDate
            }).ToList();

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/SystemReport/Views/ProfessorshipContest/ReportPdf.cshtml", viewModel);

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

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape, //Para horizontal
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "reporte_concurso_catedras.pdf");
        }
    }
}
