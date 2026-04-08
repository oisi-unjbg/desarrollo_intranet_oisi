using AKDEMIC.INDICATORS.Report.MatriculaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.MatriculaReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.MatriculaReports
{
    public class MatriculaReportService : IMatriculaReportService
    {
        public IMatriculaReportViewService ReportViews { get; }
        public IMatriculaReportDownloadableFiles ReportDownloadableFiles { get; }

        public MatriculaReportService(IMatriculaReportViewService reportViews, IMatriculaReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}