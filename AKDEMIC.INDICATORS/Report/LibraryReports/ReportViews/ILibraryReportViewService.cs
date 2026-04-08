using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Report.LibraryReports.ReportViews
{
    public interface ILibraryReportViewService
    {
        IActionResult GetGeneralReportAsView();
    }
}