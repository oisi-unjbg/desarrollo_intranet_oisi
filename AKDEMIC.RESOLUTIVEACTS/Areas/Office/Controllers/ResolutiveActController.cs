using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.ResolutiveActs;
using AKDEMIC.RESOLUTIVEACTS.Areas.Office.ViewModels.ResolutiveAct;
using AKDEMIC.RESOLUTIVEACTS.Controllers;
using AKDEMIC.RESOLUTIVEACTS.Helpers;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Office.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY)]
    [Area("Office")]
    [Route("actos-resolutivos")]
    public class ResolutiveActController : BaseController
    {
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IDataTablesService _dataTablesService;
        private readonly IDocumentFileService _documentFileService;
        private readonly IResolutionCategoryService _resolutionCategoryService;
        private readonly ISorterService _sorterService;
        private readonly IDocumentService _documentService;

        public ResolutiveActController(IConverter converter, ICloudStorageService cloudStorageService,
            IViewRenderService viewRenderService, IHostingEnvironment hostingEnvironment, 
            UserManager<ApplicationUser> _userManager,IDataTablesService dataTablesService,IDocumentService documentService,
            IDocumentFileService documentFileService,IResolutionCategoryService resolutionCategoryService,ISorterService sorterService) : base(cloudStorageService, _userManager)
        {
            _converter = converter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _dataTablesService = dataTablesService;
            _documentFileService = documentFileService;
            _resolutionCategoryService = resolutionCategoryService;
            _sorterService = sorterService;
            _documentService = documentService;
        }


        [HttpGet("get")]
        public async Task<IActionResult> GetDocuments(string numberOfAct, string matter, Guid? dependencyId, string date)
        {
            var userId = _userManager.GetUserId(User);
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _documentService.GetDocumentsDatatableByUserId(parameters,userId,numberOfAct,matter,dependencyId,date,null);
            return Ok(result);
        }

        [HttpGet("dependencias")]
        public async Task<IActionResult> GetDependencies()
        {
            var userId = _userManager.GetUserId(User);
            var result = await _documentService.GetDependenciesByUserId(userId);
            return Ok(result);
        }

        public IActionResult Index()
            => View();

        [HttpPost("nuevo")]
        public async Task<IActionResult> New(NewDocumentViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Verifique los datos ingresados.");

            if (await _documentService.AnyByNumber(model.Number))
                return BadRequest($"Ya se encuentra registada una resolucion con el número '{model.Number}'");

            var regex = new Regex(ConstantHelpers.RESOLUTIONNUMBERPATTERN);
            var regexResult = regex.Match(model.Number);

            var userId = _userManager.GetUserId(User);

            var document = new Document
            {
                Number = model.Number,
                CreatedAt = DateTime.UtcNow,
                ResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                ShippingDate = ConvertHelpers.DatepickerToUtcDateTime(model.ShippingDate),
                Matter = model.Matter,
                SorterId = model.SorterId,
                Description = model.Description,
                DependencyId = model.DependencyId,
                UserId = userId,
                ResolutionCategoryId = model.ResolutionCategoryId
            };

            if (model.Files != null && model.Files.Any())
            {
                var documents = new List<DocumentFile>();
                foreach (var file in model.Files)
                {
                    var extension = Path.GetExtension(file.File.FileWrapper.FileName).ToLower();
                    var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RESOLUTIVE_ACTS, extension, ConstantHelpers.FileStorage.SystemFolder.RESOLUTIVE_ACTS);

                    documents.Add(new DocumentFile
                    {
                        Name = file.Name,
                        UrlFile = url,
                        UploadDate = DateTime.UtcNow
                    });
                }
                document.DocumentFiles = documents;
            }

            await _documentService.InsertAsync(document);
            return Ok();
        }

        [HttpGet("nuevo")]
        public IActionResult New()
            => View();

        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var document = await _documentService.GetAsync(id);

            var model = new EditDocumentViewModel
            {
                Id = document.Id,
                Number = $"{document.Number}",
                ResolutionDate = document.ResolutionDate.ToLocalDateFormat(),
                Matter = document.Matter,
                Description = document.Description,
                DependencyId = document.DependencyId,
                SorterId = document.SorterId,
                ResolutionCategoryId = document.ResolutionCategoryId,
                ShippingDate = document.ShippingDate.ToLocalDateFormat()
            };

            return View(model);
        }


        [HttpGet("get-files")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _documentFileService.GetDocumentFilesDatatable(parameters, id, null);
            return Ok(result);
        }

        [HttpGet("{documentId}/get-files")]
        public async Task<IActionResult> GetDocumentFiles(Guid documentId)
        {
            var documentsFiles = await _documentFileService.GetDocumentFilesByDocumentId(documentId);
            var result = documentsFiles.Select(x => new
            {
                x.Id,
                x.Name,
                UploadDate = x.UploadDate.ToLocalDateTimeFormat(),
                x.UrlFile
            });

            return Ok(result);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(EditDocumentViewModel model)
        {
            try
            {
                if (await _documentService.AnyByNumber(model.Number, model.Id))
                    return BadRequest($"Ya se encuentra registada una resolucion con el número '{model.Number}'");

                var regex = new Regex(ConstantHelpers.RESOLUTIONNUMBERPATTERN);
                var regexResult = regex.Match(model.Number);

                if (!regexResult.Success) return BadRequest("El número del acta no cumple con el patrón establecido.");

                var document = await _documentService.GetAsync(model.Id);

                document.Number = model.Number;
                document.ResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate);
                document.Matter = model.Matter;
                document.Description = model.Description;
                document.DependencyId = model.DependencyId;
                document.SorterId = model.SorterId;
                document.ResolutionCategoryId = model.ResolutionCategoryId;
                document.ShippingDate = ConvertHelpers.DatepickerToUtcDateTime(model.ShippingDate);

                await _documentService.UpdateAsync(document);

                if (model.Files != null && model.Files.Count != 0)
                {
                    foreach (var file in model.Files)
                    {
                        switch (file.ToDo)
                        {
                            case 1:
                                var extension = Path.GetExtension(file.File.FileWrapper.FileName).ToLower();
                                var fileName = $"{file.Name}-{Guid.NewGuid()}-{extension}";
                                var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RESOLUTIVE_ACTS, fileName, ConstantHelpers.FileStorage.SystemFolder.RESOLUTIVE_ACTS);
                                var newFile = new DocumentFile
                                {
                                    DocumentId = model.Id,
                                    Name = file.Name,
                                    UrlFile = url,
                                    UploadDate = DateTime.UtcNow
                                };
                                await _documentFileService.InsertAsync(newFile);
                                break;

                            case 3:
                                await _documentFileService.DeleteByIdAsync((Guid)file.Id);
                                break;

                            default:
                                break;
                        }
                    }
                }

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("Error al actualizar el documento.");
            }

        }

        [HttpGet("{id}/imprimir")]
        public async Task<IActionResult> Print(Guid id)
        {
            try
            {
                var document = await _documentService.GetAsync(id);
                var dependecy = await _documentService.GetDependencyById(document.DependencyId);
                var sorter = await _sorterService.Get(document.SorterId);

                var model = new ResolutiveActViewModel
                {
                    DependencyName = dependecy.Name,
                    Description = document.Description,
                    Matter = document.Matter,
                    Number = $"{document.Number}",
                    ResolutionDate = document.ResolutionDate.ToLocalDateFormat(),
                    SorterName = sorter.Name
                };

                if (document.ResolutionCategoryId.HasValue)
                {
                    var category = await _resolutionCategoryService.Get(document.ResolutionCategoryId.Value);
                    model.ResolutionCategoryName = category.Name;
                }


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

                var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Office/Views/ResolutiveAct/Pdf/DocumentPdf.cshtml", model);
                var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/office/resolutiveact/pdf/report.css");
                var objectSettings = new ObjectSettings
                {
                    HtmlContent = htmlContent,
                    PagesCount = true,
                    WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
                };

                var htmlToPdfDocument = new HtmlToPdfDocument
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileContents = _converter.Convert(htmlToPdfDocument);
                var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Acto-Resolutivo.pdf");
                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);

            }
            catch (Exception ex)
            {

                return Ok(ex);
            }

        }


        [HttpGet("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var files = await _documentFileService.GetDocumentFilesByDocumentId(id);
            if (files != null && files.Count() != 0)
                await _documentFileService.DeleteRangeAsync(files);

            var document = await _documentService.GetAsync(id);
            await _documentService.DeleteAsync(document);

            return Ok();
        }
    }
}
