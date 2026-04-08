using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Postulation;
using AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Scholarship;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Office2019.Drawing.Model3D;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Controllers
{
    [Route("postulante/becas")]
    [Area("Postulant")]
    [Authorize]
    public class ScholarshipController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IScholarshipService _scholarshipService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IScholarshipFileService _scholarshipFileService;
        private readonly IPostulationService _postulationService;
        private readonly ITermService _termService;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;

        public ScholarshipController(IDataTablesService dataTablesService, IScholarshipService scholarshipService,IConverter converter, IViewRenderService viewRenderService,
            IFacultyService facultyService,
            ICareerService careerService,
            ICloudStorageService cloudStorageService, IScholarshipFileService scholarshipFileService, IPostulationService postulationService,
            UserManager<ApplicationUser> userManager, ITermService termService) : base(userManager, cloudStorageService)
        {
            _dataTablesService = dataTablesService;
            _scholarshipService = scholarshipService;
            _facultyService = facultyService;
            _careerService = careerService;
            _scholarshipFileService = scholarshipFileService;
            _postulationService = postulationService;
            _termService = termService;
            _converter = converter;
            _viewRenderService = viewRenderService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(byte? program, string date, byte? status, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _scholarshipService.GetScholarshipDatatable(parameters, User, program, date, status, search);
            return Ok(result);
        }

        [HttpGet("detalles/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var userId = _userManager.GetUserId(User);
            var postulation = await _postulationService.GetByUserIdAndScholarshipId(id, userId);
            var entity = await _scholarshipService.Get(id);
            var term = await _termService.Get(entity.TermId);

            var model = new ScholarshipViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Programs = ConstantHelpers.PROGRAMS.VALUES[entity.Program],
                TermName = term.Name,
                Requirements = entity.Requirements,
                StartDate = entity.StartDate.ToLocalDateFormat(),
                EndDate = entity.EndDate.ToLocalDateFormat(),
                BannerUrl = entity.BannerUrl,
                EditBanner = false,
                Target = entity.Target,
                Status = entity.Status,
                HasPostulated = postulation is null ? false : true,
            };

            if (entity.CareerId.HasValue)
            {
                var career = await _careerService.Get(entity.CareerId.Value);
                model.CareerName = career.Name;

                var faculty = await _facultyService.Get(career.FacultyId);
                model.FacultyName = faculty.Name;
            }

            if (postulation != null)
            {
                model.PostulationId = postulation.Id;
                model.PostulationStatus = postulation.State;
                model.PostulationIsCompleted = postulation.IsCompleted;
                model.Admitted = postulation.Admitted;
                model.Commentary = postulation.Commentary;
                model.CanEdit = postulation.CanEdit;
            }

            return View(model);
        }

        [HttpGet("get-archivos/{scholarshipId}")]
        public async Task<IActionResult> GetFiles(Guid scholarshipId)
        {
            var files = await _scholarshipFileService.GetAllByScholarshipId(scholarshipId);
            return Ok(files);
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
    }
}
