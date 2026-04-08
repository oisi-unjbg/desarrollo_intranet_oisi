using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportDownloadableFiles
{
    public class InterestGroupReportDownloadableFiles : CommonReportsService, IInterestGroupReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public InterestGroupReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}