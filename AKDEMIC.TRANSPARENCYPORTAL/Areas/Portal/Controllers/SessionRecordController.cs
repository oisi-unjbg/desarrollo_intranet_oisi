using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.SessionRecordViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("actas-sesion")]
    [Area("Portal")]
    public class SessionRecordController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ISessionRecordService _sessionRecordService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IDocumentService _documentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _converter;
        private readonly IConfigurationService _configurationService;
        private readonly ISessionRecordFilesService _sessionRecordFilesService;

        public SessionRecordController(IOptions<CloudStorageCredentials> storageCredentials,
            ISessionRecordService sessionRecordService,
            IDataTablesService dataTablesService,
            IDocumentService documentService,
            IViewRenderService viewRenderService,
            IConverter converter,
            IConfigurationService configurationService,
            ISessionRecordFilesService sessionRecordfilesService
            ) : base()
        {
            _storageCredentials = storageCredentials;
            _sessionRecordService = sessionRecordService;
            _dataTablesService = dataTablesService;
            _documentService = documentService;
            _viewRenderService = viewRenderService;
            _converter = converter;
            _configurationService = configurationService;
            _sessionRecordFilesService = sessionRecordfilesService;
        }

        public async Task<IActionResult> Index()
        {
            if (bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.RESOLUTIVE_ACTS_INTEGRATED)))
            {
                return RedirectToAction("ResolutiveActsTypeActs");
            }

            var records = await _sessionRecordService.GetAll();
            if (!records.Any())
            {
                InfoToastMessage("No se encontraron actas disponibles", "Información");
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "" });
            }

            var record = records.FirstOrDefault();
            return RedirectToAction("Record", new { slug = record.Slug });
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> Record(string slug)
        {
            if (bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.RESOLUTIVE_ACTS_INTEGRATED)))
            {
                return RedirectToAction("ResolutiveActsTypeActs");
            }

            var record = await _sessionRecordService.GetBySlug(slug);

            var model = new SessionRecordViewModel
            {
                Id = record.Id,
                Title = record.Name,
                FacultyEnabled = record.OrderByFaculty,
                Content = record.Content
            };

            if (record == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet("get-files")]
        public async Task<IActionResult> GetFilesDatatable(Guid sessionRecordId, Guid? facultyId, string startDate, string endDate, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate))
                start = ConvertHelpers.DatepickerToDatetime(startDate);

            if (!string.IsNullOrEmpty(endDate))
                end = ConvertHelpers.DatepickerToDatetime(endDate);

            var result = await _sessionRecordFilesService.GetDatatable(parameters, sessionRecordId, facultyId, start, end, search);
            return Ok(result);
        }

        [HttpGet("descargar/{id}")]
        public async Task Download(Guid id)
        {
            var file = await _sessionRecordFilesService.Get(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = file.Url.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SESSION_RECORD, storageName);

                // Download file
                var fileName = file.Name + Path.GetExtension(storageName);

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [HttpGet("actas")]
        public IActionResult ResolutiveActsTypeActs()
            => View();

        [HttpGet("descargar-html/{id}")]
        public async Task<IActionResult> DownloadHtmlResolutiveAct(Guid id)
        {
            var document = await _documentService.GetAsync(id);
            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 10,
                    Right = 10,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Portal/Views/SessionRecord/Pdf/DocumentHtmlPdf.cshtml", document.Html);
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8" }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"{document.Number}.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        [HttpGet("resolucion")]
        public IActionResult ResolutiveActsTypeResolutive()
           => View();

        [HttpGet("actos-resolutivos-datatable")]
        public async Task<IActionResult> GetResolutiveActs(Guid? sorterId, int? year, string search, byte type, string date)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _documentService.GetDocumentsDatatable(parameters, searchValue: search, status: ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.FINISHED, type: type, year: year, sorterId: sorterId, resolutionDate:date);
            return Ok(result);
        }
    }
}
