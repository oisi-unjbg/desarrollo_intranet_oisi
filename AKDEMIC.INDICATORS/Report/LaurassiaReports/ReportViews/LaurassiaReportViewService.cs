using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportViews
{
    public class LaurassiaReportViewService : CommonReportsService, ILaurassiaReportViewService
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public LaurassiaReportViewService(AkdemicContext context, IDataTablesService dataTablesService)
        {
            _context = context;
            _dataTablesService = dataTablesService;

            SystemUrl = InformationSystems.AulaVirtual.URL;
            SystemName = InformationSystems.AulaVirtual.NAME;
        }

        IActionResult ILaurassiaReportViewService.GetQuantityOfAllActivitiesAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.AulaVirtual.CANTIDAD_TOTAL_DE_ACTIVIDADES;

            var model = new QuantityOfAllActivitiesViewModel();

            return View("Report/Laurassia/ReportViews/CantidadTotalDeActividades", model);
        }

        async Task<IActionResult> ILaurassiaReportViewService.GetQuantityOfAllActivitiesByCareerIdAndCourseIdAsData(Guid? careerId, Guid? courseId, Guid? termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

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

            var result = query.Select(x => new
            {
                CareerName = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Name,
                CourseName = $"{x.CourseTerm.Course.Code} - {x.CourseTerm.Course.Name}",
                SectionCode = x.Code,
                TermYear = x.CourseTerm.Term.Year,
                TermNumber = x.CourseTerm.Term.Number,
                TermName = x.CourseTerm.Term.Name,
                TeachersName = string.Join("; ", x.TeacherSections.Select(y => y.Teacher.User.FullName).Distinct().ToList()),
                QuantityOfForums = _context.VForums.Where(y => y.Content.SectionId == x.Id).Count(),
                QuantityOfExams = _context.VExams.Where(y => y.Content.SectionId == x.Id).Count(),
                QuantityOfUnits = _context.CourseUnits.Where(y => y.CourseSyllabus.CourseId == x.CourseTerm.CourseId && y.CourseSyllabus.TermId == x.CourseTerm.TermId).Count(),
                QuantityOfHomeworks = _context.Homeworks.Where(y => y.Content.SectionId == x.Id).Count(),
                QuantityOfReadings = _context.Readings.Where(y => y.Content.SectionId == x.Id).Count()
            })
            .OrderByDescending(x => x.TermYear)
            .ThenByDescending(x => x.TermYear)
            .AsQueryable();


            return Ok(await result.ToDataTables(sentParameters));
        }
    }
}
