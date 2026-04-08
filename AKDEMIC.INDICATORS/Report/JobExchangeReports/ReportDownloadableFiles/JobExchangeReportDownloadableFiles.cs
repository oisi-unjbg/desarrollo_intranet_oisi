using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportDownloadableFiles
{
    public class JobExchangeReportDownloadableFiles : CommonReportsService, IJobExchangeReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public JobExchangeReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}