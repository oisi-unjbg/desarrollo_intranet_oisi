using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.LaurassiaReports
{
    public interface ILaurassiaReportService
    {
        ILaurassiaReportDownloadableFiles ReportDownloadableFiles { get; }
        ILaurassiaReportViewService ReportViews { get; }
    }
}