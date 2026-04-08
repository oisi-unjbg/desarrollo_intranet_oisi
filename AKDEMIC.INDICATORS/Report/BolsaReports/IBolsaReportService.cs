using AKDEMIC.INDICATORS.Report.BolsaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.BolsaReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.BolsaReports
{
    public interface IBolsaReportService
    {
        IBolsaReportDownloadableFiles ReportDownloadableFiles { get; }
        IBolsaReportViewService ReportViews { get; }
    }
}