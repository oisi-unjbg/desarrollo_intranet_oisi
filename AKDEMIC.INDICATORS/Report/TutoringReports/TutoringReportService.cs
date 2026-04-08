using AKDEMIC.INDICATORS.Report.TutoringReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.TutoringReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.TutoringReports
{
    public class TutoringReportService : ITutoringReportService
    {
        public ITutoringReportViewService ReportViews { get; }
        public ITutoringReportDownloadableFiles ReportDownloadableFiles { get; }

        public TutoringReportService(ITutoringReportViewService reportViews, ITutoringReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}