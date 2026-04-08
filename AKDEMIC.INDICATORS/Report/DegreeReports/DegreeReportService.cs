using AKDEMIC.INDICATORS.Report.DegreeReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.DegreeReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.DegreeReports
{
    public class DegreeReportService : IDegreeReportService
    {
        public IDegreeReportDownloadableFiles ReportDownloadableFiles { get; internal set; }
        public IDegreeReportViewService ReportViewService { get; internal set; }

        public DegreeReportService(IDegreeReportDownloadableFiles reportDownloadableFiles, IDegreeReportViewService reportViewService)
        {
            ReportDownloadableFiles = reportDownloadableFiles;
            ReportViewService = reportViewService;
        }
    }
}