using AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.EconomicManagementReports
{
    public class EconomicManagementReportService : IEconomicManagementReportService
    {
        public IEconomicManagementDownloadableFiles ReportDownloadableFiles { get; }
        public IEconomicManagementReportViewService ReportViews { get; }

        public EconomicManagementReportService(IEconomicManagementReportViewService reportViews, IEconomicManagementDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}