using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.SectionClassScheduleViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/horario-secciones")]
    public class SectionClassScheduleController : BaseController
    {
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly AkdemicContext _context;
        private readonly IConverter _converter;
        private readonly IClassScheduleService _classScheduleService;

        public SectionClassScheduleController(
            IViewRenderService viewRenderService,
            IWebHostEnvironment webHostEnvironment,
            AkdemicContext context,
            IConverter converter,
            IClassScheduleService classScheduleService
            )
        {
            _viewRenderService = viewRenderService;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
            _converter = converter;
            _classScheduleService = classScheduleService;
        }

        public IActionResult Index() => View();

        [HttpGet("get-horario/{sectionId}")]
        public async Task<IActionResult> GetSchedule(Guid sectionId)
        {
            var result = await _classScheduleService.GetClassScheduleTemplateBySectionId(sectionId);
            return Ok(result);
        }

        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> ReportPDF(Guid sectionId)
        {
            var section = await _context.Sections.Where(x => x.Id == sectionId)
                .Select(x => new
                {
                    Term = x.CourseTerm.Term.Name,
                    Career = x.CourseTerm.Course.AcademicYearCourses.Select(y=>y.Curriculum.Career.Name).FirstOrDefault(),
                    Curriculum = x.CourseTerm.Course.AcademicYearCourses.Select(y => y.Curriculum.Code).FirstOrDefault(),
                    CourseCode = x.CourseTerm.Course.Code,
                    CourseName = x.CourseTerm.Course.Name,
                    x.Code,
                    Schedules = x.ClassSchedules.Select(y => new
                    {
                        y.StartTime,
                        y.EndTime,
                        y.WeekDay,
                        Classroom = y.Classroom.Code
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            var model = new ReportPDFViewModel
            {
                Image = Path.Combine(_webHostEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Career = section.Career,
                Course = $"{section.CourseCode}-{section.CourseName}",
                Curriculum = section.Curriculum,
                Section = section.Code,
                Term = section.Term,
                ClassSchedules = section.Schedules.Select(x=> new ClassScheduleViewModel
                {
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    WeekDay = x.WeekDay,
                    StartTimeLocal = x.StartTime.ToLocalTimeSpanUtc(),
                    EndTimeLocal = x.EndTime.ToLocalTimeSpanUtc(),
                    TimeText = $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()}",
                    Description = x.Classroom
                }).ToList()
            };

            model.ScheduleParameters = new List<(TimeSpan, TimeSpan, string)>();
            int start_time = 7;
            int end_time = 23;

            for (int i = start_time; i < end_time; i++)
            {
                model.ScheduleParameters.Add((new TimeSpan(0, i, 0, 0, 0), new TimeSpan(0, i + 1, 0, 0), $"{i:00}.00 - {i + 1:00}.00"));
            }

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Horarios de la Sección"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/SectionClassSchedule/SectionReportPDF.cshtml", model);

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

            var fileByte = _converter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }
    }
}
