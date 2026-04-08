using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutoringStatsViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.TUTORING.ViewModels.TemplatesViewModels;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Coordinator.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_COORDINATOR)]
    [Area("Coordinator")]
    [Route("coordinador/estadisticas")]
    public class TutoringStatsController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly ITutoringProblemService _tutoringProblemService;
        private readonly ITutorService _tutorService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly ITutoringAttendanceProblemService _tutoringAttendanceProblemService;
        private readonly ITutoringAttendanceService _tutoringAttendanceService;
        private readonly ITutoringProblemFileService _tutoringProblemFileService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IConfigurationService _configurationService;
        public TutoringStatsController(
            ICareerService careerService,
            ITutoringProblemService tutoringProblemService,
            ITutorService tutorService,
            ITutoringStudentService tutoringStudentService,
            ITutoringSessionService tutoringSessionService,
            ITutoringSessionProblemService tutoringSessionProblemService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            ISupportOfficeService supportOfficeService,
            IUserService userService,
            IDataTablesService dataTablesService,
            ITermService termService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IHostingEnvironment hostingEnvironment,
            ITutoringAttendanceProblemService tutoringAttendanceProblemService,
            ITutoringAttendanceService tutoringAttendanceService,
            ITutoringProblemFileService tutoringProblemFileService,
            IConfigurationService configurationService) : base(termService, userService, dataTablesService)
        {
            _careerService = careerService;
            _tutoringProblemService = tutoringProblemService;
            _tutorService = tutorService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionService = tutoringSessionService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _supportOfficeService = supportOfficeService;
            _tutoringAttendanceProblemService = tutoringAttendanceProblemService;
            _tutoringAttendanceService = tutoringAttendanceService;
            _tutoringProblemFileService = tutoringProblemFileService;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Obtiene la vista inicial de estadisticas para el coordiandor de tutoría logeado
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));

            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);

            var career = await _careerService.Get(coordinator.CareerId);
            var model = new TutoringStatsSchoolViewModel
            {
                Id = career.Id,
                Name = career.Name
            };

            ViewBag.QuantitySession = quantitySession;
            return View(model);
        }

        /// <summary>
        /// Obtiene la vista de los tutorads por oficina de soporte según lo filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="supportOfficeId">Identificador de la oficina de soporte</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("periodo/{termId}/oficina/{supportOfficeId}/tutorados")]
        public async Task<IActionResult> SupportOfficeStats(Guid termId, Guid supportOfficeId, string tutorId = null)
        {
            var term = await _termService.Get(termId);
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var career = await _careerService.Get(coordinator.CareerId);
            var tutor = !string.IsNullOrEmpty(tutorId) ? await _tutorService.GetWithData(tutorId) : null;
            var supportOffice = await _supportOfficeService.Get(supportOfficeId);
            var model = new TutoringStatsSupportOfficeViewModel
            {
                Id = supportOfficeId,
                Name = supportOffice?.Name,
                CareerName = career.Name,
                TermName = term?.Name,
                TutorName = tutor?.User?.FullName
            };
            return View(model);
        }

        [HttpGet("tutor/datatable/get")]
        public async Task<IActionResult> GetCareerTutorStatsDatatable(Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutorService.GetReportStatsByTutorsDataTable(sentParameters, termId, coordinator.CareerId, search, User);

            return Ok(result);
        }

        [HttpGet("problemas/datatable/get")]
        public async Task<IActionResult> GetCareerProblemStatsDatatable(Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringProblemService.GetReportStatsProblemsDataTable(sentParameters, termId, coordinator.CareerId, category, null, search);

            return Ok(result);
        }

        [HttpGet("oficina/datatable/get")]
        public async Task<IActionResult> GetCareerSchoolOfficeStatsDatatable(Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supportOfficeService.GetReportStatsSupportOfficeDatatable(sentParameters, termId, coordinator.CareerId, null, null);

            return Ok(result);
        }





        [HttpGet("periodo/{termId}/oficina/{supportOfficeId}/tutorados/get")]
        public async Task<IActionResult> GetTutoringStudentsByOffice(Guid termId, Guid supportOfficeId, string tutorId = null)
        {
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, null, supportOfficeId, coordinator.CareerId, termId, null, true);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                name = x.TutoringStudent.Student.User.FullName,
                dni = x.TutoringStudent.Student.User.Dni,
                userName = x.TutoringStudent.Student.User.UserName,
                campus = x.TutoringStudent.Student.Campus.Name,
                career = x.TutoringStudent.Student.Career.Name,
                admissionTerm = x.TutoringStudent.Student.AdmissionTerm.Name,
                session = $"{x.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSession.EndTime.ToLocalTimeFormat()}",
                location = $"{x.TutoringSession.Classroom.Description} | {x.TutoringSession.Classroom.Building.Name} | {x.TutoringSession.Classroom.Building.Campus.Name}",
                tutor = x.TutoringSession.Tutor.User.RawFullName,
                datetime = x.SendTime?.ToLocalDateTimeFormat() ?? "---"
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = result.RecordsFiltered,
                RecordsTotal = result.RecordsTotal
            };
            return Ok(newResult);
        }



        [HttpGet("{termId}/pdf-tutor-stats")]
        public async Task<IActionResult> ExportPdfTutorStats(Guid termId)
        {
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.GetWithData(user.Id);
            var tutorData = await _tutorService.GetReportStatsByTutorsPDF(termId, coordinator.CareerId);
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var term = await _termService.Get(termId);
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));

            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfTutorsViewModel()
            {
                CareerName = coordinator.Career.Name,
                Status = 2,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                TermName = term.Name,
                QuantitySession = quantitySession,
                Result = tutorData
            };

            model.TotalTutoringStudents = model.Result.Sum(x => x.TutoringStudents);
            model.TotalDataTutoringStudents = model.Result.Sum(x => x.DataTutoringStudents);
            model.TotalSingleSessions = model.Result.Sum(x => x.SingleSessions);
            model.TotalReferred = model.Result.Sum(x => x.Referred);
            model.TotalAttended = model.Result.Sum(x => x.Attended);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsTutor.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        [HttpGet("{termId}/pdf-problem-school-stats")]
        public async Task<IActionResult> ExportPdfProblemSchoolStats(Guid termId)
        {
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, coordinator.CareerId, null, null);

            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfProblemViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result
            };

            model.TotalCount = model.Result.Sum(x => x.Count);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsProblem.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        #region TutorStats Section

        [HttpGet("periodo/{termId}/tutor/{tutorId}")]
        public async Task<IActionResult> TutorStats(string tutorId, Guid termId)
        {
            var tutor = await _tutorService.GetWithData(tutorId);
            var career = await _careerService.Get(tutor.CareerId);
            var term = await _termService.Get(termId);
            var model = new TutoringStatsTutorViewModel
            {
                Id = tutor.UserId,
                Name = tutor.User.FullName,
                CareerId = tutor.CareerId,
                CareerName = career.Name,
                TermName = term.Name,
                TermId = term.Id
            };
            return View(model);
        }


        [HttpGet("periodo/{termId}/tutor/{tutorId}/tutorados/datatable/get")]
        public async Task<IActionResult> GetTutorTutoringStudentStatsDatatable(string tutorId, Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringStudentService.GetReportStatsForTutorDataTable(sentParameters, termId, coordinator.CareerId, tutorId, search);

            return Ok(result);
        }

        [HttpGet("periodo/{termId}/tutor/{tutorId}/problemas/datatable/get")]
        public async Task<IActionResult> GetTutorProblemsStatsDatatable(string tutorId, Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringProblemService.GetReportStatsProblemsDataTable(sentParameters, termId, coordinator.CareerId, category, tutorId, search);
            return Ok(result);
        }

        [HttpGet("periodo/{termId}/tutor/{tutorId}/oficina/datatable/get")]
        public async Task<IActionResult> GetTutorOfficeStatsDatatable(Guid termId, string tutorId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supportOfficeService.GetReportStatsSupportOfficeDatatable(sentParameters, termId, coordinator.CareerId, tutorId, null);

            return Ok(result);
        }

        [HttpGet("periodo/{termId}/tutor/{tutorId}/referidos/datatable/get")]
        public async Task<IActionResult> GetTutorReferredStatsDatatable(string tutorId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);

            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetReportStatsTutoringSessionStudentDatatable(sentParameters, termId, coordinator.CareerId, tutorId, null);

            return Ok(result);
        }



        [HttpGet("tutorado-referido/{tutoringSessionStudentId}/get")]
        public async Task<IActionResult> GetTutoringSessionDetailInformation(Guid tutoringSessionStudentId)
        {
            var result = await _tutoringSessionStudentService.GetTutoringSessionData(tutoringSessionStudentId);
            return Ok(result);
        }


        [HttpGet("sesion-tutoria/problemas/datatable/get")]
        public async Task<IActionResult> GetTutoringStudentSessionProblemsDatatable(Guid tutoringSessionId)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionProblemService.GetTutoringStudentSessionProblemsDatatable(sentParameters, tutoringSessionId);
            return Ok(result);
        }



        [HttpGet("periodo/{termId}/tutor/{tutorId}/pdf-problem-tutor-stats")]
        public async Task<IActionResult> ExportPdfProblemTutorStats(string tutorId, Guid termId, byte? category = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, coordinator.CareerId, category, tutorId);

            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfProblemViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result
            };

            model.TotalCount = model.Result.Sum(x => x.Count);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsProblem.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        [HttpGet("periodo/{termId}/tutor/{tutorId}/pdf-student-tutor-stats")]
        public async Task<IActionResult> ExportPdfStudentTutorStats(string tutorId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);

            var career = await _careerService.Get(coordinator.CareerId);
            var term = await _termService.Get(termId);

            var result = await _tutoringStudentService.GetReportStatsForTutorPDF(termId, coordinator.CareerId, tutorId);

            var model = new ExportPdfStudentViewModel()
            {
                Career = career.Name,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                TermName = term.Name,
                Result = result
            };

            model.TotalMultipleSessions = model.Result.Sum(x => x.MultipleSessions);
            model.TotalSingleSessions = model.Result.Sum(x => x.SingleSessions);
            model.TotalReferred = model.Result.Sum(x => x.Referred);
            model.TotalAttended = model.Result.Sum(x => x.Attended);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsStudent.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }
        #endregion





    }
}
