using AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.InterestGroupReports
{
    public class InterestGroupReportService : IInterestGroupReportService
    {
        public IInterestGroupReportViewService ReportViews { get; }
        public IInterestGroupReportDownloadableFiles ReportDownloadableFiles { get; }

        public InterestGroupReportService(IInterestGroupReportViewService reportViews, IInterestGroupReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}