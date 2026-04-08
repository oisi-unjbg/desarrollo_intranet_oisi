using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Admission.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.ResolutiveActs.Implementations;
using AKDEMIC.REPOSITORY.Repositories.ResolutiveActs.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TransparencyPortal.Implementations;
using AKDEMIC.REPOSITORY.Repositories.TransparencyPortal.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Implementations;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Implementations;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.TRANSPARENCYPORTAL
{
    public static class ConfigureContainerExtensions
    {
        public static void AddDbContext(this IServiceCollection serviceCollection,
            string dataConnectionString = null, string authConnectionString = null)
        {
            serviceCollection.AddDbContext<AkdemicContext>(options =>
            {
                /*if (CurrentEnvironment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                }*/

                switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
                {
                    case ConstantHelpers.DATABASES.MYSQL:
                        options.UseMySql(GetDataConnectionStringFromConfig(),
                           new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]),
                           mySqlOptions => mySqlOptions.EnableRetryOnFailure());

                        break;
                    case ConstantHelpers.DATABASES.SQL:
                        options.UseSqlServer(dataConnectionString ?? GetDataConnectionStringFromConfig(), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());

                        break;
                }
            });

            serviceCollection.AddIdentity<ApplicationUser, ApplicationRole>(setup =>
            {
                setup.Password.RequireDigit = false;
                setup.Password.RequiredLength = 5;
                setup.Password.RequireLowercase = false;
                setup.Password.RequireNonAlphanumeric = false;
                setup.Password.RequireUppercase = false;
            })
                .AddEntityFrameworkStores<AkdemicContext>()
                .AddDefaultTokenProviders();
        }

        public static void AddRepository(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IPettyCashRepository), typeof(PettyCashRepository));
            serviceCollection.AddScoped(typeof(ISerialNumberRepository), typeof(SerialNumberRepository));
            serviceCollection.AddScoped(typeof(IPaymentRepository), typeof(PaymentRepository));
            serviceCollection.AddScoped(typeof(IUserProcedureRepository), typeof(UserProcedureRepository));
            serviceCollection.AddScoped(typeof(IInvoiceRepository), typeof(InvoiceRepository));
            serviceCollection.AddScoped(typeof(IConceptRepository), typeof(ConceptRepository));
            serviceCollection.AddScoped(typeof(ITransparencyPortalRegulationRepository), typeof(TransparencyPortalRegulationRepository));
            serviceCollection.AddScoped(typeof(ITransparencyPortalGeneralRepository), typeof(TransparencyPortalGeneralRepository));
            serviceCollection.AddScoped(typeof(ITransparencyPortalGeneralFileRepository), typeof(TransparencyPortalGeneralFileRepository));
            serviceCollection.AddScoped(typeof(ITransparencyCompetitionRepository), typeof(TransparencyCompetitionRepository));
            serviceCollection.AddScoped(typeof(ITransparencyCompetitionFilesRepository), typeof(TransparencyCompetitionFilesRepository));
            serviceCollection.AddScoped(typeof(IFinancialExecutionRepository), typeof(FinancialExecutionRepository));
            serviceCollection.AddScoped(typeof(IFinancialExecutionDetailsRepository), typeof(FinancialExecutionDetailsRepository));
            serviceCollection.AddScoped(typeof(IFinancialStatementRepository), typeof(FinancialStatementRepository));
            serviceCollection.AddScoped(typeof(IFinancialStatementFilesRepository), typeof(FinancialStatementFilesRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalActivityRepository), typeof(InstitutionalActivityRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalActivityFilesRepository), typeof(InstitutionalActivityFilesRepository));
            serviceCollection.AddScoped(typeof(ITransparencyPublicInformationRepository), typeof(TransparencyPublicInformationRepository));
            serviceCollection.AddScoped(typeof(ITransparencyPublicInformationFilesRepository), typeof(TransparencyPublicInformationFilesRepository));
            serviceCollection.AddScoped(typeof(ITransparencyResearchProjectRepository), typeof(TransparencyResearchProjectRepository));
            serviceCollection.AddScoped(typeof(ITransparencyResearchProjectFilesRepository), typeof(TransparencyResearchProjectFilesRepository));
            serviceCollection.AddScoped(typeof(ISessionRecordRepository), typeof(SessionRecordRepository));
            serviceCollection.AddScoped(typeof(ISessionRecordFilesRepository), typeof(SessionRecordFilesRepository));
            serviceCollection.AddScoped(typeof(ITransparencyAdvertisingRepository), typeof(TransparencyAdvertisingRepository));
            serviceCollection.AddScoped(typeof(ITransparencyAppliedPenaltyRepository), typeof(TransparencyAppliedPenaltyRepository));
            serviceCollection.AddScoped(typeof(ITransparencyConciliationActRepository), typeof(TransparencyConciliationActRepository));
            serviceCollection.AddScoped(typeof(ITransparencyEmployeeRepository), typeof(TransparencyEmployeeRepository));
            serviceCollection.AddScoped(typeof(ITransparencySelectionCommitteeRepository), typeof(TransparencySelectionCommitteeRepository));
            serviceCollection.AddScoped(typeof(ITransparencyServiceOrderRepository), typeof(TransparencyServiceOrderRepository));
            serviceCollection.AddScoped(typeof(ITransparencyVisitRecordRepository), typeof(TransparencyVisitRecordRepository));
            serviceCollection.AddScoped(typeof(IProcedureRepository), typeof(ProcedureRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(IAdmissionTypeRepository), typeof(AdmissionTypeRepository));
            serviceCollection.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            serviceCollection.AddScoped(typeof(ICurriculumAreaRepository), typeof(CurriculumAreaRepository));
            serviceCollection.AddScoped(typeof(IAcademicCalendarDateRepository), typeof(AcademicCalendarDateRepository));
            serviceCollection.AddScoped(typeof(IFacultyCurriculumAreaRepository), typeof(FacultyCurriculumAreaRepository));
            serviceCollection.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            serviceCollection.AddScoped(typeof(ITransparencyTelephoneRepository), typeof(TransparencyTelephoneRepository));
            serviceCollection.AddScoped(typeof(ITransparencyTravelPassageRepository), typeof(TransparencyTravelPassageRepository));
            serviceCollection.AddScoped(typeof(ITransparencyVehicleRepository), typeof(TransparencyVehicleRepository));
            serviceCollection.AddScoped(typeof(ITransparencySubMenuRepository), typeof(TransparencySubMenuRepository));
            serviceCollection.AddScoped(typeof(ITransparencySubMenuFileRepository), typeof(TransparencySubMenuFileRepository));
            serviceCollection.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(ICurriculumRepository), typeof(CurriculumRepository));
            serviceCollection.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            serviceCollection.AddScoped(typeof(ITransparencyScholarshipRepository), typeof(TransparencyScholarshipRepository));
            serviceCollection.AddScoped(typeof(IDirectiveRepository), typeof(DirectiveRepository));
            serviceCollection.AddScoped(typeof(ITransparencyManagementDocumentRepository), typeof(TransparencyManagementDocumentRepository));
            serviceCollection.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            serviceCollection.AddScoped(typeof(IDocumentRepository), typeof(DocumentRepository));
            serviceCollection.AddScoped(typeof(ITransparencyPortalInterestLinkRepository), typeof(TransparencyPortalInterestLinkRepository));

            serviceCollection.AddScoped(typeof(IScaleExtraContractFieldRepository), typeof(ScaleExtraContractFieldRepository));
        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IPettyCashService, PettyCashService>();
            serviceCollection.AddTransient<ISerialNumberService, SerialNumberService>();
            serviceCollection.AddTransient<IPaymentService, PaymentService>();
            serviceCollection.AddTransient<IUserProcedureService, UserProcedureService>();
            serviceCollection.AddTransient<IInvoiceService, InvoiceService>();
            serviceCollection.AddTransient<IConceptService, ConceptService>();
            serviceCollection.AddTransient<ITransparencyPortalRegulationService, TransparencyPortalRegulationService>();
            serviceCollection.AddTransient<ITransparencyPortalGeneralService, TransparencyPortalGeneralService>();
            serviceCollection.AddTransient<ITransparencyPortalGeneralFileService, TransparencyPortalGeneralFileService>();
            serviceCollection.AddTransient<ITransparencyCompetitionService, TransparencyCompetitionService>();
            serviceCollection.AddTransient<ITransparencyCompetitionFilesService, TransparencyCompetitionFilesService>();
            serviceCollection.AddTransient<IFinancialExecutionService, FinancialExecutionService>();
            serviceCollection.AddTransient<IFinancialExecutionDetailsService, FinancialExecutionDetailsService>();
            serviceCollection.AddTransient<IFinancialStatementService, FinancialStatementService>();
            serviceCollection.AddTransient<IFinancialStatementFilesService, FinancialStatementFilesService>();
            serviceCollection.AddTransient<IInstitutionalActivityService, InstitutionalActivityService>();
            serviceCollection.AddTransient<IInstitutionalActivityFilesService, InstitutionalActivityFilesService>();
            serviceCollection.AddTransient<ITransparencyPublicInformationService, TransparencyPublicInformationService>();
            serviceCollection.AddTransient<ITransparencyPublicInformationFilesService, TransparencyPublicInformationFilesService>();
            serviceCollection.AddTransient<ITransparencyResearchProjectService, TransparencyResearchProjectService>();
            serviceCollection.AddTransient<ITransparencyResearchProjectFilesService, TransparencyResearchProjectFilesService>();
            serviceCollection.AddTransient<ISessionRecordService, SessionRecordService>();
            serviceCollection.AddTransient<ISessionRecordFilesService, SessionRecordFilesService>();
            serviceCollection.AddTransient<ITransparencyAdvertisingService, TransparencyAdvertisingService>();
            serviceCollection.AddTransient<ITransparencyAppliedPenaltyService, TransparencyAppliedPenaltyService>();
            serviceCollection.AddTransient<ITransparencyConciliationActService, TransparencyConciliationActService>();
            serviceCollection.AddTransient<ITransparencyEmployeeService, TransparencyEmployeeService>();
            serviceCollection.AddTransient<ITransparencySelectionCommitteeService, TransparencySelectionCommitteeService>();
            serviceCollection.AddTransient<ITransparencyServiceOrderService, TransparencyServiceOrderService>();
            serviceCollection.AddTransient<ITransparencyVisitRecordService, TransparencyVisitRecordService>();
            serviceCollection.AddTransient<IProcedureService, ProcedureService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IAdmissionTypeService, AdmissionTypeService>();
            serviceCollection.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            serviceCollection.AddTransient<ICurriculumAreaService, CurriculumAreaService>();
            serviceCollection.AddTransient<IAcademicCalendarDateService, AcademicCalendarDateService>();
            serviceCollection.AddTransient<IFacultyCurriculumAreaService, FacultyCurriculumAreaService>();
            serviceCollection.AddTransient<ITeacherService, TeacherService>();
            serviceCollection.AddTransient<ITransparencyTelephoneService, TransparencyTelephoneService>();
            serviceCollection.AddTransient<ITransparencyTravelPassageService, TransparencyTravelPassageService>();
            serviceCollection.AddTransient<ITransparencyVehicleService, TransparencyVehicleService>();
            serviceCollection.AddTransient<ITransparencySubMenuService, TransparencySubMenuService>();
            serviceCollection.AddTransient<ITransparencySubMenuFileService, TransparencySubMenuFileService>();
            serviceCollection.AddTransient<IAcademicProgramService, AcademicProgramService>();
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<ICurriculumService, CurriculumService>();
            serviceCollection.AddTransient<IConfigurationService, ConfigurationService>();
            serviceCollection.AddTransient<ITransparencyScholarshipService, TransparencyScholarshipService>();
            serviceCollection.AddTransient<IDirectiveService, DirectiveService>();
            serviceCollection.AddTransient<ITransparencyManagementDocumentService, TransparencyManagementDocumentService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();
            serviceCollection.AddTransient<IScaleExtraContractFieldService, ScaleExtraContractFieldService>();
            serviceCollection.AddTransient<IDocumentService, DocumentService>();
            serviceCollection.AddTransient<ITransparencyPortalInterestLinkService, TransparencyPortalInterestLinkService>();
        }

        private static string GetDataConnectionStringFromConfig()
        {
            //return new DatabaseConfiguration().GetDataConnectionString();

            switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
            {
                case ConstantHelpers.DATABASES.MYSQL:
                    return "MySqlDefaultConnection";
                case ConstantHelpers.DATABASES.SQL:
                    return "SqlDefaultConnection";
                default:
                    return null;
            }
        }
    }
}
