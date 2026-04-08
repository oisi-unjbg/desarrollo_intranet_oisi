using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.LaurassiaReports
{
    public class LaurassiaReportService : ILaurassiaReportService
    {
        public ILaurassiaReportViewService ReportViews { get; }
        public ILaurassiaReportDownloadableFiles ReportDownloadableFiles { get; }

        public LaurassiaReportService(ILaurassiaReportViewService reportViews, ILaurassiaReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}