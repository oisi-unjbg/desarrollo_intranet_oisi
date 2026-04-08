using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.DegreeReports.ReportDownloadableFiles
{
    public class DegreeReportDownloadableFiles : CommonReportsService, IDegreeReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public DegreeReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}