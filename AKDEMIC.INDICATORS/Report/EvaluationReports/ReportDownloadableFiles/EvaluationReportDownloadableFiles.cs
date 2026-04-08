using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.EvaluationReports.ReportDownloadableFiles
{
    public class EvaluationReportDownloadableFiles : CommonReportsService, IEvaluationReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public EvaluationReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}