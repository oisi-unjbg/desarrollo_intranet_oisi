using AKDEMIC.INDICATORS.Report.DegreeReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.DegreeReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.DegreeReports
{
    public interface IDegreeReportService
    {
        IDegreeReportDownloadableFiles ReportDownloadableFiles { get; }
        IDegreeReportViewService ReportViewService { get; }
    }
}