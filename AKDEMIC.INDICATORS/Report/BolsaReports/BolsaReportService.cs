using AKDEMIC.INDICATORS.Report.BolsaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.BolsaReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.BolsaReports
{
    public class BolsaReportService : IBolsaReportService
    {
        public IBolsaReportDownloadableFiles ReportDownloadableFiles { get; internal set; }
        public IBolsaReportViewService ReportViews { get; internal set; }

        public BolsaReportService(IBolsaReportDownloadableFiles reportDownloadableFiles, IBolsaReportViewService reportViewService)
        {
            ReportDownloadableFiles = reportDownloadableFiles;
            ReportViews = reportViewService;
        }
    }
}