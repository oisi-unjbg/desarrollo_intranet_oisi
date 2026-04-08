// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Implementations;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using ClosedXML.Excel;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Data;
using AKDEMIC.CORE.Extensions;
using Microsoft.WindowsAzure.Storage.Auth;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.ReportCafobeRequestViewModels;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFOBE)]
    [Area("Cafobe")]
    [Route("reporte/cafobe-rendicion-de-cuenta")]
    public class ReportCafobeRequestDetailController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICafobeRequestDetailService _cafobeRequestDetailService;
        private readonly AkdemicContext _context;
        public ReportCafobeRequestDetailController(
        IConverter dinkConverter,
        IConfigurationService configurationService,
        IDataTablesService dataTablesService,
        ICafobeRequestDetailService cafobeRequestDetailService,
        IOptions<CloudStorageCredentials> storageCredentials,
        IViewRenderService viewRenderService,
        IWebHostEnvironment environment,
        AkdemicContext context
        ) : base(dataTablesService, configurationService)
        {
            _dinkConverter = dinkConverter;
            _cafobeRequestDetailService = cafobeRequestDetailService;
            _context = context;
            _hostingEnvironment = environment;
            _viewRenderService = viewRenderService;
        }

        public IActionResult Index()
        => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetCafobeRequestDetails(int? sex = -1, int? type = -1, int? status = -1, Guid? facultyId = null, Guid? termId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? typeValue = null;
            int? statusValue = null;
            int? sexValue = null;

            if (type != -1) typeValue = type;
            if (status != -1) statusValue = status;
            if (sex != -1) sexValue = sex;

            var result = await _cafobeRequestDetailService.GetReportDatatable(sentParameters, typeValue, statusValue, sexValue, facultyId, termId, searchValue);
            return Ok(result);
        }

        [HttpGet("excel")]
        public async Task<IActionResult> GetCafobeRequestExcel(int? sex = -1, int? type = -1, int? status = -1, Guid? facultyId = null, Guid? termId = null)
        {
            var query = _context.CafobeRequestDetails.AsNoTracking();

            if (type != -1) query = query.Where(x => x.CafobeRequest.Type == type);

            if (sex != -1) query = query.Where(x => x.CafobeRequest.Student.User.Sex == sex);

            if (status != -1) query = query.Where(x => x.Status == status);

            if (termId != null) query = query.Where(x => x.CafobeRequest.TermId == termId);

            if (facultyId != null) query = query.Where(x => x.CafobeRequest.Student.Career.FacultyId == facultyId);

            var cafoberequests = await query
                .Select(x => new
                {
                    x.CafobeRequest.Student.User.UserName,
                    x.CafobeRequest.Student.User.FullName,
                    TermName = x.CafobeRequest.Term.Name,
                    SexText = ConstantHelpers.SEX.VALUES.ContainsKey(x.CafobeRequest.Student.User.Sex) ?
                        ConstantHelpers.SEX.VALUES[x.CafobeRequest.Student.User.Sex] : "-",
                    FacultyName = x.CafobeRequest.Student.Career.Faculty.Name,
                    TypeText = ConstantHelpers.CAFOBE_REQUEST.TYPE.VALUES.ContainsKey(x.CafobeRequest.Type) ?
                        ConstantHelpers.CAFOBE_REQUEST.TYPE.VALUES[x.CafobeRequest.Type] : "",
                    StatusText = ConstantHelpers.CAFOBE_REQUEST.STATUS.VALUES.ContainsKey(x.Status) ?
                        ConstantHelpers.CAFOBE_REQUEST.STATUS.VALUES[x.Status] : "",
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código de alumno");
            dt.Columns.Add("Nombre de alumno");
            dt.Columns.Add("Periodo de ingreso");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Estado");

            foreach (var item in cafoberequests)
                dt.Rows.Add(item.UserName, item.FullName, item.TermName, item.SexText, item.FacultyName, item.TypeText, item.StatusText);

            dt.AcceptChanges();

            //var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Rendicion de cuenta.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de registros de Rendición de cuenta", null);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("getPDF")]
        public async Task<IActionResult> GetPDF(int? sex = -1, int? type = -1, int? status = -1, Guid? facultyId = null, Guid? termId = null)
        {
            var result = await _cafobeRequestDetailService.GetReportData(type, status, sex, facultyId, termId);

            var model = new ReportPdfViewModel
            {
                InstitutionName = ConstantHelpers.Institution.Names[ConstantHelpers.GENERAL.Institution.Value]
            };

            var logoConfiguration = await _configurationService.GetValueByKey(Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            model.CafobeRequestDetails = result.Select(x => new CafobeRequestDetailViewModel
            {
                UserName = x.UserName,
                FullName = x.FullName,
                TermName = x.TermName,
                FacultyName = x.FacultyName,
                TypeText = x.TypeText,
                SexText = x.SexText,
                StatusText = x.StatusText
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE REGISTROS APROBADOS"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Cafobe/Views/ReportCafobeRequestDetail/Partials/Pdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }



    }
}
