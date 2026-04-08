using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.ResolutiveActs;
using AKDEMIC.RESOLUTIVEACTS.Areas.Admin.ViewModels.ResolutiveAct;
using AKDEMIC.RESOLUTIVEACTS.Controllers;
using AKDEMIC.RESOLUTIVEACTS.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR + "," +
        ConstantHelpers.ROLES.RESOLUTIVE_ACTS_VALIDATOR + "," +
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.LEGAL_SECREATARY)]
    [Area("Admin")]
    [Route("admin/actos-resolutivos")]
    public class ResolutiveActController : BaseController
    {
        private readonly IConverter _converter;
        private readonly IUserService _userService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IDocumentService _documentService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IDocumentFileService _documentFileService;
        private readonly IResolutionCategoryService _resolutionCategoryService;
        private readonly ISorterService _sorterService;

        public ResolutiveActController(ICloudStorageService cloudStorageService, IConverter converter,
            IUserService userService,
            IViewRenderService viewRenderService,
            IHostingEnvironment hostingEnvironment,
            UserManager<ApplicationUser> _userManager,
            IDocumentService documentService, IDataTablesService dataTablesService, IDocumentFileService documentFileService,
            IResolutionCategoryService resolutionCategoryService, ISorterService sorterService) : base(cloudStorageService, _userManager)
        {
            _converter = converter;
            _userService = userService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _documentService = documentService;
            _dataTablesService = dataTablesService;
            _documentFileService = documentFileService;
            _resolutionCategoryService = resolutionCategoryService;
            _sorterService = sorterService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetDocuments(string numberOfAct, string matter, Guid? dependencyId, string date, Guid? sorterId, Guid? categoryId, byte type, byte status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _documentService.GetDocumentsDatatable(parameters, numberOfAct, matter, dependencyId, date, sorterId, categoryId, null, null, null, User, null, null, status, type);
            return Ok(result);
        }

        public IActionResult Index()
            => View();

        [HttpPost("nuevo")]
        public async Task<IActionResult> New(NewDocumentViewModel model)
        {


            if (await _documentService.AnyByNumber(model.Number))
                return BadRequest($"Ya se encuentra registada una resolucion con el número '{model.Number}'");

            var user = await _userService.GetUserByClaim(User);

            var document = new Document
            {
                Number = model.Number,
                ResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                ShippingDate = ConvertHelpers.DatepickerToUtcDateTime(model.ShippingDate),
                Matter = model.Matter,
                SorterId = model.SorterId,
                Description = model.Description,
                DependencyId = model.DependencyId,
                ResolutionCategoryId = model.ResolutionCategoryId,
                UserId = user.Id,
                Html = model.Html,
                Status = ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.GENERATED,
                Type = model.Type
            };

            if (User.IsInRole(ConstantHelpers.ROLES.LEGAL_SECREATARY))
            {
                if (model.ToRoleName == ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR)
                {
                    document.Status = ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.SUBSCRIBE;
                }
                else
                {
                    document.Status = ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.GENERATED;
                }
            }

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
        {
            if (!User.IsInRole(ConstantHelpers.ROLES.LEGAL_SECREATARY))
                return RedirectToAction("Index");

            return View();
        }

        [HttpGet("dependencias")]
        public async Task<IActionResult> GetDependencies()
        {
            var dependencies = await _documentService.GetDependencies();
            return Ok(dependencies);
        }

        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var document = await _documentService.GetAsync(id);

            var model = new EditDocumentViewModel
            {
                Id = document.Id,
                Number = $"{document.Number}",
                ResolutionDate = document.ResolutionDate.ToLocalDateFormat(),
                ShippingDate = document.ShippingDate.ToLocalDateFormat(),
                Matter = document.Matter,
                Status = document.Status,
                Description = document.Description,
                DependencyId = document.DependencyId,
                SorterId = document.SorterId,
                Html = document.Html,
                ResolutionCategoryId = document.ResolutionCategoryId,
                Type = document.Type,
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
                var document = await _documentService.GetAsync(model.Id);

                if (document.Status != ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.GENERATED)
                    return BadRequest($"No se puede editar un documento {ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.VALUES[document.Status]}");

                //if (await _documentService.AnyByNumber(model.Number, model.Id))
                //    return BadRequest($"Ya se encuentra registada una resolucion con el número '{model.Number}'");

                //var regex = new Regex(ConstantHelpers.RESOLUTIONNUMBERPATTERN);
                //var regexResult = regex.Match(model.Number);

                //if (!regexResult.Success) return BadRequest("El número del acta no cumple con el patrón establecido.");

                //document.Number = model.Number;
                document.ResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate);
                document.Matter = model.Matter;
                document.Description = model.Description;
                document.DependencyId = model.DependencyId;
                document.SorterId = model.SorterId;
                document.ResolutionCategoryId = model.ResolutionCategoryId;
                document.ShippingDate = ConvertHelpers.DatepickerToUtcDateTime(model.ShippingDate);
                document.Html = model.Html;

                await _documentService.UpdateAsync(document);

                if (model.Files != null && model.Files.Count != 0)
                {
                    foreach (var file in model.Files)
                    {
                        switch (file.ToDo)
                        {
                            case 1:
                                var extension = Path.GetExtension(file.File.FileWrapper.FileName).ToLower();
                                var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RESOLUTIVE_ACTS, extension, ConstantHelpers.FileStorage.SystemFolder.RESOLUTIVE_ACTS);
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

                var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/ResolutiveAct/Pdf/DocumentPdf.cshtml", model);
                var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/resolutiveact/pdf/report.css");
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

        [HttpGet("{id}/imprimir-html")]
        public async Task<IActionResult> PrintHtml(Guid id)
        {
            var document = await _documentService.GetAsync(id);
            var files = await _documentFileService.GetDocumentFilesByDocumentId(document.Id);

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

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/ResolutiveAct/Pdf/DocumentHtmlPdf.cshtml", document.Html);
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

            var fileByte = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"{document.Number}.pdf");
            var mainPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (PdfDocument outPdf = new PdfDocument())
            {
                CopyPages(mainPdf, outPdf);

                foreach (var item in files)
                {
                    try
                    {
                        using (var mem = new MemoryStream())
                        {
                            await _cloudStorageService.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.RESOLUTIVE_ACTS, item.UrlFile);
                            var pdfFile = PdfReader.Open(mem, PdfDocumentOpenMode.Import);
                            CopyPages(pdfFile, outPdf);
                        }
                    }
                    catch (Exception)
                    {

                        continue;
                    }
                }

                MemoryStream stream = new MemoryStream();
                outPdf.Save(stream, false);
                var bytes = stream.ToArray();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(bytes, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
            }
        }

        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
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

        [HttpPost("{id}/aprobar")]
        public async Task<IActionResult> Approved(Guid id)
        {
            var document = await _documentService.GetAsync(id);

            if (document.Status != ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.GENERATED)
                return BadRequest("No se puede cambiar de estado al documento.");

            document.Status = ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.APPROVED;

            await _documentService.UpdateAsync(document);
            return Ok();
        }

        [HttpPost("{id}/denegar")]
        public async Task<IActionResult> Denied(Guid id)
        {
            var document = await _documentService.GetAsync(id);

            if (document.Status != ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.GENERATED)
                return BadRequest("No se puede cambiar de estado al documento.");

            document.Status = ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.DENIED;

            await _documentService.UpdateAsync(document);
            return Ok();
        }

        [HttpPost("{id}/enviar-director")]
        public async Task<IActionResult> SendDirector(Guid id)
        {
            var document = await _documentService.GetAsync(id);

            if (document.Status != ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.APPROVED)
                return BadRequest("No se puede cambiar de estado al documento.");

            document.Status = ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.SUBSCRIBE;

            await _documentService.UpdateAsync(document);
            return Ok();
        }

        [HttpPost("{id}/finalizar")]
        public async Task<IActionResult> Finalize(Guid id)
        {
            var document = await _documentService.GetAsync(id);

            if (document.Status != ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.SUBSCRIBE)
                return BadRequest("No se puede cambiar de estado al documento.");

            document.Status = ConstantHelpers.RESOLUTIVE_ACT.DOCUMENT.STATUS.FINISHED;

            await _documentService.UpdateAsync(document);
            return Ok();
        }
    }
}
