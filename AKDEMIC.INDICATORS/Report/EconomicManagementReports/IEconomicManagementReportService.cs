using AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.EconomicManagementReports
{
    public interface IEconomicManagementReportService
    {
        IEconomicManagementDownloadableFiles ReportDownloadableFiles { get; }
        IEconomicManagementReportViewService ReportViews { get; }
    }
}