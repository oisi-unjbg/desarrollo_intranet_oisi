using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.LibraryReports.ReportDownloadableFiles
{
    public class LibraryReportDownloadableFiles : CommonReportsService, ILibraryReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public LibraryReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}