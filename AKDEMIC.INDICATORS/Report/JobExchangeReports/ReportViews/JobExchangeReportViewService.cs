using AKDEMIC.REPOSITORY.Data;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportViews
{
    public class JobExchangeReportViewService : CommonReportsService, IJobExchangeReportViewService
    {
        private readonly AkdemicContext _context;

        public JobExchangeReportViewService(AkdemicContext context)
        {
            _context = context;

            SystemUrl = InformationSystems.Bolsa.URL;
            SystemName = InformationSystems.Bolsa.NAME;
        }
    }
}