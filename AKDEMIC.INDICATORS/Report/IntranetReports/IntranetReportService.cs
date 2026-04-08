using AKDEMIC.INDICATORS.Report.IntranetReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.IntranetReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.IntranetReports
{
    public class IntranetReportService : IIntranetReportService
    {
        public IIntranetReportViewService ReportViews { get; }
        public IIntranetReportDownloadableFiles ReportDownloadableFiles { get; }

        public IntranetReportService(IIntranetReportViewService reportViews, IIntranetReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}