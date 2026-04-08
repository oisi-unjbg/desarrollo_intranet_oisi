using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.INSTITUTIONALWELFARE.Controllers
{

    [AllowAnonymous]
    [Route("[controller]")]
    public class TestController : BaseController
    {
        private readonly IConverter _converter;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IViewRenderService _viewRenderService;

        public TestController(
            IConverter converter,
            IOptions<CloudStorageCredentials> storageCredentials,
            IViewRenderService viewRenderService
            )
        {
            _converter = converter;
            _storageCredentials = storageCredentials;

            _viewRenderService = viewRenderService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public class PreviewViewModel
        {
            public string Text { get; set; }
        }

        [HttpGet("pdf-pruebaasdasd.pdf")]
        public async Task<IActionResult> GetPdfPruebaASD()
        {
            var model = new PreviewViewModel
            {
                Text = "Documento de prueba"
            };

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Test/PreviewPdf.cshtml", model);

            var objectSettings = new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8"
                }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        [HttpPost("prev-pdf")]
        public async Task<IActionResult> GetPreviewPdf(PreviewViewModel model)
        {
            var name = "832b8f0b-e8c8-4448-b7e8-f917fae1e0ae";

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Test/PreviewPdf.cshtml", model);

            var objectSettings = new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8"
                }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return Ok(fileByte);
            //return File(fileByte, "application/pdf", "prev.pdf");
        }


        [HttpPost("subir-archivo-url")]
        public async Task<IActionResult> GetUrlFile(PreviewViewModel model)
        {
            var name = "832b8f0b-e8c8-4448-b7e8-f917fae1e0ae";

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Test/PreviewPdf.cshtml", model);

            var objectSettings = new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8"
                }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);
            var storage = new CloudStorageService(_storageCredentials);
            var url = await storage.UploadFile(new MemoryStream(fileByte), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_SCHOLARSHIP_FORMAT, name, ".pdf", ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE);
            return Ok(url);
        }

        [HttpPost("archivo-firmado")]
        public async Task<IActionResult> POSTEST(string uuid)
        {
            return Ok();
        }
    }
}
