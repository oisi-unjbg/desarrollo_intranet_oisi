using AKDEMIC.INDICATORS.Report.EscalafonReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EscalafonReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.EscalafonReports
{
    public interface IEscalafonReportService
    {
        IEscalafonReportDownloadableFiles ReportDownloadableFiles { get; }
        IEscalafonReportViewService ReportViews { get; }
    }
}