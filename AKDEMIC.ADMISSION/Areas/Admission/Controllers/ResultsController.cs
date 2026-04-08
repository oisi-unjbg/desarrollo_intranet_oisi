using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.ResultsViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Area("Admission")]
    [Route("admision/resultados")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    public class ResultsController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IApplicationTermService _applicationTermService;
        private readonly IPostulantService _postulantService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly ICareerService _careerService;
        private readonly ITermService _termService;

        public ResultsController(IConverter dinkConverter,
            IConfigurationService configurationService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IApplicationTermService applicationTermService,
            IPostulantService postulantService,
            IAdmissionTypeService admissionTypeService,
            ICareerService careerService, IDataTablesService dataTablesService,
            ITermService termService, IVacantService vacantService,
            IAdmissionExamService admissionExamService) : base(configurationService, dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = environment;
            _applicationTermService = applicationTermService;
            _postulantService = postulantService;
            _admissionTypeService = admissionTypeService;
            _careerService = careerService;
            _termService = termService;
        }

        /// <summary>
        /// Obtiene la vista inicial
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public async Task<IActionResult> Index()
        {
            var a = await _applicationTermService.GetActiveTerm();
            var model = new ResultsViewModel
            {
                WasPublished = a != null ? a.WasPublished : false,
                //Name = a.Term.Name
            };

            if (model == null)
            {
                return View("ErrorMessage", "No presenta un periodo de admisión activo");
            }

            return View(model);
        }

        /// <summary>
        /// Obtiene los resultados de los postulantes
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="careerId">Identificador de la Escuela Profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPostulants(Guid applicationTermId, Guid? careerId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetPostulantResultsDatatable(sentParameters, applicationTermId, careerId, search);
            return Ok(result);
        }

        /// <summary>
        /// Publica los resultados del periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("publicar")]
        public async Task<IActionResult> PublishResults(Guid applicationTermId)
        {
            var active = new ApplicationTerm();
            if (applicationTermId == Guid.Empty)
            {
                active = await _applicationTermService.GetActiveTerm();
            }
            else
            {
                active = await _applicationTermService.GetWithTerm(applicationTermId);
            }

            if (active.WasPublished)
                return BadRequest("Los resultados de admisión ya fueron publicados.");

            active.WasPublished = true;

            await _applicationTermService.UpdateApplicationTerm(active);

            return Ok();
        }

        /// <summary>
        /// Obtiene las modalidades de admisión
        /// </summary>
        /// <returns>Retorna una lista con formato del select</returns>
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
        /// Obtiene la constancia del resultado de admisión según los filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador de periodo de aplicación</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="admissionTypeId">Identificador del tipo de admisión</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("constancia")]
        public async Task<IActionResult> Report(Guid applicationTermId, Guid careerId, Guid admissionTypeId)
        {
            var active = new ApplicationTerm();
            if (applicationTermId == Guid.Empty)
            {
                active = await _applicationTermService.GetActiveTerm();
                applicationTermId = active.Id;
            }
            else
            {
                active = await _applicationTermService.GetWithTerm(applicationTermId);
            }

            var admissionTypeAsync = await _admissionTypeService.GetAdmissionTypeById(admissionTypeId);
            var postulantsAsync = (await _postulantService.GetAllPostulantsByFilters(null, careerId, active.Id, null, null, null, admissionTypeId))
                .Select(p => new PostulantViewModel
                {
                    Dni = p.Document,
                    Fullname = p.FullName,
                    Condition = p.Accepted ? "INGRESO" : "NO INGRESO",
                    Score = p.FinalScore,
                    MeritOrder = p.OrderMerit
                }).OrderBy(x => x.MeritOrder).ToList();

            var term = await _termService.Get(active.TermId); ;
            var career = await _careerService.GetCareerReport(careerId);
            var admissionType = admissionTypeAsync;
            var postulants = postulantsAsync;

            var model = new ReportViewModel
            {
                Term = term.Name,
                Career = career.Name,
                Faculty = career.Faculty.Name,
                AdmissionType = admissionType.Name,
                Postulants = postulants,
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

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "constancia de resultados de admision.pdf");
        }

        /// <summary>
        /// Obtiene la vista del resultado de admision
        /// </summary>
        /// <param name="p">Identificador del postulante</param>
        /// <returns>Retorna la vista</returns>
        [AllowAnonymous]
        [HttpGet("/resultados-admision")]
        public IActionResult Results(Guid? p = null)
        {
            ViewBag.PostulantId = p;

            return View();
        }

        /// <summary>
        /// Obtiene el documento del postulante
        /// </summary>
        /// <param name="pid">Identificador del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [AllowAnonymous]
        [HttpGet("/resultados-admision/get-user-doc/{pid}")]
        public async Task<IActionResult> GetDocument(Guid pid)
        {
            var docu = await _postulantService.GetPostulantById(pid);
            return Ok(docu.Document);
        }

        /// <summary>
        /// Obtiene los resultados de admisión del dni del postulante
        /// </summary>
        /// <param name="dni">DNI del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [AllowAnonymous]
        [HttpGet("/resultados-admision/postulante/{dni}")]
        public async Task<IActionResult> PostulantResults(string dni)
        {
            var folderForUserImages = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES);
            var folderForUserImagesPath = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);
            var folderForUserImagesExtension = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION);
            var result = await _postulantService.GetPostulantResultsByDni(dni);

            if (result == null || result.Count == 0) return BadRequest("No se encontró información del postulante.");

            var hasVoucher = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));

            var model = result
                .Select(p => new PostulantResultViewModel
                {
                    //datos generales  
                    Id = p.Id,
                    Name = p.Name,
                    PaternalSurname = p.PaternalSurname,
                    MaternalSurname = p.MaternalSurname,
                    Document = p.Document,
                    Sex = p.Sex,
                    MaritalStatus = p.MaritalStatus,
                    DocumentType = p.DocumentType,
                    BirthDate = p.BirthDate,
                    Phone1 = p.Phone1,
                    Email = p.Email,
                    NationalityCountry = p.NationalityCountry,
                    @Image = bool.Parse(folderForUserImages) && !string.IsNullOrEmpty(p.Image) ? $"/imagenes/{folderForUserImagesPath}{p.Document}{folderForUserImagesExtension}" : string.IsNullOrEmpty(p.Image) ? "/images/demo/user.png" : $"/imagenes/{p.Image}",
                    //p.Image,

                    //examen
                    ClassRoom = p.ClassRoom,
                    Campus = p.AdmissionExamDateTime.HasValue && p.AdmissionExamDateTime.Value.AddDays(-2) <= DateTime.UtcNow ? p.Campus : "---",
                    AdmissionExamDate = p.AdmissionExamDate,

                    //postulacion
                    ApplicationTerm = p.ApplicationTerm,
                    AdmissionType = p.AdmissionType,
                    Career = p.Career,
                    AdmissionState = p.AdmissionState,
                    PaidAdmission = p.PaidAdmission,
                    IsVerified = p.IsVerified,
                    ShowDeclaration = p.IsVerifiedValue && p.PaidAdmissionValue,
                    //resultados
                    ResultPublished = p.ResultPublished,
                    OrderMerit = p.OrderMerit,
                    Condition = p.Condition,
                    FinalScore = p.FinalScore,
                    ShowReinscription = p.ShowReinscriptionButton,
                    ShowPaymentOrder = !p.PaidAdmissionValue
                }).ToList();

            return PartialView("_Results", model);
        }

        /// <summary>
        /// Procesa los resultados de los postulantes para 
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("procesar-resultados")]
        public async Task<IActionResult> ProcessResults(Guid applicationTermId)
        {
            await _postulantService.RecalculateFinalScore(applicationTermId);
            return Ok();
        }
    }
}
