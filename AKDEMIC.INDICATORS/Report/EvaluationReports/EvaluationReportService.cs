using AKDEMIC.INDICATORS.Report.EvaluationReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EvaluationReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.EvaluationReports
{
    public class EvaluationReportService : IEvaluationReportService
    {
        public IEvaluationReportViewService ReportViews { get; }
        public IEvaluationReportDownloadableFiles ReportDownloadableFiles { get; }

        public EvaluationReportService(IEvaluationReportViewService reportViews, IEvaluationReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}