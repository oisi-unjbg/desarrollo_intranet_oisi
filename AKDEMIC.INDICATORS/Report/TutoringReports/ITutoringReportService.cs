using AKDEMIC.INDICATORS.Report.TutoringReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.TutoringReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.TutoringReports
{
    public interface ITutoringReportService
    {
        ITutoringReportDownloadableFiles ReportDownloadableFiles { get; }
        ITutoringReportViewService ReportViews { get; }
    }
}