using AKDEMIC.INDICATORS.Report.InvestigationReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.InvestigationReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.InvestigationReports
{
    public class InvestigationReportService : IInvestigationReportService
    {
        public IInvestigationReportViewService ReportViews { get; }
        public IInvestigationReportDownloadableFiles ReportDownloadableFiles { get; }

        public InvestigationReportService(IInvestigationReportViewService reportViews, IInvestigationReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}