using AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportViews
{
    public class InterestGroupReportViewService : CommonReportsService, IInterestGroupReportViewService
    {
        private readonly AkdemicContext _context;

        public InterestGroupReportViewService(AkdemicContext context)
        {
            _context = context;

            SystemUrl = InformationSystems.InterestGroup.URL;
            SystemName = InformationSystems.InterestGroup.NAME;
        }

        async Task<IActionResult> IInterestGroupReportViewService.GetSurveyReportAsView()
        {
            ReportUrl = InformationSystems.InterestGroup.CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS;
            var model = new SurveyReportViewModel();

            var careers = await _context.InterestGroups
                                    .Where(x => x.StartDate.Date <= DateTime.UtcNow.Date && x.EndDate.Date >= DateTime.UtcNow.Date)
                                    .Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.AcademicProgram.Name + " - " + x.Name, }).ToListAsync();

            model.CareerSelectList = new SelectList(careers, "Value", "Text");

            return View("Report/InterestGroup/ReportViews/EncuestasCreadasPorGruposDeInteres", model);
        }

        async Task<IActionResult> IInterestGroupReportViewService.GetSurveyReportAsData(Guid interestGroupId)
        {
            var interest = await _context.InterestGroupSurveys.Where(x => x.InterestGroupId == interestGroupId)
                                         .Select(x=> new {
                                             y = x.Survey.SurveyUsers.Count(),
                                             Name =x.Survey.Name
                                         }).ToListAsync();

            return Ok(interest);
        }

        public IActionResult GetVideoConferenceReportAsView()
        {
            ReportUrl = InformationSystems.InterestGroup.CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS;
            var model = new VideoConferenceViewModel();
            return View("Report/InterestGroup/ReportViews/VideoConferenciasPorEscuela", model);
        }

        public async Task<IActionResult> GetVideoConferenceReportAsData(Guid? careerId = null)
        {
            var query = _context.Conferences.AsQueryable();

            if (careerId != null)
                query = query.Where(x => x.InterestGroup.AcademicProgram.CareerId == careerId);

            var conferences = await query
                .Select(x => new
                {
                    x.Id,
                    x.InterestGroup.AcademicProgram.CareerId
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
                    x.Name,
                    Count = conferences.Where(y => y.CareerId == x.Id).Count()
                }).ToList();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }
    }
}