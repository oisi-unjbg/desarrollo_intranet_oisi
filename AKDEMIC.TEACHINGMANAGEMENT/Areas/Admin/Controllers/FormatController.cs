using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.FormatViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/format")]
    public class FormatController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly ITeacherService _teacherService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly IFacultyService _facultyService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public FormatController(IConverter dinkConverter, IWebHostEnvironment environment, IViewRenderService viewRenderService, UserManager<ApplicationUser> userManager, ITermService termService, ITeacherService teacherService, ITeacherSectionService teacherSectionService, ITeacherScheduleService teacherScheduleService, IWorkerLaborInformationService workerLaborInformationService, IAcademicDepartmentService academicDepartmentService, IFacultyService facultyService) : base(userManager, termService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _teacherService = teacherService;
            _teacherSectionService = teacherSectionService;
            _teacherScheduleService = teacherScheduleService;
            _workerLaborInformationService = workerLaborInformationService;
            _academicDepartmentService = academicDepartmentService;
            _facultyService = facultyService;
            _hostingEnvironment = environment;
        }

        /// <summary>
        /// Vista principal de los formatos
        /// </summary>
        /// <returns>Retorna la vista principal</returns>
        public async Task<IActionResult> Index()
        {
            var enabled = await _termService.IsActiveTermInTime();
            if (!enabled)
                return View("Error", "No se encuentra en periodo de clases activo.");
            return View();
        }

        /// <summary>
        /// Obtiene el listados de docentes para ser usado en tablas
        /// </summary>
        /// <returns>Retorna un Ok con los datos de los docentes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTeachers()
            => Ok(await _teacherService.GetAllAsModelC());

        [Route("labors/{teacherId}")]
        public async Task<IActionResult> Labors(string teacherId)
        {
            var model = new LaborViewModel();
            var term = await GetActiveTerm();
            //var courseSyllabus = await _course
            //var courseSyllabus = await _context.CourseSyllabus.Where(x => x.TermId == term.Id).ToListAsync();

            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Year = term.Year;
            model.Cycle = term.Number;
            var workerLaborInformation = await _workerLaborInformationService.GetByUserId(teacherId);
            if(workerLaborInformation != null)
            {
                if (workerLaborInformation.AcademicDepartmentId.HasValue)
                {
                    workerLaborInformation.AcademicDepartment = await _academicDepartmentService.Get(workerLaborInformation.AcademicDepartmentId.Value);
                    workerLaborInformation.AcademicDepartment.Faculty = await _facultyService.Get(workerLaborInformation.AcademicDepartment.FacultyId);
                }
            }
            
            model.AcademicDepartment = workerLaborInformation == null ? "-" : workerLaborInformation.AcademicDepartment.Name;
            model.Faculty = workerLaborInformation == null ? "-" : workerLaborInformation.AcademicDepartment.Faculty.Name;
            model.Date = DateTime.UtcNow.ToLocalDateFormat();
            model.List = new List<LaborRow>();
            //model.List = (List<LaborRow>)await _teacherScheduleService.GetAllAsModelD(teacherId);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Carga Académica"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Format/Labors.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        [Route("labors2/{teacherId}")]
        public async Task<IActionResult> Labors2(string teacherId)
        {
            var model = new Labor2ViewModel();
            var term = await GetActiveTerm();

            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Year = term.Year;
            model.Cycle = term.Number;
            var workerLaborInformation = await _workerLaborInformationService.GetByUserId(teacherId);
            if(workerLaborInformation != null)
            {
                if (workerLaborInformation.AcademicDepartmentId.HasValue)
                {
                    workerLaborInformation.AcademicDepartment = await _academicDepartmentService.Get(workerLaborInformation.AcademicDepartmentId.Value);
                    workerLaborInformation.AcademicDepartment.Faculty = await _facultyService.Get(workerLaborInformation.AcademicDepartment.FacultyId);
                }
            }
            

            model.AcademicDepartment = workerLaborInformation == null ? "-" : workerLaborInformation.AcademicDepartment.Name;
            model.Faculty = workerLaborInformation == null ? "-" : workerLaborInformation.AcademicDepartment.Faculty.Name;
            model.Date = DateTime.UtcNow.ToShortDateString();
            model.List = new List<Labor2Row>();

            //model.List = (List<Labor2Row>)await _teacherScheduleService.GetAllAsModelC(term.Id, teacherId);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Carga Académica"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Format/Labors2.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //return View(model);
            return File(fileByte, "application/pdf");
        }

        [Route("1A/{teacherId}/{termId?}")]
        public async Task<IActionResult> Format1A(string teacherId, Guid? termId)
        {
            var model = new Format1AViewModel();
            var term = new Term();

            int day = (((int)DateTime.Now.DayOfWeek) - 1);

            if (!termId.HasValue)
                term = await GetActiveTerm();
            else
                term = await _termService.Get(termId.Value);

            var teacher = await _teacherService.GetAsTemplateAById(teacherId);

            if (term == null || teacher == null) return RedirectToAction(nameof(HomeController.Index), "Home");


            model.Teacher = teacher.FullName;
            model.Term = term.Name;
            model.WeekDay = day;

            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + GeneralHelpers.GetTheme() + "/logo-report.png");
            model.List = new List<Format1ARowViewModel>();

            //model.List = (List<Format1ARowViewModel>)await _teacherScheduleService.GetAllAsModelB(teacherId);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 8, Right = 8 },
                DocumentTitle = $"Carga Académica Formato 1-A - { teacher.FullName.Normalize()}"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Format/Format1A.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        [Route("1B/{teacherId}/{termId?}")]
        public async Task<IActionResult> Format1B(string teacherId, Guid? termId)
        {
            var model = new Format1BViewModel();

            var term = new Term();

            int day = (((int)DateTime.Now.DayOfWeek) - 1);

            if (!termId.HasValue)
                term = await GetActiveTerm();
            else
                term = await _termService.Get(termId.Value);
            var teacher = await _teacherService.GetAsTemplateAById(teacherId);
            if (term == null || teacher == null) return RedirectToAction(nameof(HomeController.Index), "Home");

            model.Teacher = teacher.FullName;
            model.Dedication = teacher.Dedication; ;
            model.Condition = ConstantHelpers.USER_LABOR_INFORMATION.TEACHER_CONDITIONS.PUBLIC_VALUES[teacher.LaborCondition];
            model.Career = teacher.Career;
            model.Term = term.Name;
            model.WeekDay = day;

            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var rowsList = await _teacherSectionService.GetAllAsModelDByTermIdAndTeacherId(term.Id, teacherId);
            model.List = new List<Format1BRowViewModel>();

            //model.List = (List<Format1BRowViewModel>)await _teacherSectionService.GetAllAsModelDByTermIdAndTeacherId(term.Id, teacherId);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Carga Académica Formato 1-B - { teacher.FullName.Normalize()}"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Format/Format1B.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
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
