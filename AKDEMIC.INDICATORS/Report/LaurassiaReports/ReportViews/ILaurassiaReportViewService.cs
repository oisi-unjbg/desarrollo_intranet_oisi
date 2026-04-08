using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportViews
{
    public interface ILaurassiaReportViewService
    {
        IActionResult GetQuantityOfAllActivitiesAsView();
        Task<IActionResult> GetQuantityOfAllActivitiesByCareerIdAndCourseIdAsData(Guid? careerId, Guid? courseId , Guid? termId);
    }
}
