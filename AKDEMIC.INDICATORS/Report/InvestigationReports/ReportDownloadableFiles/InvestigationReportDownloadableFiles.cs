using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.InvestigationReports.ReportDownloadableFiles
{
    public class InvestigationReportDownloadableFiles : CommonReportsService, IInvestigationReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public InvestigationReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}