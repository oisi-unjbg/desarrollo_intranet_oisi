using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Postulation;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/postulaciones")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class PostulationController : BaseController
    {
        private readonly IPostulationService _postulationService;
        private readonly IScholarshipService _scholarshipService;
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IPostulationFileService _postulationFileService;
        private readonly ICareerService _careerService;
        private readonly IPostulationInformationService _postulationInformationService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly AkdemicContext _context;
        private IConverter _dinkConverter;

        public PostulationController(IDataTablesService dataTablesService, IPostulationService postulationService,
            IScholarshipService scholarshipService, IQuestionnaireService questionnaireService,IConverter converter, IViewRenderService viewRenderService,
            IPostulationFileService postulationFileService, ICareerService careerService, IPostulationInformationService postulationInformationService,
            IWebHostEnvironment hostingEnvironment,
            IConverter dinkConverter,
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials,
            AkdemicContext context) : base(dataTablesService, configurationService)
        {
            _dinkConverter = dinkConverter;
            _postulationService = postulationService;
            _scholarshipService = scholarshipService;
            _questionnaireService = questionnaireService;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _postulationFileService = postulationFileService;
            _careerService = careerService;
            _postulationInformationService = postulationInformationService;
            _hostingEnvironment = hostingEnvironment;
            _context = context;
            _storageCredentials = storageCredentials;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? scholarshipId, byte? state, string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _postulationService.GetPostulationsDatatable(parameters, scholarshipId, state, search);
            return Ok(result);
        }

        [HttpGet("detalles/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var postulation = await _postulationService.Get(id);
            var questionnaire = await _questionnaireService.Get(postulation.QuestionnaireId);
            var scholarship = await _scholarshipService.Get(questionnaire.ScholarshipId);
            var model = new PostulationViewModel
            {
                Id = id,
                ApplicationDate = postulation.ParsedCreatedAt,
                ProgramName = ConstantHelpers.PROGRAMS.VALUES[scholarship.Program],
                ScholarshipName = scholarship.Name,
                TargetName = ConstantHelpers.SCHOLARSHIPTARGET.VALUES[scholarship.Target],
                State = postulation.State,
                Commentary = postulation.Commentary,
                Admitted = postulation.Admitted,
                ExternalUser = postulation.PostulationInformationId.HasValue,
                HasUserResponse = postulation.HasUserResponse
            };

            if (postulation.PostulationInformationId.HasValue)
            {
                var postulationInformation = await _postulationInformationService.Get(postulation.PostulationInformationId.Value);

                if (postulationInformation.CareerApplyId.HasValue)
                {
                    var career = await _careerService.Get(postulationInformation.CareerApplyId.Value);
                    model.CareerApply = career.Name;
                }
            }

            return View(model);
        }

        [HttpGet("{postulationId}/cuestionario")]
        public IActionResult Questionnaire(Guid postulationId)
        {
            ViewBag.PostulationId = postulationId;
            return View();
        }

        [HttpGet("respuestas/{postulationId}/get")]
        public async Task<IActionResult> GetQuestionnaries(Guid postulationId)
        {
            var questionnarieByUser = await _postulationService.GetQuestionnaireByPostulationId(postulationId);

            var questionnaireResolution = new QuestionnaireResolutionViewModel
            {
                QuestionnaireId = questionnarieByUser.Questionnaire.Id,
                Sections = questionnarieByUser.Questionnaire.QuestionnaireSections
                                            .Select(y => new SectionResolutionViewModel
                                            {
                                                Title = y.Title,
                                                Questions = y.QuestionnaireQuestions
                                                    .Select(z => new QuestionResolutionViewModel
                                                    {
                                                        Id = z.Id,
                                                        Description = z.Description,
                                                        Type = z.Type,
                                                        Response = z.QuestionnaireAnswerByUsers
                                                                   .Where(a => a.PostulationId == questionnarieByUser.Id)
                                                                   .Select(a => a.AnswerDescription).FirstOrDefault(),
                                                        Answers = z.QuestionnaireAnswers
                                                                    .Select(a => new AnswerResolutionViewModel
                                                                    {
                                                                        Id = a.Id,
                                                                        Description = a.Description,
                                                                        Selected = a.QuestionnaireAnswerByUsers
                                                                                    .Where(au => au.QuestionnaireAnswerId == a.Id && au.PostulationId == questionnarieByUser.Id)
                                                                                    .FirstOrDefault() == null ? false : true
                                                                    }).ToList()
                                                    }).ToList()
                                            }).ToList()
            };

            if (questionnaireResolution == null) return PartialView();

            return PartialView("Partials/_QuestionnaireAnswers", questionnaireResolution);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(PostulationViewModel model)
        {
            var postulation = await _postulationService.Get(model.Id);

            postulation.State = model.State;
            postulation.Admitted = null;
            postulation.Commentary = null;
            postulation.CanEdit = false;
            postulation.HasUserResponse = false;

            if (model.State == ConstantHelpers.SCHOLARSHIP.POSTULATION.States.OBSERVED)
            {
                postulation.Commentary = model.Commentary;
                postulation.CanEdit = true;
            }

            if (model.State == ConstantHelpers.SCHOLARSHIP.POSTULATION.States.APPROVED)
                postulation.Admitted = model.Admitted;

            await _postulationService.Update(postulation);
            return Ok();
        }

        [HttpGet("get-requerimientos")]
        public async Task<IActionResult> GetRequirements(Guid postulationId)
        {
            var files = await _postulationFileService.GetAllByPostulationId(postulationId);
            var result = files.Select(x => x.Id).ToArray();
            return Ok(result);
        }

        [HttpGet("descargar-formulario-pdf")]
        public async Task<IActionResult> QuestionnaireAsPDF(Guid postulationId)
        {
            var questionnarieByUser = await _postulationService.GetQuestionnaireByPostulationId(postulationId);
            var postulation = await _postulationService.Get(postulationId);
            var scholarship = await _scholarshipService.Get(questionnarieByUser.Questionnaire.ScholarshipId);
            var model = new PostulationPdfViewModel
            {
                PostulationDateTime = postulation.CreatedAt.ToLocalDateTimeFormat(),
                Programs = ConstantHelpers.PROGRAMS.VALUES[scholarship.Program],
                TargetName = ConstantHelpers.SCHOLARSHIPTARGET.VALUES[scholarship.Target],
                ScholarshipName = scholarship.Name
            };

            var questionnaireResolution = new QuestionnaireResolutionViewModel
            {
                QuestionnaireId = questionnarieByUser.Questionnaire.Id,
                Sections = questionnarieByUser.Questionnaire.QuestionnaireSections
                                           .Select(y => new SectionResolutionViewModel
                                           {
                                               Title = y.Title,
                                               Questions = y.QuestionnaireQuestions
                                                   .Select(z => new QuestionResolutionViewModel
                                                   {
                                                       Id = z.Id,
                                                       Description = z.Description,
                                                       Type = z.Type,
                                                       Response = z.QuestionnaireAnswerByUsers
                                                                  .Where(a => a.PostulationId == questionnarieByUser.Id)
                                                                  .Select(a => a.AnswerDescription).FirstOrDefault(),
                                                       Answers = z.QuestionnaireAnswers
                                                                   .Select(a => new AnswerResolutionViewModel
                                                                   {
                                                                       Id = a.Id,
                                                                       Description = a.Description,
                                                                       Selected = a.QuestionnaireAnswerByUsers
                                                                                   .Where(au => au.QuestionnaireAnswerId == a.Id && au.PostulationId == questionnarieByUser.Id)
                                                                                   .FirstOrDefault() == null ? false : true
                                                                   }).ToList()
                                                   }).ToList()
                                           }).ToList()
            };

            model.Questionnaire = questionnaireResolution;

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 15,
                    Left = 12,
                    Right = 12,
                    Top = 12,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Postulation/QuestionnairePDF.cshtml", model);
            //var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/publication/respondQuestionaire.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                //WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
                WebSettings = { DefaultEncoding = "UTF-8" }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Cuestionario-Postulante.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
            //return View("/Areas/Admin/Views/Postulation/QuestionnairePDF.cshtml",model);
        }

        [HttpGet("excel")]
        public async Task<IActionResult> GetExcelReport(Guid? scholarshipId, byte state)
        {
            var query = _context.Postulations.AsNoTracking();

            if (scholarshipId.HasValue)
                query = query.Where(x => x.Questionnaire.ScholarshipId == scholarshipId);

            if (state != 0)
                query = query.Where(x => x.State == state);


            var postulation = await query
                .Select(x => new
                {
                    Id = x.Id,
                    CreatedAtStr = x.CreatedAt.ToLocalDateFormat(),
                    UserFullName = x.User.Id == null ? x.PostulationInformation.FullName : x.User.FullName,
                    PostulationEmail = x.User.Id == null? x.PostulationInformation.Email : x.User.Email,
                    ScholarshipName = x.Questionnaire.Scholarship.Name,
                    x.State,
                    StateText = ConstantHelpers.ACADEMIC_EXCHANGE.POSTULATION_STATE.VALUES.ContainsKey(x.State) ?
                    ConstantHelpers.ACADEMIC_EXCHANGE.POSTULATION_STATE.VALUES[x.State] : "",
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Postulaciones"
            };
            dt.Columns.Add("Nombre Postulante");
            dt.Columns.Add("Email");
            dt.Columns.Add("Beca");
            dt.Columns.Add("Fecha Postulación");
            dt.Columns.Add("Estado");

            foreach (var item in postulation)
                dt.Rows.Add(item.UserFullName, item.PostulationEmail, item.ScholarshipName, item.CreatedAtStr, item.StateText);

            dt.AcceptChanges();

            //var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Postulaciones.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de registros de Postulaciones", null);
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
        public async Task<IActionResult> GetPDF(Guid? scholarshipId, byte state)
        {
            var result = await _postulationService.GetPostulationsReport(scholarshipId, state);

            var model = new PostulationReportViewModel
            {
                InstitutionName = ConstantHelpers.Institution.Names[ConstantHelpers.GENERAL.Institution.Value]
            };

            var logoConfiguration = await _configurationService.GetValueByKey(AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, AKDEMIC.CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + AKDEMIC.CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.Postulations = result.Select(x => new LstPostulationViewModel
            {
                CreatedAt = x.CreatedAtStr,
                UserName = x.UserFullName,
                PostulationEmail = x.PostulationEmail,
                ScholarShipName = x.ScholarshipName,
                StateText = x.StateText,
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE POSTULACIONES"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Postulation/Partials/Pdf.cshtml", model);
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
