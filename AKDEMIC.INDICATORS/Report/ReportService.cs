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
    public class ReportService : IReportService
    {
        public IDegreeReportService DegreeReports { get; }
        public IEconomicManagementReportService EconomicManagementReports { get; }
        public IEscalafonReportService EscalafonReports { get; }
        public IEvaluationReportService EvaluationReports { get; }
        public IInterestGroupReportService InterestGroupReports { get; }
        public IIntranetReportService IntranetReports { get; }
        public IInvestigationReportService InvestigationReports { get; }
        public IJobExchangeReportService JobExchangeReports { get; }
        public ILaurassiaReportService LaurassiaReports { get; }
        public ILibraryReportService LibraryReports { get; }
        public IMatriculaReportService MatriculaReports { get; }
        public ITutoringReportService TutoringReports { get; }
        public IBolsaReportService BolsaReports { get; }
        public ITeachingManagementReportService TeachingManagementReports { get; }

        public ReportService(IDegreeReportService degreeReports, IEconomicManagementReportService economicManagementReports, IEscalafonReportService escalafonReports,
            IEvaluationReportService evaluationReports, IInterestGroupReportService interestGroupReports,
            IIntranetReportService intranetReports, IInvestigationReportService investigationReports,
            IJobExchangeReportService jobExchangeReports, ILaurassiaReportService laurassiaReports,
            ILibraryReportService libraryReports, IMatriculaReportService matriculaReports, ITutoringReportService tutoringReports,
            IBolsaReportService bolsaReports , ITeachingManagementReportService teachingManagementReports)
        {
            DegreeReports = degreeReports;
            EconomicManagementReports = economicManagementReports;
            EscalafonReports = escalafonReports;
            EvaluationReports = evaluationReports;
            InterestGroupReports = interestGroupReports;
            IntranetReports = intranetReports;
            InvestigationReports = investigationReports;
            JobExchangeReports = jobExchangeReports;
            LaurassiaReports = laurassiaReports;
            LibraryReports = libraryReports;
            MatriculaReports = matriculaReports;
            TutoringReports = tutoringReports;
            BolsaReports = bolsaReports;
            TeachingManagementReports = teachingManagementReports;
        }
    }
}