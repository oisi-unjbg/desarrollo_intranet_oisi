// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Report.ViewModels.TutoringStatsViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.ViewModels.TemplatesViewModels;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TUTORING_ADMIN + "," +
        ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN + "," +
        ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR)]
    [Area("Report")]
    [Route("reporte/estadisticas")]
    public class TutoringStatsController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;
        private readonly ITutorService _tutorService;
        private readonly ICareerService _careerService;
        private readonly ITutoringProblemService _tutoringProblemService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringFacultyCoordinatorService _tutoringFacultyCoordinatorService;

        public TutoringStatsController(
            IConfigurationService configurationService,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            ITutorService tutorService,
            ICareerService careerService,
            ITutoringProblemService tutoringProblemService,
            ITutoringSessionProblemService tutoringSessionProblemService,
            ISupportOfficeService supportOfficeService,
            ITutoringSessionService tutoringSessionService,
            ITutoringStudentService tutoringStudentService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            ITutoringFacultyCoordinatorService tutoringFacultyCoordinatorService,
            ITermService termService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager
        ) : base(termService, dataTablesService, userManager)
        {
            _configurationService = configurationService;
            _tutorService = tutorService;
            _careerService = careerService;
            _tutoringProblemService = tutoringProblemService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _supportOfficeService = supportOfficeService;
            _tutoringSessionService = tutoringSessionService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _tutoringFacultyCoordinatorService = tutoringFacultyCoordinatorService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
        }

        public async Task<IActionResult> Index()
        {
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));
            var greenPassPercentage = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Tutoring.GREEN_PASS_PERCENTAGE));
            var yellowPassPercentage = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Tutoring.YELLOW_PASS_PERCENTAGE));

            ViewBag.QuantitySession = quantitySession;
            ViewBag.GreenPassPercentage = greenPassPercentage;
            ViewBag.YellowPassPercentage = yellowPassPercentage;

            return View();
        }

        [HttpGet("por-escuela/datatable/get")]
        public async Task<IActionResult> GetCareerStatsDatatable(Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutorService.GetReportStatsByCareerDataTable(sentParameters, termId, search, User);

            return Ok(result);
        }

        [HttpGet("problemas/datatable/get")]
        public async Task<IActionResult> GetProblemStatsDatatable(Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringProblemService.GetReportStatsProblemsDataTable(sentParameters, termId, null, category, null, search);

            return Ok(result);
        }

        [HttpGet("oficina/datatable/get")]
        public async Task<IActionResult> GetOfficeStatsDatatable(Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supportOfficeService.GetReportStatsSupportOfficeDatatable(sentParameters, termId, null, null, null);

            return Ok(result);
        }

        [HttpGet("{termId}/pdf-career-stats")]
        public async Task<IActionResult> ExportPdfCareersStats(Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));
            var result = await _tutorService.GetReportStatsByCareerPDF(termId, User);

            var model = new ExportPdfCareersViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                QuantitySession = quantitySession,
                Result = result
            };

            model.TotalTutors = model.Result.Sum(x => x.Tutors);
            model.TotalDataTutors = model.Result.Sum(x => x.DataTutors);
            model.TotalTutoringStudents = model.Result.Sum(x => x.TutoringStudents);
            model.TotalDataTutoringStudents = model.Result.Sum(x => x.DataTutoringStudents);
            model.TotalSingleSessions = model.Result.Sum(x => x.SingleSessions);
            model.TotalGroupSessions1 = model.Result.Sum(x => x.GroupSessions1);
            model.TotalGroupSessions2 = model.Result.Sum(x => x.GroupSessions2);
            model.TotalGroupSessions3 = model.Result.Sum(x => x.GroupSessions3);
            model.TotalGroupSessions4 = model.Result.Sum(x => x.GroupSessions4);
            model.TotalGroupSessions5 = model.Result.Sum(x => x.GroupSessions5);
            model.TotalGroupSessions6 = model.Result.Sum(x => x.GroupSessions6);
            model.TotalGroupSessions7 = model.Result.Sum(x => x.GroupSessions7);

            model.TotalGroupSessions8 = model.Result.Sum(x => x.GroupSessions8);
            model.TotalGroupSessions9 = model.Result.Sum(x => x.GroupSessions9);
            model.TotalGroupSessions10 = model.Result.Sum(x => x.GroupSessions10);
            model.TotalGroupSessions11 = model.Result.Sum(x => x.GroupSessions11);
            model.TotalGroupSessions12 = model.Result.Sum(x => x.GroupSessions12);
            model.TotalGroupSessions13 = model.Result.Sum(x => x.GroupSessions13);

            model.TotalReferred = model.Result.Sum(x => x.Referred);
            model.TotalAttended = model.Result.Sum(x => x.Attended);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsCareer.cshtml", model);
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

        [HttpGet("{termId}/pdf-problem-stats")]
        public async Task<IActionResult> ExportPdfProblemStats(Guid termId, byte? category = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, null, category);

            var model = new ExportPdfProblemViewModel()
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

        [HttpGet("periodo/{termId}/escuela/{careerId}/pdf-tutor-stats")]
        public async Task<IActionResult> ExportPdfTutorStats(Guid careerId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var tutorData = await _tutorService.GetReportStatsByTutorsPDF(termId, careerId);
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var career = await _careerService.Get(careerId);
            var term = await _termService.Get(termId);
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));


            var model = new ExportPdfTutorsViewModel()
            {
                CareerName = career.Name,
                TermName = term.Name,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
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

        [HttpGet("periodo/{termId}/escuela/{careerId}/pdf-problem-school-stats")]
        public async Task<IActionResult> ExportPdfProblemSchoolStats(Guid careerId, Guid termId, byte? category = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, careerId, category, null);

            var model = new ExportPdfProblemViewModel()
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

        #region Charts

        [HttpGet("tutores-y-tutorados-por-carrera/get")]
        public async Task<IActionResult> GetTutorsAndTutoringStudentsByCareer()
        {
            var result = await _careerService.GetCareerWithCountTutorAndTutorStudents();
            return Ok(result);
        }

        [HttpGet("sesiones-por-carrera/get")]
        public async Task<IActionResult> GetTutoringSessionsByCareer(Guid? termId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var careers = await _careerService.GetAll();
            var tutoringSessionService = await _tutoringSessionService.GetAllWithInclude();
            var result = await Task.WhenAll(careers.Select(async x => new
            {
                name = x.Code,
                longName = x.Name,
                single = tutoringSessionService.Where(i => i.TermId == termId && i.Tutor.CareerId == x.Id && i.TutoringSessionStudents.Count() == 1 && (i.EndTime < DateTime.UtcNow && i.IsDictated == true)).Count(),
                multiple = tutoringSessionService.Where(i => i.TermId == termId && i.Tutor.CareerId == x.Id && i.TutoringSessionStudents.Count() > 1 && (i.EndTime < DateTime.UtcNow && i.IsDictated == true)).Count()
            }));
            return Ok(result);
        }

        [HttpGet("sesiones-individiales-tutorados-por-carrera/get")]
        public async Task<IActionResult> GetIndividualTutoringSessionsAndTutoringStudentsByCareer(Guid? termId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var careers = await _careerService.GetAll();
            var tutoringSessions = await _tutoringSessionService.GetAllWithInclude();
            var tutoringStudents = await _tutoringStudentService.GetAllWithInclude();
            var result = await Task.WhenAll(careers.Select(async x => new
            {
                name = x.Code,
                longName = x.Name,
                individualTutoringSessions = tutoringSessions.Where(i => i.TermId == termId && i.Tutor.CareerId == x.Id).Count(),
                tutoringStudents = tutoringStudents.Where(i => i.Student.CareerId == x.Id).Count()
            }));
            return Ok(result);
        }

        [HttpGet("tutores-y-tutorados/get")]
        public async Task<IActionResult> GetTutorsAndTutoringStudents(Guid? careerId = null)
        {
            var result = new
            {
                tutors = await _tutorService.CountByCareerId(careerId),
                tutoringStudents = await _tutoringStudentService.CountByCareerIdAndTutorId(careerId)
            };
            return Ok(result);
        }

        [HttpGet("sesiones/get")]
        public async Task<IActionResult> GetTutoringSessions(Guid? careerId = null, Guid? termId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var result = new
            {
                single = await _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(null, termId, careerId, null, false, true),
                multiple = await _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(null, termId, careerId, null, true, true)
            };
            return Ok(result);
        }

        [HttpGet("problemas-por-categoria/get")]
        public async Task<IActionResult> GetProblemsByCategory(Guid? careerId = null)
        {

            var tutoringSessionProblem = await _tutoringSessionProblemService.GetAllWithInclude();
            var result = await Task.WhenAll(ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES.Select(async x => new
            {
                name = x.Value,
                count = tutoringSessionProblem.Where(i => i.TutoringProblem.Category == x.Key).Count(),
            }));
            return Ok(result);
        }

        #endregion

        [HttpGet("periodo/{termId}/oficina/{supportOfficeId}/tutorados")]
        public async Task<IActionResult> SupportOfficeStats(Guid termId, Guid supportOfficeId, Guid? careerId = null, string tutorId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var term = await _termService.Get(termId);
            var supportOffice = await _supportOfficeService.Get(supportOfficeId);
            var tutor = !string.IsNullOrEmpty(tutorId) ? await _tutorService.GetWithData(tutorId) : null;
            var career = careerId.HasValue ? await _careerService.Get(careerId.Value) : null;
            var model = new TutoringStatsSupportOfficeViewModel
            {
                Id = supportOfficeId,
                Name = supportOffice?.Name,
                CareerName = career?.Name,
                TermName = term.Name,
                TutorName = tutor?.User?.FullName,
                CareerId = careerId,
                TutorId = tutorId
            };
            return View(model);
        }

        [HttpGet("periodo/{termId}/oficina/{supportOfficeId}/tutorados/get")]
        public async Task<IActionResult> GetTutoringStudentsByOfficeDatatable(Guid termId, Guid supportOfficeId, Guid? careerId = null, string tutorId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, null, supportOfficeId, careerId, termId, tutorId, true);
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


        [HttpGet("periodo/{termId}/escuela/{careerId}")]
        public async Task<IActionResult> SchoolStats(Guid careerId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var user = await _userManager.GetUserAsync(User);
            //Si esta en el rol de coordinador de facultad, validad que la escuela que estoy viendo pertenezca a alguna de las facultades asignadas
            if (User.IsInRole(ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR))
            {
                var careersId = await _tutoringFacultyCoordinatorService.GetCareersFromFacultyCoordinator(user.Id);

                if (!careersId.Any(x => x == careerId)) return RedirectToAction("Index");
            }

            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));

            var career = await _careerService.Get(careerId);
            var term = await _termService.Get(termId);
            var model = new TutoringStatsSchoolViewModel
            {
                Id = career.Id,
                Name = career.Name,
                TermName = term.Name,
                TermId = term.Id
            };
            ViewBag.QuantitySession = quantitySession;
            return View(model);
        }



        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/datatable/get")]
        public async Task<IActionResult> GetCareerTutorStatsDatatable(Guid careerId, Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutorService.GetReportStatsByTutorsDataTable(sentParameters, termId, careerId, search, User);

            return Ok(result);
        }

        [HttpGet("periodo/{termId}/escuela/{careerId}/problemas/datatable/get")]
        public async Task<IActionResult> GetCareerProblemStatsDatatable(Guid careerId, Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringProblemService.GetReportStatsProblemsDataTable(sentParameters, termId, careerId, category, null, search);

            return Ok(result);
        }

        [HttpGet("periodo/{termId}/escuela/{careerId}/oficina/datatable/get")]
        public async Task<IActionResult> GetCareerSchoolOfficeStatsDatatable(Guid careerId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supportOfficeService.GetReportStatsSupportOfficeDatatable(sentParameters, termId, careerId, null, null);

            return Ok(result);
        }

        #region Estadisticas del Tutor

        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}")]
        public async Task<IActionResult> TutorStats(Guid termId, Guid careerId, string tutorId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var tutor = await _tutorService.GetWithData(tutorId);
            if (tutor.CareerId != careerId) return RedirectToAction("Index");

            var user = await _userManager.GetUserAsync(User);
            //Si esta en el rol de coordinador de facultad, validad que la escuela que estoy viendo pertenezca a alguna de las facultades asignadas
            if (User.IsInRole(ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR))
            {
                var careersId = await _tutoringFacultyCoordinatorService.GetCareersFromFacultyCoordinator(user.Id);

                if (!careersId.Any(x => x == careerId)) return RedirectToAction("Index");
            }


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

        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/tutorados/datatable/get")]
        public async Task<IActionResult> GetTutorTutoringStudentStatsDatatable(Guid careerId, string tutorId, Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringStudentService.GetReportStatsForTutorDataTable(sentParameters, termId, careerId, tutorId, search);

            return Ok(result);
        }

        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/problemas/datatable/get")]
        public async Task<IActionResult> GetTutorProblemsStatsDatatable(Guid careerId, string tutorId, Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringProblemService.GetReportStatsProblemsDataTable(sentParameters, termId, careerId, category, tutorId, search);
            return Ok(result);
        }

        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/oficina/datatable/get")]
        public async Task<IActionResult> GetTutorOfficeStatsDatatable(Guid termId, Guid careerId, string tutorId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supportOfficeService.GetReportStatsSupportOfficeDatatable(sentParameters, termId, careerId, tutorId, null);

            return Ok(result);
        }


        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/referidos/datatable/get")]
        public async Task<IActionResult> GetTutorReferredStatsDatatable(Guid careerId, string tutorId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetReportStatsTutoringSessionStudentDatatable(sentParameters, termId, careerId, tutorId, null);

            return Ok(result);
        }

        [HttpGet("sesion-tutoria/problemas/datatable/get")]
        public async Task<IActionResult> GetTutoringStudentSessionProblemsDatatable(Guid tutoringSessionId)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionProblemService.GetTutoringStudentSessionProblemsDatatable(sentParameters, tutoringSessionId);
            return Ok(result);
        }

        [HttpGet("tutorado-referido/{tutoringSessionStudentId}/get")]
        public async Task<IActionResult> GetTutoringSessionDetailInformation(Guid tutoringSessionStudentId)
        {
            var result = await _tutoringSessionStudentService.GetTutoringSessionData(tutoringSessionStudentId);
            return Ok(result);
        }

        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/pdf-problem-tutor-stats")]
        public async Task<IActionResult> ExportPdfProblemTutorStats(Guid careerId, string tutorId, Guid termId, byte? category = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, careerId, category, tutorId);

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

        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/pdf-student-tutor-stats")]
        public async Task<IActionResult> ExportPdfStudentTutorStats(Guid careerId, string tutorId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var career = await _careerService.Get(careerId);
            var term = await _termService.Get(termId);

            var result = await _tutoringStudentService.GetReportStatsForTutorPDF(termId, careerId, tutorId);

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
