using AKDEMIC.REPOSITORY.Data;

namespace AKDEMIC.INDICATORS.Report.MatriculaReports.ReportDownloadableFiles
{
    public class MatriculaReportDownloadableFiles : CommonReportsService, IMatriculaReportDownloadableFiles
    {
        private readonly AkdemicContext _context;

        public MatriculaReportDownloadableFiles(AkdemicContext context)
        {
            _context = context;
        }
    }
}