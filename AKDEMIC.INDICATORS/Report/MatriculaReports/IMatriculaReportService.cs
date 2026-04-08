using AKDEMIC.INDICATORS.Report.MatriculaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.MatriculaReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.MatriculaReports
{
    public interface IMatriculaReportService
    {
        IMatriculaReportDownloadableFiles ReportDownloadableFiles { get; }
        IMatriculaReportViewService ReportViews { get; }
    }
}