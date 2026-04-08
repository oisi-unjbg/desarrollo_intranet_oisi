using AKDEMIC.INDICATORS.Report.EscalafonReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EscalafonReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.EscalafonReports
{
    public class EscalafonReportService : IEscalafonReportService
    {
        public IEscalafonReportViewService ReportViews { get; }
        public IEscalafonReportDownloadableFiles ReportDownloadableFiles { get; }

        public EscalafonReportService(IEscalafonReportViewService reportViews, IEscalafonReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}