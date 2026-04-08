// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Support.Controllers
{
    [Area("Support")]
    [Route("soporte/firma-digital")]
    public class DigitalSignController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;

        public DigitalSignController(IOptions<CloudStorageCredentials> storageCredentials,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment)
        {
            _storageCredentials = storageCredentials;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index() => View();

        [Route("index2")]
        public IActionResult Index2() => View();

        [Route("index3")]
        public IActionResult Index3() => View();

        [Route("sign-ok")]
        public async Task<IActionResult> SignOk(List<IFormFile> files, IFormFile attach)
        {
            var pathOut = "";
            if (Request.ContentLength == 0)
                return RedirectToAction("Landing", new { url = pathOut });

            try
            {
                foreach (var item in Request.Form.Files)
                {
                    //HttpPostedFile postfile = Request.Files[file] as HttpPostedFile;
                    if (item.Length == 0)
                    {
                        //return BadRequest("File not sent");
                    }
                    else
                    {
                        //var folderPath = AppDomain.CurrentDomain.BaseDirectory + "signed";
                        //var filePath = Path.Combine(folderPath, Path.GetFileName(item.FileName));
                        //pathOut = filePath;

                        //Directory.CreateDirectory(folderPath);

                        //using (var stream = new FileStream(filePath, FileMode.Create))
                        //{
                        //    await item.CopyToAsync(stream);
                        //    //file.SaveAs(savedFileName);
                        //}

                        var storage = new CloudStorageService(_storageCredentials);
                        pathOut = await storage.UploadFile(item.OpenReadStream(), "bit4id", Path.GetFileNameWithoutExtension(item.FileName), Path.GetExtension(item.FileName), null);
                    }
                }
            }
            catch (Exception ex)
            {
                return Ok(ex);
            }

            return RedirectToAction("Landing", new { url = pathOut });
        }

        [HttpPost("preview")]
        public async Task<IActionResult> PdfDocumentPreview(string summernote)
        {
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Support/Views/DigitalSign/PdfTemplate.cshtml", summernote);
            //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"assets/css/style.bundle.css");

            var document = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 1, Bottom = 1, Left = 1, Right = 1, Unit = DinkToPdf.Unit.Inches },
                    DocumentTitle = $"Documento PDF",
                    DPI = 300
                },
                Objects = {
                    new DinkToPdf.ObjectSettings() {
                        //PagesCount = true,
                        //HtmlContent = $"<div style='font-size:12px !important;font-family:Arial;text-align: right;'>Page 1 of 1</div>",
                        HtmlContent = viewToString,
                        //HtmlContent = summernote,
                        WebSettings = { DefaultEncoding = "utf-8", EnableIntelligentShrinking = false },
                        //HeaderSettings = { FontSize = 11, Right = "Page [page] of [toPage]", FontName = "Arial", Left = "Page [page] of [toPage]" },
                    }
                }
            };

            var fileByte = _dinkConverter.Convert(document);
            var filename = $"{document.GlobalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> GeneratePdfDDocument(string summernote)
        {
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Support/Views/DigitalSign/PdfTemplate.cshtml", summernote);
            //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"assets/css/style.bundle.css");

            var document = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 1, Bottom = 1, Left = 1, Right = 1, Unit = DinkToPdf.Unit.Inches },
                    DocumentTitle = $"Documento PDF",
                    DPI = 300
                },
                Objects = {
                    new DinkToPdf.ObjectSettings() {
                        //PagesCount = true,
                        //HtmlContent = $"<div style='font-size:12px !important;font-family:Arial;text-align: right;'>Page 1 of 1</div>",
                        HtmlContent = viewToString,
                        //HtmlContent = summernote,
                        WebSettings = { DefaultEncoding = "utf-8", EnableIntelligentShrinking = false },
                        //HeaderSettings = { FontSize = 11, Right = "Page [page] of [toPage]", FontName = "Arial", Left = "Page [page] of [toPage]" },
                    }
                }
            };

            var fileByte = _dinkConverter.Convert(document);
            var filename = $"{document.GlobalSettings.DocumentTitle}.pdf";

            using (var memory = new MemoryStream(fileByte))
            {
                var storage = new CloudStorageService(_storageCredentials);
                //var path = await storage.UploadFile(memory, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, ".pdf");
                //path = path.Replace($"\\", "/");
                //var fileUrl = Url.GenerateLink(nameof(HomeController.DownloadFile), "Home", Request.Scheme, new { area = "" });//, path = path });
                //fileUrl += $"/{path}";

                var fileUrl = await storage.UploadFile(memory, "bit4idtest", ".pdf");

                var result = new
                {
                    fileUrl = fileUrl,
                    title = filename
                };
                return Ok(result);
            }
        }

        [HttpPost("summertest/template")]
        public IActionResult PdfTemplate(string summernote)
        {
            return View((object)summernote);
        }

        [Route("landing")]
        public IActionResult Landing(string url)
        {
            return View((object)url);
        }

        [Route("filename")]
        public IActionResult FileName(string filename)
        {
            var form = Request;
            return Ok();
        }
    }
}
