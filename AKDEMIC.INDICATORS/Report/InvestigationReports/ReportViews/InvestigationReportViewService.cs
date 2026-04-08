using AKDEMIC.CORE.Helpers;
using AKDEMIC.INDICATORS.Report.InvestigationReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.InvestigationReports.ReportViews
{
    public class InvestigationReportViewService : CommonReportsService, IInvestigationReportViewService
    {
        private readonly AkdemicContext _context;

        public InvestigationReportViewService(AkdemicContext context)
        {
            _context = context;

            SystemUrl = InformationSystems.Investigation.URL;
            SystemName = InformationSystems.Investigation.NAME;
        }

        public IActionResult GetOnGoingInvestigationsAsView()
        {
            ReportUrl = InformationSystems.Investigation.CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION;

            var model = new OnGoingInvestigations();


            return View("Report/Investigation/ReportViews/CantidadTotalDeInvestigacionesEnEjecucion", model);
        }

        public async Task<IActionResult> GetOnGoingInvestigationsAsData(int investigationType, Guid? academicProgramId = null)
        {
            var query = _context.InvestigationProjects.AsQueryable();

            if (academicProgramId != null)
                query = query.Where(x => x.AcademicProgramId == academicProgramId);

            if (investigationType == 0) //Ambos
            {
                query = query.Where(x => x.IsFormative && x.Sabatical);
            }
            else if (investigationType == 1) //Sabatico
            {
                query = query.Where(x => x.Sabatical);
            }
            else if (investigationType == 2) //Formativo
            {
                query = query.Where(x => x.IsFormative);
            }

            var chartData = await _context.Faculties
                .Select(
                    x => new
                    {
                        x.Name,
                        y = query.Count(y => y.Career.FacultyId == x.Id && y.Status == 2)
                    }
                )
                .ToListAsync();

            return Ok(chartData);
        }

        //public IActionResult GetRegisteredResearchersAsView()
        //{
        //    ReportUrl = InformationSystems.Investigation.CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS_AL_MOMENTO;

        //    var model = new RegisteredResearchers();

        //    return View("Report/Investigation/ReportViews/CantidadTotalDeInvestigadoresRegistrados", model);
        //}

        //public async Task<IActionResult> GetRegisteredResearchersAsData(string startSearchDate = null, string endSearchDate = null)
        //{
        //    var query = _context.InvestigationProjectMembers.AsQueryable();

        //    if (!string.IsNullOrEmpty(startSearchDate))
        //    {
        //        var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
        //        query = query.Where(x => x.Project.StartDate >= startDate);
        //    }

        //    if (!string.IsNullOrEmpty(endSearchDate))
        //    {
        //        var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
        //        query = query.Where(x => x.Project.StartDate <= endDate);
        //    }

        //    var chartData = await _context.Faculties
        //        .Select(x => new
        //        {
        //            x.Name,
        //            y = query.Where(y => y.Project.Career.FacultyId == x.Id).Select(y => y.MemberId).Distinct().Count()
        //        })
        //        .ToListAsync();

        //    return Ok(chartData);
        //}
    }
}
