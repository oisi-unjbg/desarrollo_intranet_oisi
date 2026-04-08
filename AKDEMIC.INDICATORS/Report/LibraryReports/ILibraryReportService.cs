using AKDEMIC.INDICATORS.Report.LibraryReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.LibraryReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.LibraryReports
{
    public interface ILibraryReportService
    {
        ILibraryReportDownloadableFiles ReportDownloadableFiles { get; }
        ILibraryReportViewService ReportViews { get; }
    }
}