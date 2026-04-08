using AKDEMIC.INDICATORS.Report.BolsaReports;
using AKDEMIC.INDICATORS.Report.DegreeReports;
using AKDEMIC.INDICATORS.Report.EconomicManagementReports;
using AKDEMIC.INDICATORS.Report.EscalafonReports;
using AKDEMIC.INDICATORS.Report.EvaluationReports;
using AKDEMIC.INDICATORS.Report.InterestGroupReports;
using AKDEMIC.INDICATORS.Report.IntranetReports;
using AKDEMIC.INDICATORS.Report.InvestigationReports;
using AKDEMIC.INDICATORS.Report.JobExchangeReports;
using AKDEMIC.INDICATORS.Report.LaurassiaReports;
using AKDEMIC.INDICATORS.Report.LibraryReports;
using AKDEMIC.INDICATORS.Report.MatriculaReports;
using AKDEMIC.INDICATORS.Report.TeachingManagementReports;
using AKDEMIC.INDICATORS.Report.TutoringReports;

namespace AKDEMIC.INDICATORS.Report
{
    public interface IReportService
    {
        IDegreeReportService DegreeReports { get; }
        IEconomicManagementReportService EconomicManagementReports { get; }
        IEscalafonReportService EscalafonReports { get; }
        IEvaluationReportService EvaluationReports { get; }
        IInterestGroupReportService InterestGroupReports { get; }
        IIntranetReportService IntranetReports { get; }
        IInvestigationReportService InvestigationReports { get; }
        IJobExchangeReportService JobExchangeReports { get; }
        ILaurassiaReportService LaurassiaReports { get; }
        ILibraryReportService LibraryReports { get; }
        IMatriculaReportService MatriculaReports { get; }
        ITutoringReportService TutoringReports { get; }
        IBolsaReportService BolsaReports { get; }
        ITeachingManagementReportService TeachingManagementReports{ get; }
    }
}