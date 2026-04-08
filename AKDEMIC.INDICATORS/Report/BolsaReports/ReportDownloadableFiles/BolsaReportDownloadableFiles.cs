using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.BolsaReports.ReportDownloadableFiles
{
    public class BolsaReportDownloadableFiles : CommonReportsService, IBolsaReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public BolsaReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}