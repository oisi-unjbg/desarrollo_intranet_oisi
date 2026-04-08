using AKDEMIC.INDICATORS.Report.BolsaReports;
using AKDEMIC.INDICATORS.Report.BolsaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.BolsaReports.ReportViews;
using AKDEMIC.INDICATORS.Report.DegreeReports;
using AKDEMIC.INDICATORS.Report.DegreeReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.DegreeReports.ReportViews;
using AKDEMIC.INDICATORS.Report.EconomicManagementReports;
using AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportViews;
using AKDEMIC.INDICATORS.Report.EscalafonReports;
using AKDEMIC.INDICATORS.Report.EscalafonReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EscalafonReports.ReportViews;
using AKDEMIC.INDICATORS.Report.EvaluationReports;
using AKDEMIC.INDICATORS.Report.EvaluationReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.EvaluationReports.ReportViews;
using AKDEMIC.INDICATORS.Report.InterestGroupReports;
using AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.InterestGroupReports.ReportViews;
using AKDEMIC.INDICATORS.Report.IntranetReports;
using AKDEMIC.INDICATORS.Report.IntranetReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.IntranetReports.ReportViews;
using AKDEMIC.INDICATORS.Report.InvestigationReports;
using AKDEMIC.INDICATORS.Report.InvestigationReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.InvestigationReports.ReportViews;
using AKDEMIC.INDICATORS.Report.JobExchangeReports;
using AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.JobExchangeReports.ReportViews;
using AKDEMIC.INDICATORS.Report.LaurassiaReports;
using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportViews;
using AKDEMIC.INDICATORS.Report.LibraryReports;
using AKDEMIC.INDICATORS.Report.LibraryReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.LibraryReports.ReportViews;
using AKDEMIC.INDICATORS.Report.MatriculaReports;
using AKDEMIC.INDICATORS.Report.MatriculaReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.MatriculaReports.ReportViews;
using AKDEMIC.INDICATORS.Report.TeachingManagementReports;
using AKDEMIC.INDICATORS.Report.TeachingManagementReports.ReportViews;
using AKDEMIC.INDICATORS.Report.TutoringReports;
using AKDEMIC.INDICATORS.Report.TutoringReports.ReportDownloadableFiles;
using AKDEMIC.INDICATORS.Report.TutoringReports.ReportViews;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.INDICATORS.Report.Startup
{
    public static class ReportServiceStartupExtension
    {
        public static void InjectReportServiceDependencies(this IServiceCollection services)
        {
            services.AddTransient<IReportService, ReportService>();
            // BOLSA SERVICES
            services.AddTransient<IBolsaReportService, BolsaReportService>();
            services.AddTransient<IBolsaReportViewService, BolsaReportViewService>();
            services.AddTransient<IBolsaReportDownloadableFiles, BolsaReportDownloadableFiles>();

            // DEGREE SERVICES
            services.AddTransient<IDegreeReportService, DegreeReportService>();
            services.AddTransient<IDegreeReportViewService, DegreeReportViewService>();
            services.AddTransient<IDegreeReportDownloadableFiles, DegreeReportDownloadableFiles>();

            // ECONOMIC MANAGEMENT SERVICES
            services.AddTransient<IEconomicManagementReportService, EconomicManagementReportService>();
            services.AddTransient<IEconomicManagementReportViewService, EconomicManagementReportViewService>();
            services.AddTransient<IEconomicManagementDownloadableFiles, EconomicManagementDownloadableFiles>();

            // ESCALAFON SERVICES
            services.AddTransient<IEscalafonReportService, EscalafonReportService>();
            services.AddTransient<IEscalafonReportViewService, EscalafonReportViewService>();
            services.AddTransient<IEscalafonReportDownloadableFiles, EscalafonReportDownloadableFiles>();

            // EVALUATION SERVICES
            services.AddTransient<IEvaluationReportService, EvaluationReportService>();
            services.AddTransient<IEvaluationReportViewService, EvaluationReportViewService>();
            services.AddTransient<IEvaluationReportDownloadableFiles, EvaluationReportDownloadableFiles>();

            // INTEREST GROUP SERVICES
            services.AddTransient<IInterestGroupReportService, InterestGroupReportService>();
            services.AddTransient<IInterestGroupReportViewService, InterestGroupReportViewService>();
            services.AddTransient<IInterestGroupReportDownloadableFiles, InterestGroupReportDownloadableFiles>();

            // INTRANET SERVICES 
            services.AddTransient<IIntranetReportService, IntranetReportService>();
            services.AddTransient<IIntranetReportViewService, IntranetReportViewService>();
            services.AddTransient<IIntranetReportDownloadableFiles, IntranetReportDownloadableFiles>();

            // INVESTIGATION SERVICES
            services.AddTransient<IInvestigationReportService, InvestigationReportService>();
            services.AddTransient<IInvestigationReportViewService, InvestigationReportViewService>();
            services.AddTransient<IInvestigationReportDownloadableFiles, InvestigationReportDownloadableFiles>();

            // JOB EXCHANGE SERVICES
            services.AddTransient<IJobExchangeReportService, JobExchangeReportService>();
            services.AddTransient<IJobExchangeReportViewService, JobExchangeReportViewService>();
            services.AddTransient<IJobExchangeReportDownloadableFiles, JobExchangeReportDownloadableFiles>();

            // LAURASSIA SERVICES
            services.AddTransient<ILaurassiaReportService, LaurassiaReportService>();
            services.AddTransient<ILaurassiaReportViewService, LaurassiaReportViewService>();
            services.AddTransient<ILaurassiaReportDownloadableFiles, LaurassiaReportDownloadableFiles>();

            // LIBRARY SERVICES
            services.AddTransient<ILibraryReportService, LibraryReportService>();
            services.AddTransient<ILibraryReportViewService, LibraryReportViewService>();
            services.AddTransient<ILibraryReportDownloadableFiles, LibraryReportDownloadableFiles>();

            // MATRICULA SERVICES
            services.AddTransient<IMatriculaReportService, MatriculaReportService>();
            services.AddTransient<IMatriculaReportViewService, MatriculaReportViewService>();
            services.AddTransient<IMatriculaReportDownloadableFiles, MatriculaReportDownloadableFiles>();

            // TUTORING SERVICES
            services.AddTransient<ITutoringReportService, TutoringReportService>();
            services.AddTransient<ITutoringReportViewService, TutoringReportViewService>();
            services.AddTransient<ITutoringReportDownloadableFiles, TutoringReportDownloadableFiles>();

            //TEACHING MANAGEMENT SERVICES

            services.AddTransient<ITeachingManagementReportService, TeachingManagementReportService>();
            services.AddTransient<ITeachingManagementReportViewService, TeachingManagementReportViewService>();
        }
    }
}