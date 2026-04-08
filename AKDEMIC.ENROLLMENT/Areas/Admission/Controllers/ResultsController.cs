using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admission.Models.ResultsViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DinkToPdf.Contracts;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admission")]
    [Route("admision/resultados")]
    public class ResultsController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IPostulantService _postulantService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly ICareerService _careerService;

        public ResultsController( IConverter dinkConverter, IViewRenderService viewRenderService, IWebHostEnvironment environment,
            IPostulantService postulantService,
            IAdmissionTypeService admissionTypeService,
            ICareerService careerService,
            ITermService termService,
            IApplicationTermService applicationTermService) : base( termService, applicationTermService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = environment;
            _postulantService = postulantService;
            _admissionTypeService = admissionTypeService;
            _careerService = careerService;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión de resultados
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var applicationTerm = await _applicationTermService.GetActiveTerm();
            if (applicationTerm == null)
                return View("ErrorMessage", "No presenta un periodo de admisión activo");

            var model = new ResultsViewModel
            {
                WasPublished = applicationTerm.WasPublished,
                Name = applicationTerm.Term.Name
            };

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de postulantes con sus resultados de la escuela indicada
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de postulantes</returns>
        [HttpGet("/resultados-admision/get/{careerId?}")]
        public async Task<IActionResult> GetPostulants(Guid? careerId)
        {
            var currentApplicationTermId = await GetActiveApplicationTermId();

            //var result = await _postulantService.GetPostulantResult(currentApplicationTermId, careerId);

            return Ok();
        }
        /// <summary>
        /// Método para confirmar la publicación de los resultados de admisión. Una vez publicados serán visibles para todos los usuarios y no podrán ser modificados.
        /// </summary>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("publicar")]
        public async Task<IActionResult> PublishResults()
        {
            var currentApplicationTerm = await GetActiveApplicationTerm();

            if (currentApplicationTerm.WasPublished)
                return BadRequest("Los resultados de admisión ya fueron publicados.");

            currentApplicationTerm.WasPublished = true;
            await _applicationTermService.UpdateApplicationTerm(currentApplicationTerm);

            return Ok();
        }
        /// <summary>
        /// Retorna la lista de modalidades de admisión en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con lista de modalidades de admisión</returns>
        [HttpGet("modalidades/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            var result = (await _admissionTypeService.GetAllAdmissionTypes())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).OrderBy(x => x.text).ToList();

            result.Insert(0, new { id = new Guid(), text = "Todas" });

            return Ok(new { items = result });
        }
        /// <summary>
        /// Genera el reporte PDF de todos los postulantes donde se indica su resultado final y según los filtros del usuario
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="admissionTypeId">Id de la modalidad</param>
        /// <returns>Documento PDF</returns>
        [HttpPost("constancia")]
        public async Task<IActionResult> Report(Guid careerId, Guid admissionTypeId)
        {
            var currentApplicationTerm = await _applicationTermService.GetActiveTerm();
            var termAsync = await _termService.Get(currentApplicationTerm.TermId);
            var careerAsync = await _careerService.GetCareerReport(careerId);
            var admissionTypeAsync = await _admissionTypeService.GetAdmissionTypeById(admissionTypeId);
            var postulantsAsync = (await _postulantService.GetAllPostulantsByFilters(null, careerId, currentApplicationTerm.Id, null, null,null, admissionTypeId))
                .Select(p => new PostulantViewModel
                {
                    Dni = p.Document,
                    Fullname = p.FullName,
                    Condition = p.Accepted ? "INGRESO" : "NO INGRESO",
                    Score = p.FinalScore,
                    MeritOrder = p.OrderMerit
                }).OrderBy(x => x.MeritOrder).ToList();

            var term = termAsync;
            var career = careerAsync;
            var admissionType = admissionTypeAsync;
            var postulants = postulantsAsync;

            var model = new ReportViewModel
            {
                Term = term.Name,
                Career = career.Name,
                Faculty = career.Faculty.Name,
                AdmissionType = admissionType.Name,
                Postulants = postulants,
                Path = _hostingEnvironment.WebRootPath,
                LogoImgPath = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png")
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Constancia de Resultados {model.Term.RemoveDiacritics()} - {model.Career.RemoveDiacritics()}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Results/Report.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                //WebSettings = { DefaultEncoding = "utf-8" },
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"font-test\css\all.css") },
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Feeder" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";

            return File(fileByte, "application/pdf");

            //HttpContext.JsReportFeature().Recipe(Recipe.PhantomPdf).Configure(r => r.Template.Phantom = 
            //        new Phantom
            //        {
            //            FooterHeight = "100px",
            //            Footer = $"<table style='width: 100%;border: 2px solid #3a3a3a;font-family:Arial, Helvetica, sans-serif;font-weight:bold;font-size:12px; color:#3a3a3a'><tbody><tr style='height: 35px;'><td align='center'>{GeneralHelpers.GetInstitutionAbbreviation()}</td><td align='center'>PÁGINA: {{#pageNum}}</td><td align='center'>FECHA: {DateTime.UtcNow:dd/MM/yyyy}</td><td align='center'>HORA: {DateTime.Now:T}</td></tr></tbody></table>"
            //        })

            //    .OnAfterRender((r) => HttpContext.Response.Headers["Content-Disposition"] = "attachment; filename=\"resultados.pdf\"");

            //return View(model);
        }
        /// <summary>
        /// Retorna la vista de acceso público donde se podrá consultar el resultado de los postulantes
        /// </summary>
        /// <returns>Vista de resultados de admisión</returns>
        [AllowAnonymous]
        [HttpGet("/resultados-admision")]
        public async Task<IActionResult> Results()
        {
            var applicationTerm = await _applicationTermService.GetActiveTerm();

            var model = new ResultsViewModel
            {
                WasPublished = applicationTerm.WasPublished,
                Name = applicationTerm.Term.Name
            };

            return View(model);
        }
        /// <summary>
        /// Método de acceso público para consultar el resulltado de admisión de un postulante en base a su documento de identidad
        /// </summary>
        /// <param name="dni">Documento de identidad del postulante</param>
        /// <returns>Resultados de la postulación</returns>
        [AllowAnonymous]
        [HttpGet("/resultados-admision/postulante/{dni}")]
        public async Task<IActionResult> PostulantResults(string dni)
        {
            var currentApplicationTermId = await GetActiveApplicationTermId();

            var result = await _postulantService.GetPostulantResultByDni(currentApplicationTermId, dni);

            if (result == null) return BadRequest("No se encontró información del postulante.");

            return Ok(result);
        }
    }
}
