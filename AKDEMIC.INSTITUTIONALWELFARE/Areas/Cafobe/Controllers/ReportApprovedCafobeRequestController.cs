// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Data;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.ReportCafobeRequestViewModels;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using Microsoft.WindowsAzure.Storage.Auth;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFOBE)]
    [Area("Cafobe")]
    [Route("reporte/cafobe-por-estado-aprobado")]
    public class ReportApprovedCafobeRequestController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICafobeRequestService _cafobeRequestService;
        private readonly AkdemicContext _context;
        public ReportApprovedCafobeRequestController(
        IDataTablesService dataTablesService,
        ICafobeRequestService cafobeRequestService,
        IConverter dinkConverter,
        IConfigurationService configurationService,
        IOptions<CloudStorageCredentials> storageCredentials,
        IViewRenderService viewRenderService,
        IWebHostEnvironment environment,
        AkdemicContext context
        ) : base(dataTablesService, configurationService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _storageCredentials = storageCredentials;
            _hostingEnvironment = environment;
            _cafobeRequestService = cafobeRequestService;
            _context = context;
        }

        public IActionResult Index()
            => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetCafobeRequests(int? sex = -1, int? type = -1, Guid? facultyId = null, Guid? termId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? typeValue = null;
            int? sexValue = null;

            if (type != -1) typeValue = type;
            if (sex != -1) sexValue = sex;

            var result = await _cafobeRequestService.GetReportDatatable(sentParameters, typeValue, ConstantHelpers.CAFOBE_REQUEST.STATUS.APPROVED, sexValue, facultyId, termId, searchValue);
            return Ok(result);
        }

        [HttpGet("getPDF")]
        public async Task<IActionResult> GetPDF(int? type = null, int? sex = null, Guid? facultyId = null, Guid? termId = null)
        {
            var result = await _cafobeRequestService.GetReportData(type, ConstantHelpers.CAFOBE_REQUEST.STATUS.APPROVED, sex, facultyId, termId);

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

            model.CafobeRequests = result.Select(x => new CafobeRequestViewModel
            {
                UserName = x.UserName,
                FullName = x.FullName,
                TermName = x.TermName,
                FacultyName = x.FacultyName,
                TypeText = ConstantHelpers.CAFOBE_REQUEST.TYPE.VALUES.ContainsKey(x.Type) ?
                    ConstantHelpers.CAFOBE_REQUEST.TYPE.VALUES[x.Type] : "",
                SexText = ConstantHelpers.SEX.VALUES.ContainsKey(x.Sex) ?
                        ConstantHelpers.SEX.VALUES[x.Sex] : "-",
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE REGISTROS APROBADOS"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Cafobe/Views/ReportApprovedCafobeRequest/Partials/Pdf.cshtml", model);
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

        [HttpGet("excel")]
        public async Task<IActionResult> GetCafobeByStatusExcel(int? sex = -1, int? type = -1, Guid? facultyId = null, Guid? termId = null)
        {
            var query = _context.CafobeRequests.Where(x => x.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.APPROVED).AsNoTracking();

            if (type != -1) query = query.Where(x => x.Type == type);

            if (sex != -1) query = query.Where(x => x.Student.User.Sex == sex);

            if (termId != null) query = query.Where(x => x.TermId == termId);

            if (facultyId != null) query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            var cafoberequests = await query
                .Select(x => new
                {
                    x.Student.User.UserName,
                    x.Student.User.FullName,
                    TermName = x.Term.Name,
                    SexText = ConstantHelpers.SEX.VALUES.ContainsKey(x.Student.User.Sex) ?
                        ConstantHelpers.SEX.VALUES[x.Student.User.Sex] : "-",
                    FacultyName = x.Student.Career.Faculty.Name,
                    TypeText = ConstantHelpers.CAFOBE_REQUEST.TYPE.VALUES.ContainsKey(x.Type) ?
                        ConstantHelpers.CAFOBE_REQUEST.TYPE.VALUES[x.Type] : "",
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

            var fileName = $"Reporte de Cafobe.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de registros de cafobe", null);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("alto-rendimiento/{id}")]
        public async Task<IActionResult> HighPerformance(Guid id)
        {
            var cafobeRequest = await _cafobeRequestService.Get(id);

            var model = new HighPerformanceViewModel
            {
                StudentId = cafobeRequest.Id,
                TermId = cafobeRequest.TermId,
                Type = cafobeRequest.Type,
                Status = cafobeRequest.Status,
                DirectorRequestUrl = cafobeRequest.DirectorRequestUrl,
                DocumentaryProcedureVoucherUrl = cafobeRequest.DocumentaryProcedureVoucherUrl,
                LastTermHistoriesUrl = cafobeRequest.LastTermHistoriesUrl,
                DniUrl = cafobeRequest.LastTermHistoriesUrl,
                EnrollmentFormUrl = cafobeRequest.EnrollmentFormUrl,
                ConstancyHigherFifthUrl = cafobeRequest.ConstancyHigherFifthUrl,
                MeritChartHigherFifthUrl = cafobeRequest.MeritChartHigherFifthUrl
            };

            model.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return View(model);
        }

        [HttpGet("maternidad/{id}")]
        public async Task<IActionResult> Maternity(Guid id)
        {
            var cafobeRequest = await _cafobeRequestService.Get(id);

            var model = new MaternityViewModel
            {
                StudentId = cafobeRequest.Id,
                TermId = cafobeRequest.TermId,
                Type = cafobeRequest.Type,
                Status = cafobeRequest.Status,
                DirectorRequestUrl = cafobeRequest.DirectorRequestUrl,
                DocumentaryProcedureVoucherUrl = cafobeRequest.DocumentaryProcedureVoucherUrl,
                LastTermHistoriesUrl = cafobeRequest.LastTermHistoriesUrl,
                DniUrl = cafobeRequest.LastTermHistoriesUrl,
                EnrollmentFormUrl = cafobeRequest.EnrollmentFormUrl,
                BabyBirhtCertificateUrl = cafobeRequest.BabyBirhtCertificateUrl,
                BabyControlCardUrl = cafobeRequest.BabyControlCardUrl
            };

            model.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return View(model);
        }

        [HttpGet("oftalmologico/{id}")]
        public async Task<IActionResult> Ophthalmological(Guid id)
        {
            var cafobeRequest = await _cafobeRequestService.Get(id);

            var model = new OphthalmologicalViewModel
            {
                StudentId = cafobeRequest.Id,
                TermId = cafobeRequest.TermId,
                Type = cafobeRequest.Type,
                Status = cafobeRequest.Status,
                DirectorRequestUrl = cafobeRequest.DirectorRequestUrl,
                DocumentaryProcedureVoucherUrl = cafobeRequest.DocumentaryProcedureVoucherUrl,
                LastTermHistoriesUrl = cafobeRequest.LastTermHistoriesUrl,
                DniUrl = cafobeRequest.DniUrl,
                EnrollmentFormUrl = cafobeRequest.EnrollmentFormUrl,
                OpthicalMedicalDiagnosticUrl = cafobeRequest.OpthicalMedicalDiagnosticUrl,
                OpthicalProformUrl = cafobeRequest.OpthicalProformUrl
            };

            model.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return View(model);
        }

        [HttpGet("defuncion/{id}")]
        public async Task<IActionResult> FamilyDeath(Guid id)
        {
            var cafobeRequest = await _cafobeRequestService.Get(id);

            var model = new FamilyDeathViewModel
            {
                StudentId = cafobeRequest.Id,
                TermId = cafobeRequest.TermId,
                Type = cafobeRequest.Type,
                Status = cafobeRequest.Status,
                DirectorRequestUrl = cafobeRequest.DirectorRequestUrl,
                DocumentaryProcedureVoucherUrl = cafobeRequest.DocumentaryProcedureVoucherUrl,
                LastTermHistoriesUrl = cafobeRequest.LastTermHistoriesUrl,
                DniUrl = cafobeRequest.LastTermHistoriesUrl,
                EnrollmentFormUrl = cafobeRequest.EnrollmentFormUrl,
                DeathCertificateUrl = cafobeRequest.DeathCertificateUrl,
                StudentBirthCertificateUrl = cafobeRequest.StudentBirthCertificateUrl
            };

            model.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return View(model);
        }

        [HttpGet("salud/{id}")]
        public async Task<IActionResult> Health(Guid id)
        {
            var cafobeRequest = await _cafobeRequestService.Get(id);

            var model = new HealthViewModel
            {
                StudentId = cafobeRequest.Id,
                TermId = cafobeRequest.TermId,
                Type = cafobeRequest.Type,
                Status = cafobeRequest.Status,
                DirectorRequestUrl = cafobeRequest.DirectorRequestUrl,
                DocumentaryProcedureVoucherUrl = cafobeRequest.DocumentaryProcedureVoucherUrl,
                LastTermHistoriesUrl = cafobeRequest.LastTermHistoriesUrl,
                DniUrl = cafobeRequest.LastTermHistoriesUrl,
                EnrollmentFormUrl = cafobeRequest.EnrollmentFormUrl,
                MedicalRecordUrl = cafobeRequest.MedicalRecordUrl,
                TreatmentRecordUrl = cafobeRequest.TreatmentRecordUrl
            };

            model.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return View(model);
        }

        [HttpGet("estimulo/{id}")]
        public async Task<IActionResult> StimulusScholarshipOrOutstandingSportsman(Guid id)
        {
            var cafobeRequest = await _cafobeRequestService.Get(id);

            var model = new StimulusScholarshipOrOutstandingSportsmanViewModel
            {
                StudentId = cafobeRequest.Id,
                TermId = cafobeRequest.TermId,
                Type = cafobeRequest.Type,
                Status = cafobeRequest.Status,
                DirectorRequestUrl = cafobeRequest.DirectorRequestUrl,
                DocumentaryProcedureVoucherUrl = cafobeRequest.DocumentaryProcedureVoucherUrl,
                LastTermHistoriesUrl = cafobeRequest.LastTermHistoriesUrl,
                DniUrl = cafobeRequest.DniUrl,
                EnrollmentFormUrl = cafobeRequest.EnrollmentFormUrl,
                EventInvitationUrl = cafobeRequest.EventInvitationUrl,
                StudentHealthInsuranceUrl = cafobeRequest.StudentHealthInsuranceUrl,
                StudentSportParticipationUrl = cafobeRequest.StudentSportParticipationUrl

            };

            model.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return View(model);
        }
    }
}
