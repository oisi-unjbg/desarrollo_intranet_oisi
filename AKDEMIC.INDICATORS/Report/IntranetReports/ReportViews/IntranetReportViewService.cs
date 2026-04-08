using AKDEMIC.CORE.Services;
using AKDEMIC.INDICATORS.Report.IntranetReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.IntranetReports.ReportViews
{
    public class IntranetReportViewService : CommonReportsService, IIntranetReportViewService
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public IntranetReportViewService(AkdemicContext context, IDataTablesService dataTablesService)
        {
            _context = context;
            _dataTablesService = dataTablesService;

            SystemUrl = InformationSystems.Intranet.URL;
            SystemName = InformationSystems.Intranet.NAME;
        }

        public async Task<IActionResult> GetSurveyTeacherSatisfactionAsData(Guid? careerId = null)
        {
            var query = _context.TeacherSurveys.AsQueryable();

            if (careerId != null)
                query = query.Where(x => x.SurveyUser.Survey.CareerId == careerId);

            var teacherSurvey = await query
                    .GroupBy(x => new { x.SurveyUser.Survey.CareerId })
                    .Select(x => new
                    {
                       x.Key.CareerId,
                       Count = x.Count()
                    }).ToListAsync();

            var careers = await _context.Careers
                .Select(x => new
                {
                    x.Id,
                    x.Name
                }).ToListAsync();

            var data = careers
                .Select(x => new
                {
                    Name = x.Name,
                    Count = teacherSurvey.Where(y => y.CareerId == x.Id).Select(y => y.Count).FirstOrDefault()
                }).ToList();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }

        public IActionResult GetSurveyTeacherSatisfactionAsView()
        {
            // Url del reporte
            ReportUrl = InformationSystems.Intranet.CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_ESCUELA;

            // Modelo del reporte
            var model = new QuantityOfAllPassingStudentsViewModel();

            return View("Report/Intranet/ReportViews/CantidadTotalDeEncuestaProfesor", model);
        }

        async Task<IActionResult> IIntranetReportViewService.GetQuantityOfAllPassingStudentsAsView()
        {
            // Url del reporte
            ReportUrl = InformationSystems.Intranet.CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS;

            // Select de "Periodo Académico"
            var terms = await _context.Terms.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).OrderByDescending(x => x.Text).ToListAsync();
            terms.Insert(0, new SelectListItem { Value = $"{Guid.Empty}", Text = "Todos" });

            // Select de "Facultades"
            var faculties = await _context.Faculties.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).OrderBy(x => x.Text).ToListAsync();
            faculties.Insert(0, new SelectListItem { Value = $"{Guid.Empty}", Text = "Todos" });

            // Modelo del reporte
            var model = new QuantityOfAllPassingStudentsViewModel
            {
                TermsSelectList = new SelectList(terms, "Value", "Text"),
                FacultioesSelectList = new SelectList(faculties, "Value", "Text"),
            };

            return View("Report/Intranet/ReportViews/CantidadTotalDeAlumnosAprobados", model);
        }

        async Task<IActionResult> IIntranetReportViewService.GetQuantityOfAllPassingStudentsByAllTermsAsData()
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var terms = _context.Terms
                .Select(
                    x => new QuantityOfAllPassingStudentsByAllTerms
                    {
                        TermName = x.Name,
                        ApprovedStudents =  x.AcademicSummaries.Count(y => y.TermId == x.Id && y.WeightedAverageGrade >= x.MinGrade),
                        DisapprovedStudents = x.AcademicSummaries.Count(y => y.TermId == x.Id && y.WeightedAverageGrade < x.MinGrade)
                    }
                )
                .OrderByDescending(x => x.TermName);

            return Ok(await terms.ToDataTables(sentParameters));
        }

        async Task<IActionResult> IIntranetReportViewService.GetQuantityOfAllPassingStudentsByTermIdAndFacultyIdAsData(Guid termId, Guid facultyId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var term = await _context.Terms.Where(x => x.Id == termId).Select(x => new { x.Id, x.Name, x.MinGrade }).FirstOrDefaultAsync();
            var faculty = await _context.Faculties.Where(x => x.Id == facultyId).Select(x => new { x.Id, x.Name }).FirstOrDefaultAsync();

            var careers = _context.Careers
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
                ).OrderBy(x => x.CareerName);

            return Ok(await careers.ToDataTables(sentParameters));
        }

        async Task<IActionResult> IIntranetReportViewService.GetQuantityOfAllPassingStudentsByTermIdAsData(Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var term = await _context.Terms.Where(x => x.Id == termId).Select(x => new { x.Id, x.Name, x.MinGrade }).FirstOrDefaultAsync();

            var faculties = _context.Faculties
                .Select(
                    x => new QuantityOfAllPassingStudentsByTermId
                    {
                        TermName = term.Name,
                        FacultyName = x.Name,
                        ApprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == term.Id && y.WeightedAverageGrade >= term.MinGrade && y.Student.Career.FacultyId == x.Id),
                        DisapprovedStudents = _context.AcademicSummaries.Count(y => y.TermId == term.Id && y.WeightedAverageGrade < term.MinGrade && y.Student.Career.FacultyId == x.Id)
                    }
                ).OrderBy(x => x.FacultyName);

            return Ok(await faculties.ToDataTables(sentParameters));
        }
    }
}