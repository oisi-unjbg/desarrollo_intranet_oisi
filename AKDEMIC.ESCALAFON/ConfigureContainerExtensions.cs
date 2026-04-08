using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Implementations;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Implementations;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Implementations;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.ESCALAFON
{
    public static class ConfigureContainerExtensions
    {
        public static void AddRepository(this IServiceCollection serviceCollection)
        {

            // Generals
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(ICountryRepository), typeof(CountryRepository));
            serviceCollection.AddScoped(typeof(IDepartmentRepository), typeof(DepartmentRepository));
            serviceCollection.AddScoped(typeof(IProvinceRepository), typeof(ProvinceRepository));
            serviceCollection.AddScoped(typeof(IDistrictRepository), typeof(DistrictRepository));
            serviceCollection.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            serviceCollection.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            serviceCollection.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            serviceCollection.AddScoped(typeof(IUserRoleRepository), typeof(UserRoleRepository));

            // Documentary Procedure
            serviceCollection.AddScoped(typeof(IDependencyRepository), typeof(DependencyRepository));
            serviceCollection.AddScoped(typeof(IUserDependencyRepository), typeof(UserDependencyRepository));

            //TeacherDedication
            serviceCollection.AddScoped(typeof(ITeacherDedicationRepository), typeof(TeacherDedicationRepository));

            //PayRoll
            serviceCollection.AddScoped(typeof(IBankRepository), typeof(BankRepository));
            serviceCollection.AddScoped(typeof(IWorkerRepository), typeof(WorkerRepository));

            // Scale
            serviceCollection.AddScoped(typeof(IInstitutionRepository), typeof(InstitutionRepository));
            serviceCollection.AddScoped(typeof(IInvestigationParticipationTypeRepository), typeof(InvestigationParticipationTypeRepository));
            serviceCollection.AddScoped(typeof(IBenefitTypeRepository), typeof(BenefitTypeRepository));
            serviceCollection.AddScoped(typeof(ILicenseResolutionTypeRepository), typeof(LicenseResolutionTypeRepository));
            serviceCollection.AddScoped(typeof(IPrivateManagementPensionFundRepository), typeof(PrivateManagementPensionFundRepository));
            serviceCollection.AddScoped(typeof(IAcademicDepartmentRepository), typeof(AcademicDepartmentRepository));
            serviceCollection.AddScoped(typeof(IWorkerLaborInformationRepository), typeof(WorkerLaborInformationRepository));
            serviceCollection.AddScoped(typeof(IWorkerLaborRegimeRepository), typeof(WorkerLaborRegimeRepository));
            serviceCollection.AddScoped(typeof(IWorkerLaborConditionRepository), typeof(WorkerLaborConditionRepository));
            serviceCollection.AddScoped(typeof(IWorkerSchoolDegreeRepository), typeof(WorkerSchoolDegreeRepository));
            serviceCollection.AddScoped(typeof(IWorkerBachelorDegreeRepository), typeof(WorkerBachelorDegreeRepository));
            serviceCollection.AddScoped(typeof(IWorkerDiplomateRepository), typeof(WorkerDiplomateRepository));
            serviceCollection.AddScoped(typeof(IWorkerDoctoralDegreeRepository), typeof(WorkerDoctoralDegreeRepository));
            serviceCollection.AddScoped(typeof(IWorkerMasterDegreeRepository), typeof(WorkerMasterDegreeRepository));
            serviceCollection.AddScoped(typeof(IWorkerOtherStudyRepository), typeof(WorkerOtherStudyRepository));
            serviceCollection.AddScoped(typeof(IWorkerBankAccountInformationRepository), typeof(WorkerBankAccountInformationRepository));          
            serviceCollection.AddScoped(typeof(IWorkerProfessionalSchoolRepository), typeof(WorkerProfessionalSchoolRepository));
            serviceCollection.AddScoped(typeof(IWorkerProfessionalTitleRepository), typeof(WorkerProfessionalTitleRepository));
            serviceCollection.AddScoped(typeof(IWorkerSecondSpecialtyRepository), typeof(WorkerSecondSpecialtyRepository));
            serviceCollection.AddScoped(typeof(IWorkerTechnicalStudyRepository), typeof(WorkerTechnicalStudyRepository));
            serviceCollection.AddScoped(typeof(IScaleSectionRepository), typeof(ScaleSectionRepository));
            serviceCollection.AddScoped(typeof(IScaleResolutionTypeRepository), typeof(ScaleResolutionTypeRepository));
            serviceCollection.AddScoped(typeof(IScaleResolutionRepository), typeof(ScaleResolutionRepository));
            serviceCollection.AddScoped(typeof(IScaleSectionAnnexRepository), typeof(ScaleSectionAnnexRepository));
            serviceCollection.AddScoped(typeof(IScaleSectionResolutionTypeRepository), typeof(ScaleSectionResolutionTypeRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraDisplacementFieldRepository), typeof(ScaleExtraDisplacementFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraInstitutionExperienceFieldRepository), typeof(ScaleExtraInstitutionExperienceFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraContractFieldRepository), typeof(ScaleExtraContractFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraBenefitFieldRepository), typeof(ScaleExtraBenefitFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraPerformanceEvaluationFieldRepository), typeof(ScaleExtraPerformanceEvaluationFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraInvestigationFieldRepository), typeof(ScaleExtraInvestigationFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraDemeritFieldRepository), typeof(ScaleExtraDemeritFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleExtraMeritFieldRepository), typeof(ScaleExtraMeritFieldRepository));
            serviceCollection.AddScoped(typeof(IScaleLicenseAuthorizationRepository), typeof(ScaleLicenseAuthorizationRepository));
            serviceCollection.AddScoped(typeof(IScaleVacationAuthorizationRepository), typeof(ScaleVacationAuthorizationRepository));
            serviceCollection.AddScoped(typeof(IScalePermitAuthorizationRepository), typeof(ScalePermitAuthorizationRepository));
            serviceCollection.AddScoped(typeof(IWorkerCapPositionRepository), typeof(WorkerCapPositionRepository));
            serviceCollection.AddScoped(typeof(IWorkerLaborCategoryRepository), typeof(WorkerLaborCategoryRepository));
            serviceCollection.AddScoped(typeof(IWorkerManagementPositionRepository), typeof(WorkerManagementPositionRepository));
            serviceCollection.AddScoped(typeof(IWorkerPersonalDocumentRepository), typeof(WorkerPersonalDocumentRepository));
            serviceCollection.AddScoped(typeof(IWorkerPositionClassificationRepository), typeof(WorkerPositionClassificationRepository));
            serviceCollection.AddScoped(typeof(IWorkerLaborTermInformationRepository), typeof(WorkerLaborTermInformationRepository));
            serviceCollection.AddScoped(typeof(IWorkerFamilyInformationRepository), typeof(WorkerFamilyInformationRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(IBuildingRepository), typeof(BuildingRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(ICampusRepository), typeof(CampusRepository));
            serviceCollection.AddScoped(typeof(ITeacherScheduleRepository), typeof(TeacherScheduleRepository));
            serviceCollection.AddScoped(typeof(INonTeachingLoadRepository), typeof(NonTeachingLoadRepository));
            serviceCollection.AddScoped(typeof(ITeacherSectionRepository), typeof(TeacherSectionRepository));
            serviceCollection.AddScoped(typeof(INonTeachingLoadScheduleRepositoy), typeof(NonTeachingLoadScheduleRepositoy));
            serviceCollection.AddScoped(typeof(IClassScheduleRepository), typeof(ClassScheduleRepository));
            serviceCollection.AddScoped(typeof(IScaleReportHistoryRepository), typeof(ScaleReportHistoryRepository));
            serviceCollection.AddScoped(typeof(IWorkerDinaRepository), typeof(WorkerDinaRepository));
            serviceCollection.AddScoped(typeof(IWorkerDinaSupportExperienceRepository), typeof(WorkerDinaSupportExperienceRepository));
            serviceCollection.AddScoped(typeof(IWorkCertificateRecordRepository), typeof(WorkCertificateRecordRepository));
            serviceCollection.AddScoped(typeof(IWorkerRetirementSystemHistoryRepository), typeof(WorkerRetirementSystemHistoryRepository));
            serviceCollection.AddScoped(typeof(IWorkerTrainingRepository), typeof(WorkerTrainingRepository));
            serviceCollection.AddScoped(typeof(IScaleReportProfileRepository), typeof(ScaleReportProfileRepository));
            serviceCollection.AddScoped(typeof(IScaleReportProfileDetailRepository), typeof(ScaleReportProfileDetailRepository));
            serviceCollection.AddScoped(typeof(IWorkerLanguageStudyRepository), typeof(WorkerLanguageStudyRepository));

            //Enrollment
            serviceCollection.AddScoped(typeof(IWorkingDayRepository), typeof(WorkingDayRepository));

            serviceCollection.AddScoped(typeof(IExtraTeachingLoadRepository), typeof(ExtraTeachingLoadRepository));

            serviceCollection.AddScoped(typeof(ILanguageRepository), typeof(LanguageRepository));


        }
        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            //Generals
            serviceCollection.AddTransient<ITermService , TermService>();
            serviceCollection.AddTransient<IConfigurationService, ConfigurationService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<ICountryService, CountryService>();
            serviceCollection.AddTransient<IDepartmentService, DepartmentService>(); 
            serviceCollection.AddTransient<IProvinceService, ProvinceService>();
            serviceCollection.AddTransient<IDistrictService, DistrictService>();
            serviceCollection.AddTransient<ITeacherService, TeacherService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();
            serviceCollection.AddTransient<IRoleService, RoleService>();
            serviceCollection.AddTransient<IUserRoleService, UserRoleService>();

            // Documentary Procedure
            serviceCollection.AddTransient<IDependencyService, DependencyService>();
            serviceCollection.AddTransient<IUserDependencyService, UserDependencyService>();

            //TeacherDedication
            serviceCollection.AddTransient< ITeacherDedicationService, TeacherDedicationService>();

            //PayRoll
            serviceCollection.AddTransient<IBankService, BankService>();
            serviceCollection.AddTransient<IWorkerService, WorkerService>();

            // Scale
            serviceCollection.AddTransient<IInstitutionService, InstitutionService>();
            serviceCollection.AddTransient<IInvestigationParticipationTypeService, InvestigationParticipationTypeService>();
            serviceCollection.AddTransient<IBenefitTypeService, BenefitTypeService>();
            serviceCollection.AddTransient<ILicenseResolutionTypeService, LicenseResolutionTypeService>();
            serviceCollection.AddTransient<IPrivateManagementPensionFundService, PrivateManagementPensionFundService>();
            serviceCollection.AddTransient<IAcademicDepartmentService, AcademicDepartmentService>();
            serviceCollection.AddTransient<IWorkerLaborInformationService, WorkerLaborInformationService>();
            serviceCollection.AddTransient<IWorkerLaborRegimeService, WorkerLaborRegimeService>();
            serviceCollection.AddTransient<IWorkerBankAccountInformationService, WorkerBankAccountInformationService>();           
            serviceCollection.AddTransient<IWorkerLaborConditionService, WorkerLaborConditionService>();
            serviceCollection.AddTransient<IWorkerSchoolDegreeService, WorkerSchoolDegreeService>();
            serviceCollection.AddTransient<IWorkerBachelorDegreeService, WorkerBachelorDegreeService>();
            serviceCollection.AddTransient<IWorkerDiplomateService, WorkerDiplomateService>();
            serviceCollection.AddTransient<IWorkerDoctoralDegreeService, WorkerDoctoralDegreeService>();
            serviceCollection.AddTransient<IWorkerMasterDegreeService, WorkerMasterDegreeService>();
            serviceCollection.AddTransient<IWorkerOtherStudyService, WorkerOtherStudyService>();
            serviceCollection.AddTransient<IWorkerProfessionalSchoolService, WorkerProfessionalSchoolService>();
            serviceCollection.AddTransient<IWorkerProfessionalTitleService, WorkerProfessionalTitleService>();
            serviceCollection.AddTransient<IWorkerSecondSpecialtyService, WorkerSecondSpecialtyService>();
            serviceCollection.AddTransient<IWorkerTechnicalStudyService, WorkerTechnicalStudyService>();
            serviceCollection.AddTransient<IScaleSectionService, ScaleSectionService>();
            serviceCollection.AddTransient<IScaleResolutionTypeService, ScaleResolutionTypeService>();
            serviceCollection.AddTransient<IScaleResolutionService, ScaleResolutionService>();
            serviceCollection.AddTransient<IScaleSectionAnnexService, ScaleSectionAnnexService>();
            serviceCollection.AddTransient<IScaleSectionResolutionTypeService, ScaleSectionResolutionTypeService>();
            serviceCollection.AddTransient<IScaleExtraDisplacementFieldService, ScaleExtraDisplacementFieldService>();
            serviceCollection.AddTransient<IScaleExtraInstitutionExperienceFieldService, ScaleExtraInstitutionExperienceFieldService>();
            serviceCollection.AddTransient<IScaleExtraContractFieldService, ScaleExtraContractFieldService>();
            serviceCollection.AddTransient<IScaleExtraBenefitFieldService, ScaleExtraBenefitFieldService>();
            serviceCollection.AddTransient<IScaleExtraPerformanceEvaluationFieldService, ScaleExtraPerformanceEvaluationFieldService>();
            serviceCollection.AddTransient<IScaleExtraInvestigationFieldService, ScaleExtraInvestigationFieldService>();
            serviceCollection.AddTransient<IScaleExtraDemeritFieldService, ScaleExtraDemeritFieldService>();
            serviceCollection.AddTransient<IScaleExtraMeritFieldService, ScaleExtraMeritFieldService>();
            serviceCollection.AddTransient<IScaleLicenseAuthorizationService, ScaleLicenseAuthorizationService>();
            serviceCollection.AddTransient<IScaleVacationAuthorizationService, ScaleVacationAuthorizationService>();
            serviceCollection.AddTransient<IScalePermitAuthorizationService, ScalePermitAuthorizationService>();
            serviceCollection.AddTransient<IWorkerCapPositionService, WorkerCapPositionService>();
            serviceCollection.AddTransient<IWorkerCapPositionService, WorkerCapPositionService>();
            serviceCollection.AddTransient<IWorkerLaborTermInformationService, WorkerLaborTermInformationService>();
            serviceCollection.AddTransient<IWorkerLaborCategoryService, WorkerLaborCategoryService>();
            serviceCollection.AddTransient<IWorkerManagementPositionService, WorkerManagementPositionService>();
            serviceCollection.AddTransient<IWorkerPersonalDocumentService, WorkerPersonalDocumentService>();
            serviceCollection.AddTransient<IWorkerPositionClassificationService, WorkerPositionClassificationService>();
            serviceCollection.AddTransient<IWorkerFamilyInformationService, WorkerFamilyInformationService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<IBuildingService, BuildingService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<ICampusService, CampusService>();
            serviceCollection.AddTransient<ITeacherScheduleService, TeacherScheduleService>();
            serviceCollection.AddTransient<INonTeachingLoadService, NonTeachingLoadService>();
            serviceCollection.AddTransient<ITeacherSectionService, TeacherSectionService>();
            serviceCollection.AddTransient<INonTeachingLoadScheduleService, NonTeachingLoadScheduleService>();
            serviceCollection.AddTransient<IClassScheduleService, ClassScheduleService>();
            serviceCollection.AddTransient<IScaleReportHistoryService, ScaleReportHistoryService>();
            serviceCollection.AddTransient<IWorkerDinaService, WorkerDinaService>();
            serviceCollection.AddTransient<IWorkerDinaSupportExperienceService, WorkerDinaSupportExperienceService>();
            serviceCollection.AddTransient<IWorkCertificateRecordService, WorkCertificateRecordService>();
            serviceCollection.AddTransient<IWorkerRetirementSystemHistoryService, WorkerRetirementSystemHistoryService>();
            serviceCollection.AddTransient<IWorkerTrainingService, WorkerTrainingService>();
            serviceCollection.AddTransient<IScaleReportProfileService, ScaleReportProfileService>();
            serviceCollection.AddTransient<IScaleReportProfileDetailService, ScaleReportProfileDetailService>();
            serviceCollection.AddTransient<IWorkerLanguageStudyService, WorkerLanguageStudyService>();

            //Enrollment
            serviceCollection.AddTransient<IWorkingDayService, WorkingDayService>();

            serviceCollection.AddTransient<IExtraTeachingLoadService, ExtraTeachingLoadService>();

            serviceCollection.AddTransient<ILanguageService, LanguageService>();
        }

        private static string GetDataConnectionStringFromConfig(IConfiguration configuration)
        {
            //return new DatabaseConfiguration().GetDataConnectionString();

            switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
            {
                case ConstantHelpers.DATABASES.MYSQL:
                default:
                    return configuration.GetConnectionString("MySqlDefaultConnection");
                case ConstantHelpers.DATABASES.SQL:
                    return configuration.GetConnectionString("SqlDefaultConnection");
            }
        }
    }
}
