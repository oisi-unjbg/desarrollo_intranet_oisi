using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportViews
{
    public interface IInterestGroupReportViewService
    {
        Task<IActionResult> GetSurveyReportAsView();
        Task<IActionResult> GetSurveyReportAsData(Guid interestGroupId);

        IActionResult GetVideoConferenceReportAsView();
        Task<IActionResult> GetVideoConferenceReportAsData(Guid? careerId = null);
    }
}