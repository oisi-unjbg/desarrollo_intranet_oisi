using AKDEMIC.INDICATORS.Report.InvestigationReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.InvestigationReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.InvestigationReports
{
    public interface IInvestigationReportService
    {
        IInvestigationReportDownloadableFiles ReportDownloadableFiles { get; }
        IInvestigationReportViewService ReportViews { get; }
    }
}