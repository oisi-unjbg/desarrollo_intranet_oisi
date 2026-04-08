using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.EscalafonReports.ReportDownloadableFiles
{
    public class EscalafonReportDownloadableFiles : CommonReportsService, IEscalafonReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public EscalafonReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}