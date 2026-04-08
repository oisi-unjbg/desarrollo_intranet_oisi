using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.TutoringReports.ReportDownloadableFiles
{
    public class TutoringReportDownloadableFiles : CommonReportsService, ITutoringReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public TutoringReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}