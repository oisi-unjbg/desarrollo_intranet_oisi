using AKDEMIC.INDICATORS.Report.TeachingManagementReports.ReportViews;

namespace AKDEMIC.INDICATORS.Report.TeachingManagementReports
{
    public interface ITeachingManagementReportService
    {
        ITeachingManagementReportViewService ReportViews { get; }
    }
}
