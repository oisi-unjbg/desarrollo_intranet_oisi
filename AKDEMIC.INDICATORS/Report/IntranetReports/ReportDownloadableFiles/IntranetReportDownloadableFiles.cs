using AKDEMIC.CORE.Services;
using AKDEMIC.INDICATORS.Report.IntranetReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.IntranetReports.ReportDownloadableFiles
{
    public sealed class IntranetReportDownloadableFiles : CommonReportsService, IIntranetReportDownloadableFiles
    {
        private readonly AkdemicContext _context;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;

        public IntranetReportDownloadableFiles(AkdemicContext context, IConverter dinkConverter, IViewRenderService viewRenderService)
        {
            _context = context;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
        }

        async Task<IActionResult> IIntranetReportDownloadableFiles.DownloadQuantityOfAllPassingStudentsByAllTermsReportAsPdf()
        {
            var terms = await _context.Terms
                .Select(
                    x => new QuantityOfAllPassingStudentsByAllTerms
                    {
                        TermName = x.Name,
                        ApprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == x.Id && y.WeightedAverageGrade >= x.MinGrade),
                        DisapprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == x.Id && y.WeightedAverageGrade < x.MinGrade)
                    }
                )
                .OrderByDescending(x => x.TermName).ToListAsync();

            var renderedView = await _viewRenderService.RenderToStringAsync("/Views/InformationSystem/Report/Intranet/ReportDownloadableFilesTemplates/QuantityOfAllPassingStudentsByAllTerms.cshtml", terms);
            var dinkConfiguration = GetDinkCommonPortraitConfiguration(renderedView);

            var fileByte = _dinkConverter.Convert(dinkConfiguration);

            return File(fileByte, "application/pdf", "Reporte de alumnos aprobados y desaprobados (Todos los periodos).pdf");
        }

        async Task<IActionResult> IIntranetReportDownloadableFiles.DownloadQuantityOfAllPassingStudentsByTermIdAndFacultyIdReportAsPdf(Guid termId, Guid facultyId)
        {
            var term = await _context.Terms.Where(x => x.Id == termId).Select(x => new { x.Id, x.Name, x.MinGrade }).FirstOrDefaultAsync();
            var faculty = await _context.Faculties.Where(x => x.Id == facultyId).Select(x => new { x.Id, x.Name }).FirstOrDefaultAsync();

            var careers = await _context.Careers
                .Where(x => x.FacultyId == faculty.Id)
                .Select(
                    x => new QuantityOfAllPassingStudentsByTermIdAndFacultyId
                    {
                        TermName = term.Name,
                        FacultyName = faculty.Name,
                        CareerName = x.Name,
                        ApprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == term.Id && y.WeightedAverageGrade >= term.MinGrade && y.Student.CareerId == x.Id),
                        DisapprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == term.Id && y.WeightedAverageGrade < term.MinGrade && y.Student.CareerId == x.Id)
                    }
                ).OrderBy(x => x.CareerName).ToListAsync();

            var renderedView = await _viewRenderService.RenderToStringAsync("/Views/InformationSystem/Report/Intranet/ReportDownloadableFilesTemplates/QuantityOfAllPassingStudentsByTermIdAndFacultyId.cshtml", careers);
            var dinkConfiguration = GetDinkCommonPortraitConfiguration(renderedView);

            var fileByte = _dinkConverter.Convert(dinkConfiguration);

            return File(fileByte, "application/pdf", $"Reporte de alumnos aprobados y desaprobados ({term.Name} / {faculty.Name}).pdf");
        }

        async Task<IActionResult> IIntranetReportDownloadableFiles.DownloadQuantityOfAllPassingStudentsByTermIdReportAsPdf(Guid termId)
        {
            var term = await _context.Terms.Where(x => x.Id == termId).Select(x => new { x.Id, x.Name, x.MinGrade }).FirstOrDefaultAsync();

            var faculties = await _context.Faculties
                .Select(
                    x => new QuantityOfAllPassingStudentsByTermId
                    {
                        TermName = term.Name,
                        FacultyName = x.Name,
                        ApprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == term.Id && y.WeightedAverageGrade >= term.MinGrade && y.Student.Career.FacultyId == x.Id),
                        DisapprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == term.Id && y.WeightedAverageGrade < term.MinGrade && y.Student.Career.FacultyId == x.Id)
                    }
                ).OrderBy(x => x.FacultyName).ToListAsync();

            var renderedView = await _viewRenderService.RenderToStringAsync("/Views/InformationSystem/Report/Intranet/ReportDownloadableFilesTemplates/QuantityOfAllPassingStudentsByTermId.cshtml", faculties);
            var dinkConfiguration = GetDinkCommonPortraitConfiguration(renderedView);

            var fileByte = _dinkConverter.Convert(dinkConfiguration);

            return File(fileByte, "application/pdf", $"Reporte de alumnos aprobados y desaprobados ({term.Name}).pdf");
        }
    }
}