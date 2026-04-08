using AKDEMIC.INDICATORS.Report.TeachingManagementReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.TeachingManagementReports
{
    public class TeachingManagementReportService : ITeachingManagementReportService
    {
        public ITeachingManagementReportViewService ReportViews { get; internal set; }

        public TeachingManagementReportService(ITeachingManagementReportViewService reportViewService)
        {
            ReportViews = reportViewService;
        }
   
    }
}
