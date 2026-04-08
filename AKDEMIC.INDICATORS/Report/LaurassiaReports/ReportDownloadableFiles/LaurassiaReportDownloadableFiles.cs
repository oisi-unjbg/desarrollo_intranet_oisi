using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportDownloadableFiles
{
    public class LaurassiaReportDownloadableFiles : CommonReportsService, ILaurassiaReportDownloadableFiles
    {
        private readonly AkdemicContext _context;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;

        public LaurassiaReportDownloadableFiles(AkdemicContext context, IConverter dinkConverter, IViewRenderService viewRenderService)
        {
            _context = context;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
        }

        async Task<IActionResult> ILaurassiaReportDownloadableFiles.DownloadQuantityOfAllActivitiesByCareerIdAndCourseIdReportAsPdf(Guid? careerId, Guid? courseId , Guid? termId)
        {
            var query = _context.Sections.AsQueryable();

            if (careerId.HasValue && careerId.Value != Guid.Empty)
            {
                query = query.Where(x => x.CourseTerm.Course.CareerId == careerId.Value);
            }

            if (courseId.HasValue && courseId.Value != Guid.Empty)
            {
                query = query.Where(x => x.CourseTerm.CourseId == courseId.Value);
            }

            if (termId.HasValue && termId.Value != Guid.Empty)
            {
                query = query.Where(x => x.CourseTerm.TermId == termId.Value);
            }

            var result = await query.Select(x => new QuantityOfAllActivitiesByCareerIdAndCourseId
            {
                CareerName = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Name,
                CourseName = $"{x.CourseTerm.Course.Code} {x.CourseTerm.Course.Name}",
                SectionCode = x.Code,
                TeachersName = string.Join("; ", x.TeacherSections.Select(y => y.Teacher.User.FullName).Distinct().ToList()),
                QuantityOfForums = _context.VForums.Where(y => y.Content.SectionId == x.Id).Count(),
                QuantityOfExams = _context.VExams.Where(y => y.Content.SectionId == x.Id).Count(),
                QuantityOfUnits = _context.CourseUnits.Where(y => y.CourseSyllabus.CourseId == x.CourseTerm.CourseId && y.CourseSyllabus.TermId == x.CourseTerm.TermId).Count(),
                QuantityOfHomeworks = _context.Homeworks.Where(y => y.Content.SectionId == x.Id).Count(),
                QuantityOfReadings = _context.Readings.Where(y => y.Content.SectionId == x.Id).Count()
            }).ToListAsync();

            var renderedView = await _viewRenderService.RenderToStringAsync("/Views/InformationSystem/Report/Laurassia/ReportDownloadableFilesTemplates/QuantityOfAllActivitiesByCareerIdAndCourseId.cshtml", result);
            var dinkConfiguration = GetDinkCommonPortraitConfiguration(renderedView, DinkToPdf.Orientation.Landscape);

            var fileByte = _dinkConverter.Convert(dinkConfiguration);

            return File(fileByte, "application/pdf", "Reporte de total de actividades.pdf");
        }
    }
}
