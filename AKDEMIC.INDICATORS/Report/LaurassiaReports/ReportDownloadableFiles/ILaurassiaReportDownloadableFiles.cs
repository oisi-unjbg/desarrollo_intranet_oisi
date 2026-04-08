using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportDownloadableFiles
{
    public interface ILaurassiaReportDownloadableFiles
    {
        Task<IActionResult> DownloadQuantityOfAllActivitiesByCareerIdAndCourseIdReportAsPdf(Guid? careerId, Guid? courseId , Guid? termId);
    }
}