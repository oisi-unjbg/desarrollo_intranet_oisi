using AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.InterestGroupReports
{
    public interface IInterestGroupReportService
    {
        IInterestGroupReportDownloadableFiles ReportDownloadableFiles { get; }
        IInterestGroupReportViewService ReportViews { get; }
    }
}