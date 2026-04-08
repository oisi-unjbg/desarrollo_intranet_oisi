// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.ReportCafobeRequestViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.CORE.Extensions;
using DinkToPdf.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFOBE)]
    [Area("Cafobe")]
    [Route("cafobe/constancias")]
    public class ConstancyGeneratorCafobeByStudentController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICafobeRequestService _cafobeRequestService;

        public ConstancyGeneratorCafobeByStudentController(
            ICafobeRequestService cafobeRequestService,
            IConverter dinkConverter,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment environment,
            IDataTablesService dataTablesService,
            IConfigurationService configurationService,
            IViewRenderService viewRenderService
        ) : base(dataTablesService, configurationService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _cafobeRequestService = cafobeRequestService;
            _storageCredentials = storageCredentials;
            _hostingEnvironment = environment;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(int? type = -1, Guid? termId = null, Guid? careerId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? typeValue = null;

            if (type != -1) typeValue = type;

            var result = await _cafobeRequestService.GetAllDatatable(sentParameters, typeValue, ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.APPROVED , termId, careerId, searchValue);
            return Ok(result);
        }

        //[HttpGet("getPDF")]
        //public async Task<IActionResult> GetConstancyByStudentPdf(Guid cafobeId)
        //{
        //    var result = await _cafobeRequestService.GetDataById(cafobeId);

        //    var model = new ReportConstancyPdfViewModel
        //    {
        //        Term = result.TermName,
        //        Career = result.CareerName,
        //        Faculty = result.FacultyName
        //    };

        //    var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
        //    if (!string.IsNullOrEmpty(logoConfiguration))
        //    {
        //        using (var mem = new MemoryStream())
        //        {
        //            var storage = new CloudStorageService(_storageCredentials);
        //            await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

        //            var extension = Path.GetExtension(logoConfiguration);
        //            extension = extension.Replace(".", "");
        //            model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
        //        }
        //    }
        //    else
        //        model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

        //    model.CafobeRequest = new CafobeRequestViewModel();

        //    model.CafobeRequest.FullName = result.FullName;
        //    model.CafobeRequest.FacultyName = result.FacultyName;
        //    model.CafobeRequest.TypeText = result.TypeText;
        //    model.CafobeRequest.TermName = result.TermName;
        //    model.CafobeRequest.ActualDate = DateTime.UtcNow.ToLocalDateTimeFormat();

        //    var globalSettings = new DinkToPdf.GlobalSettings
        //    {
        //        ColorMode = DinkToPdf.ColorMode.Color,
        //        Orientation = DinkToPdf.Orientation.Landscape,
        //        PaperSize = DinkToPdf.PaperKind.A4,
        //        Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
        //        DocumentTitle = $"CONSTANCIA DE CAFOBE"
        //    };

        //    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Cafobe/Views/ConstancyGeneratorCafobeByStudent/Partials/PDF.cshtml", model);
        //    var objectSettings = new DinkToPdf.ObjectSettings
        //    {
        //        PagesCount = true,
        //        HtmlContent = viewToString,
        //        WebSettings = { DefaultEncoding = "utf-8" },
        //        FooterSettings = {
        //                FontName = "Arial",
        //                FontSize = 9,
        //                Line = false,
        //                Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
        //                Center = "",
        //                Right = "Pag: [page]/[toPage]"
        //        }
        //    };
        //    var pdf = new DinkToPdf.HtmlToPdfDocument()
        //    {
        //        GlobalSettings = globalSettings,
        //        Objects = { objectSettings }
        //    };
        //    var fileByte = _dinkConverter.Convert(pdf);
        //    return File(fileByte, "application/pdf");
        //}

        [HttpGet("getPDF")]
        public async Task<IActionResult> GenerateConstancy(Guid cafobeId)
        {
            var result = await _cafobeRequestService.GetDataById(cafobeId);

            var model = new ReportConstancyPdfViewModel
            {
                Term = result.TermName,
                Career = result.CareerName,
                Faculty = result.FacultyName,
                InstitutionName = ConstantHelpers.Institution.Names[ConstantHelpers.GENERAL.Institution.Value]
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            model.CafobeRequest = new CafobeRequestViewModel();

            model.CafobeRequest.FullName = result.FullName;
            model.CafobeRequest.FacultyName = result.FacultyName;
            model.CafobeRequest.TypeText = result.TypeText;
            model.CafobeRequest.TermName = result.TermName;
            model.CafobeRequest.ActualDate = DateTime.UtcNow;

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Cafobe/Views/ConstancyGeneratorCafobeByStudent/Partials/PDF.cshtml", model);

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Landscape,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 },
                },
                Objects =
                {
                    new DinkToPdf.ObjectSettings()
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings =
                        {
                            DefaultEncoding = "utf-8"
                        }
                    }
                }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", "Constancia de Atención.pdf");
        }
    }
}
