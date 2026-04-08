using AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.JobExchangeReports
{
    public class JobExchangeReportService : IJobExchangeReportService
    {
        public IJobExchangeReportViewService ReportViews { get; }
        public IJobExchangeReportDownloadableFiles ReportDownloadableFiles { get; }

        public JobExchangeReportService(IJobExchangeReportViewService reportViews, IJobExchangeReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}