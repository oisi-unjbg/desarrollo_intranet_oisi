using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.Contract;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ScaleReport;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/contratos")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class ContractController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly IWorkerLaborRegimeService _workerLaborRegimeService;
        private readonly IWorkerLaborConditionService _workerLaborConditionService;
        private readonly IWorkerTechnicalStudyService _workerTechnicalStudyService;
        private readonly IWorkerBachelorDegreeService _workerBachelorDegreeService;
        private readonly IWorkerProfessionalTitleService _workerProfessionalTitleService;
        private readonly IWorkerSecondSpecialtyService _workerSecondSpecialtyService;
        private readonly IWorkerMasterDegreeService _workerMasterDegreeService;
        private readonly IWorkerDoctoralDegreeService _workerDoctoralDegreeService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;

        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWorkerRetirementSystemHistoryService _workerRetirementSystemHistoryService;

        public ContractController(
            IUserService userService,
            IDataTablesService dataTablesService,
            IAcademicDepartmentService academicDepartmentService,
            IWorkerLaborRegimeService workerLaborRegimeService,
            IWorkerLaborConditionService workerLaborConditionService,
            IWorkerLaborInformationService workerLaborInformationService,
            IWorkerTechnicalStudyService workerTechnicalStudyService,
            IWorkerBachelorDegreeService workerBachelorDegreeService,
            IWorkerProfessionalTitleService workerProfessionalTitleService,
            IWorkerSecondSpecialtyService workerSecondSpecialtyService,
            IWorkerMasterDegreeService workerMasterDegreeService,
            IWorkerDoctoralDegreeService workerDoctoralDegreeService,
            IScaleSectionService scaleSectionService,
            IScaleResolutionService scaleResolutionService,
            IScaleExtraContractFieldService scaleExtraContractFieldService,
            IConverter dinkConverter, IViewRenderService viewRenderService,
            IWorkerRetirementSystemHistoryService workerRetirementSystemHistoryService,
            IWebHostEnvironment environment, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, dataTablesService)
        {
            _userService = userService;
            _academicDepartmentService = academicDepartmentService;
            _workerLaborRegimeService = workerLaborRegimeService;
            _workerLaborConditionService = workerLaborConditionService;
            _workerLaborInformationService = workerLaborInformationService;
            _workerTechnicalStudyService = workerTechnicalStudyService;
            _workerBachelorDegreeService = workerBachelorDegreeService;
            _workerProfessionalTitleService = workerProfessionalTitleService;
            _workerSecondSpecialtyService = workerSecondSpecialtyService;
            _workerMasterDegreeService = workerMasterDegreeService;
            _workerDoctoralDegreeService = workerDoctoralDegreeService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionService = scaleResolutionService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _workerRetirementSystemHistoryService = workerRetirementSystemHistoryService;
            _webHostEnvironment = environment;
        }

        /// <summary>
        /// Obtiene una lista de los contratos de los usuarios
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="conditionId">Identificador de condicion</param>
        /// <param name="dedicationId">Identificador de dedicacion</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("usuarios/datatable")]
        public async Task<IActionResult> GetScaleUsersDatatable(string searchValue, Guid? conditionId, Guid? dedicationId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetScaleContractUsersDatatable(sentParameters, conditionId, dedicationId,searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Genera la vista inicial del reporte
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();


        /// <summary>
        /// Obtiene los contratos especificos por usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("usuario/{id}/contratos/datatable")]
        public async Task<IActionResult> GetContractsDatatable(string id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleResolutionService.GetContractsByUserDatatable(sentParameters, id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista del detalle del reporte por usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna la vista o redirecciona en caso de error</returns>
        [HttpGet("usuario/{id}/detalle")]
        public async Task<IActionResult> Detail(string id)
        {
            try
            {
                var user = await _userService.Get(id);

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
                var contracts = await _scaleResolutionService.GetContractsResolutionsBySectionUserId(id, section.Id);

                var viewModel = new DetailViewModel
                {
                    Id = id,
                    UserName = user.FullName,
                    UserDni = user.Dni,
                    Contracts = contracts
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Genera un reporte pdf en base a la resolucion especifica
        /// </summary>
        /// <param name="resolutionId">Identificador de resolucion</param>
        /// <returns>Retorna una archivo de reporte PDF</returns>
        [HttpGet("usuario/resolucion/{resolutionId}/pdf")]
        public async Task<IActionResult> GetContractReport(Guid resolutionId)
        {
            var resolution = await _scaleResolutionService.Get(resolutionId);
            var contractData = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);
            var user = await _userService.Get(resolution.UserId);

            var workerInformation = await _workerLaborInformationService.GetByUserId(user.Id);
            var activeRetirementSystem = await _workerRetirementSystemHistoryService.GetActiveRetirementSystem(resolution.UserId);

            var totalDays = 0.0;
            if (resolution.BeginDate.HasValue && resolution.EndDate.HasValue)
                totalDays += (resolution.EndDate.Value - resolution.BeginDate.Value).TotalDays;
            else
                totalDays += (DateTime.UtcNow - resolution.ExpeditionDate).TotalDays;

            var totalYears = Math.Truncate(totalDays / 365);
            var totalMonths = Math.Truncate((totalDays % 365) / 30);
            var remainingDays = Math.Truncate((totalDays % 365) % 30);
            var academicDepartment = "No Especificado";
            var laborCondition = "No Especificado";
            var laborRegime = "No Especificado";
            var retirementSystem = "No Especificado";
            var laborType = "No Especificado";

            if (workerInformation != null)
            {
                if (workerInformation.AcademicDepartmentId.HasValue)
                    academicDepartment = (await _academicDepartmentService.Get(workerInformation.AcademicDepartmentId.Value)).Name;
                if (workerInformation.WorkerLaborConditionId.HasValue)
                    laborCondition = (await _workerLaborConditionService.Get(workerInformation.WorkerLaborConditionId.Value)).Name;
                if (workerInformation.WorkerLaborRegimeId.HasValue)
                    laborRegime = (await _workerLaborRegimeService.Get(workerInformation.WorkerLaborRegimeId.Value)).Name;
                if (workerInformation.LaborType.HasValue)
                    laborType = ConstantHelpers.USER_LABOR_INFORMATION.LABOR_TYPES.VALUES[workerInformation.LaborType.Value];
            }

            if (activeRetirementSystem != null)
                retirementSystem = ConstantHelpers.RETIREMENT_SYSTEM.VALUES[activeRetirementSystem.RetirementSystem];

            var viewModel = new ScaleReportPdfViewModel
            {
                User = user,
                UserName = $"{(string.IsNullOrWhiteSpace(user.PaternalSurname) ? "" : user.PaternalSurname)} {(string.IsNullOrWhiteSpace(user.MaternalSurname) ? "" : user.MaternalSurname)}, {user.Name}",
                CivilStatus = workerInformation?.CivilStatus.HasValue ?? false ? ConstantHelpers.CIVIL_STATUS.VALUES[workerInformation.CivilStatus.Value] : "No Especificado",
                RetirementSystem = retirementSystem,
                LaborType = laborType,
                Today = DateTime.UtcNow.ToShortDateString(),
                ImagePathLogo = Path.Combine(_webHostEnvironment.WebRootPath, $@"images\themes\{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                AcademicDepartment = academicDepartment,
                LaborCondition = laborCondition,
                LaborRegime = laborRegime,
                TotalYears = totalYears,
                TotalMonths = totalMonths,
                RemainingDays = remainingDays,
                Resolution = resolution,
                ContractData = contractData
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/SystemReport/Views/Contract/ContractReportPdf.cshtml", viewModel);
            var cssPath = Path.Combine(_webHostEnvironment.WebRootPath, @"css\areas\report\scale\scale-report-pdf.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath },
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
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "contrato_servicio.pdf");
        }
    }
}
