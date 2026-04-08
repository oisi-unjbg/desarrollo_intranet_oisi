using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.WorkCertificate;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/certificado-trabajo")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class WorkCertificateController : BaseController
    {
        private readonly IWorkCertificateRecordService _workCertificateRecordService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _environment;
        private readonly ITeacherService _teacherService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;
        private readonly IConverter _dinkConverter;

        public WorkCertificateController(
            IUserService userService,
            IDataTablesService dataTablesService,
            IWorkCertificateRecordService workCertificateRecordService,
            IScaleExtraContractFieldService scaleExtraContractFieldService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            ITeacherService teacherService,
            IWorkerLaborInformationService workerLaborInformationService
            ) : base(dataTablesService,userService)
        {
            _workCertificateRecordService = workCertificateRecordService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _environment = environment;
            _teacherService = teacherService;
            _workerLaborInformationService = workerLaborInformationService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de certificado de trabajo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene todos los usuarios que no son estudiantes
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("users/datatable")]
        public async Task<IActionResult> GetUsersButStudents(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetScaleUsersDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de todos los contratos por usuario
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("registros/datatable")]
        public async Task<IActionResult> GetScaleReportRecordDatatable(string userId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workCertificateRecordService.GetWorkCertificateRecordsDatatable(parameters, userId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte PDF del contrato
        /// </summary>
        /// <param name="id">Identificador del contrato</param>
        /// <returns>Retorna una archivo PDF</returns>
        [HttpGet("{id}/pdf")] //Id es extracontractfieldid
        public async Task<IActionResult> GetWorkCertificate(Guid id)
        {
            var contract = await _scaleExtraContractFieldService.GetContractCertificateData(id);

            var model = new WorkCertificateViewModel
            {
                LaborPosition = contract.LaborPosition,
                Area = contract.Area,
                Dni = contract.Dni,
                FullName = contract.FullName,
                Sex = contract.Sex,
                ImagePathLogo = Path.Combine(_environment.WebRootPath, $@"images\themes\{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-alt.png"),
                EndDate = contract.EndDate,
                BeginDate = contract.BeginDate            
            };


            //return View("/Areas/SystemReport/Views/WorkCertificate/WorkCertificatePdf.cshtml", model);
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/SystemReport/Views/WorkCertificate/WorkCertificatePdf.cshtml", model);
            //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\report\scale\scale-report-pdf.css");
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                //WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath }
                WebSettings = {DefaultEncoding = "utf-8"},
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
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", $"Constancia Trabajo - {contract.FullName}.pdf");
        }
    }
}
