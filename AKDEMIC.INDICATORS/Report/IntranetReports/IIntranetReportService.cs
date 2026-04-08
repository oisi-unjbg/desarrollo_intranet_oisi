using AKDEMIC.INDICATORS.Report.IntranetReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.IntranetReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.IntranetReports
{
    public interface IIntranetReportService
    {
        IIntranetReportViewService ReportViews { get; }
        IIntranetReportDownloadableFiles ReportDownloadableFiles { get; }
    }
}