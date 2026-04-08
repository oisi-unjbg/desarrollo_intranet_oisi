using AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.JobExchangeReports
{
    public interface IJobExchangeReportService
    {
        IJobExchangeReportDownloadableFiles ReportDownloadableFiles { get; }
        IJobExchangeReportViewService ReportViews { get; }
    }
}