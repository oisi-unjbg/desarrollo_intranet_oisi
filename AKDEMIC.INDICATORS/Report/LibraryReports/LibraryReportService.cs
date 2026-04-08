using AKDEMIC.INDICATORS.Report.LibraryReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.LibraryReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.LibraryReports
{
    public class LibraryReportService : ILibraryReportService
    {
        public ILibraryReportViewService ReportViews { get; }
        public ILibraryReportDownloadableFiles ReportDownloadableFiles { get; }

        public LibraryReportService(ILibraryReportViewService reportViews, ILibraryReportDownloadableFiles reportDownloadableFiles)
        {
            ReportViews = reportViews;
            ReportDownloadableFiles = reportDownloadableFiles;
        }
    }
}