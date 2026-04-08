using AKDEMIC.INDICATORS.Report.EvaluationReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EvaluationReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.EvaluationReports
{
    public interface IEvaluationReportService
    {
        IEvaluationReportDownloadableFiles ReportDownloadableFiles { get; }
        IEvaluationReportViewService ReportViews { get; }
    }
}