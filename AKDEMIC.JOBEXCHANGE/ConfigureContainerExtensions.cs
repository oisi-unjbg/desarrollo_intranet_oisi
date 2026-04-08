using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Admission.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Degree.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Degree.Interfaces;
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
using AKDEMIC.REPOSITORY.Repositories.Laurassia.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Laurassia.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Implementations;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Implementations;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Laurassia.Implementations;
using AKDEMIC.SERVICE.Services.Laurassia.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Implementations;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Implementations;

namespace AKDEMIC.JOBEXCHANGE
{
    public static class ConfigureContainerExtensions
    {
        public static void AddRepository(this IServiceCollection serviceCollection)
        {
            // Base
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            //Degree
            serviceCollection.AddScoped(typeof(IRegistryPatternRepository), typeof(RegistryPatternRepository));
            

            //Generals
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IDependencyRepository), typeof(DependencyRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(IUserRoleRepository), typeof(UserRoleRepository));
            serviceCollection.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            serviceCollection.AddScoped(typeof(IDepartmentRepository), typeof(DepartmentRepository));
            serviceCollection.AddScoped(typeof(IProvinceRepository), typeof(ProvinceRepository));
            serviceCollection.AddScoped(typeof(IDistrictRepository), typeof(DistrictRepository));
            serviceCollection.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            serviceCollection.AddScoped(typeof(IExternalUserRepository), typeof(ExternalUserRepository));
            serviceCollection.AddScoped(typeof(IPortalNewRepository), typeof(PortalNewRepository));
            serviceCollection.AddScoped(typeof(IUserSuggestionRepository), typeof(UserSuggestionRepository));
            serviceCollection.AddScoped(typeof(IExternalLinkRepository), typeof(ExternalLinkRepository));

            //Intranet
            serviceCollection.AddScoped(typeof(ISurveyRepository), typeof(SurveyRepository));
            serviceCollection.AddScoped(typeof(ISurveyItemRepository), typeof(SurveyItemRepository));
            serviceCollection.AddScoped(typeof(IQuestionRepository) , typeof(QuestionRepository));
            serviceCollection.AddScoped(typeof(IAnswerRepository), typeof(AnswerRepository));
            serviceCollection.AddScoped(typeof(ISurveyUserRepository), typeof(SurveyUserRepository));
            serviceCollection.AddScoped(typeof(IAnswerByUserRepository), typeof(AnswerByUserRepository));
            serviceCollection.AddScoped(typeof(IAcademicSummariesRepository), typeof(AcademicSummariesRepository));
            serviceCollection.AddScoped(typeof(IForumRepository), typeof(ForumRepository));
            serviceCollection.AddScoped(typeof(IForumCareerRepository), typeof(ForumCareerRepository));
            serviceCollection.AddScoped(typeof(ITopicRepository), typeof(TopicRepository));
            serviceCollection.AddScoped(typeof(IPostRepository), typeof(PostRepository));
            serviceCollection.AddScoped(typeof(IEventRepository), typeof(EventRepository));
            serviceCollection.AddScoped(typeof(IEventTypeRepository), typeof(EventTypeRepository));
            serviceCollection.AddScoped(typeof(IEventRoleRepository), typeof(EventRoleRepository));
            serviceCollection.AddScoped(typeof(IEventCareerRepository), typeof(EventCareerRepository));
            serviceCollection.AddScoped(typeof(IUserEventRepository), typeof(UserEventRepository));
            serviceCollection.AddScoped(typeof(IEventFileRepository), typeof(EventFileRepository));
            serviceCollection.AddScoped(typeof(IEventCertificationRepository), typeof(EventCertificationRepository));
            serviceCollection.AddScoped(typeof(IGradeReportRepository), typeof(GradeReportRepository));
            serviceCollection.AddScoped(typeof(IUniversityAuthorityRepository), typeof(UniversityAuthorityRepository));
            serviceCollection.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));

            //JobExchange
            serviceCollection.AddScoped(typeof(ICoordinatorCareerRepository), typeof(CoordinatorCareerRepository));
            serviceCollection.AddScoped(typeof(ICompanyRepository), typeof(CompanyRepository));
            serviceCollection.AddScoped(typeof(IEmployeeSurveyRepository), typeof(EmployeeSurveyRepository));
            serviceCollection.AddScoped(typeof(IStudentExperienceRepository), typeof(StudentExperienceRepository));
            serviceCollection.AddScoped(typeof(IJobOfferCareerRepository), typeof(JobOfferCareerRepository));
            serviceCollection.AddScoped(typeof(IJobOfferRepository), typeof(JobOfferRepository));
            serviceCollection.AddScoped(typeof(IJobOfferAbilityRepository), typeof(JobOfferAbilityRepository));
            serviceCollection.AddScoped(typeof(IJobOfferLanguageRepository), typeof(JobOfferLanguageRepository));
            serviceCollection.AddScoped(typeof(IJobOfferApplicationRepository), typeof(JobOfferApplicationRepository));
            serviceCollection.AddScoped(typeof(ICurriculumVitaeRepository), typeof(CurriculumVitaeRepository));
            serviceCollection.AddScoped(typeof(IAgreementFormatRepository), typeof(AgreementFormatRepository));
            serviceCollection.AddScoped(typeof(IAgreementTemplateRepository), typeof(AgreementTemplateRepository));

            serviceCollection.AddScoped(typeof(IStudentAcademicEducationRepository), typeof(StudentAcademicEducationRepository));
            serviceCollection.AddScoped(typeof(IStudentCertificateRepository), typeof(StudentCertificateRepository));
            serviceCollection.AddScoped(typeof(IStudentAbilityRepository), typeof(StudentAbilityRepository));
            serviceCollection.AddScoped(typeof(IStudentLanguageRepository), typeof(StudentLanguageRepository));
            serviceCollection.AddScoped(typeof(ILanguageRepository), typeof(LanguageRepository));
            serviceCollection.AddScoped(typeof(IAbilityRepository), typeof(AbilityRepository));
            serviceCollection.AddScoped(typeof(IIncubationCallRepository), typeof(IncubationCallRepository));
            serviceCollection.AddScoped(typeof(ISectorRepository), typeof(SectorRepository));
            serviceCollection.AddScoped(typeof(IChannelContactRepository), typeof(ChannelContactRepository));
            serviceCollection.AddScoped(typeof(ISedeRepository), typeof(SedeRepository));
            serviceCollection.AddScoped(typeof(IImageCompanyRepository), typeof(ImageCompanyRepository));
            serviceCollection.AddScoped(typeof(IAgreementRepository), typeof(AgreementRepository));
            serviceCollection.AddScoped(typeof(IInternshipRequestRepository), typeof(InternshipRequestRepository));
            serviceCollection.AddScoped(typeof(ICompanySizeRepository), typeof(CompanySizeRepository));
            serviceCollection.AddScoped(typeof(ICompanyTypeRepository), typeof(CompanyTypeRepository));
            serviceCollection.AddScoped(typeof(IEconomicActivityRepository), typeof(EconomicActivityRepository));
            serviceCollection.AddScoped(typeof(IDidacticalMaterialRepository), typeof(DidacticalMaterialRepository));
            serviceCollection.AddScoped(typeof(IDidacticalMaterialFileRepository), typeof(DidacticalMaterialFileRepository));
            serviceCollection.AddScoped(typeof(IEconomicActivitySectionRepository), typeof(EconomicActivitySectionRepository));
            serviceCollection.AddScoped(typeof(IEconomicActivityDivisionRepository), typeof(EconomicActivityDivisionRepository));
            serviceCollection.AddScoped(typeof(IStudentComplementaryStudyRepository), typeof(StudentComplementaryStudyRepository));
            serviceCollection.AddScoped(typeof(IFavoriteCompanyRepository), typeof(FavoriteCompanyRepository));
            serviceCollection.AddScoped(typeof(IStudentGraduatedSurveyRepository), typeof(StudentGraduatedSurveyRepository));

            serviceCollection.AddScoped(typeof(IWorkInteractionCommunicationRepository), typeof(WorkInteractionCommunicationRepository));
            // Teacher Management
            serviceCollection.AddScoped(typeof(ITeacherDedicationRepository), typeof(TeacherDedicationRepository));
            serviceCollection.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));

            // Enrollment
            serviceCollection.AddScoped(typeof(IPostulantRepository), typeof(PostulantRepository));
            serviceCollection.AddScoped(typeof(ISectionRepository), typeof(SectionRepository));

            //Laurassia
            serviceCollection.AddScoped(typeof(IChatRepository), typeof(ChatRepository));
            serviceCollection.AddScoped(typeof(IMessageRepository), typeof(MessageRepository));
            serviceCollection.AddScoped(typeof(IRecordRepository), typeof(RecordRepository));

            serviceCollection.AddScoped(typeof(ITutoringAnnouncementRepository), typeof(TutoringAnnouncementRepository));
            serviceCollection.AddScoped(typeof(ITutoringAnnouncementRoleRepository), typeof(TutoringAnnouncementRoleRepository));
            serviceCollection.AddScoped(typeof(ITutoringAnnouncementCareerRepository), typeof(TutoringAnnouncementCareerRepository));


        }
        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            //Generals
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IDependencyService, DependencyService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<IUserRoleService, UserRoleService>();
            serviceCollection.AddTransient<IRoleService, RoleService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IAcademicProgramService, AcademicProgramService>();
            serviceCollection.AddTransient<IDepartmentService, DepartmentService>();
            serviceCollection.AddTransient<IProvinceService, ProvinceService>();
            serviceCollection.AddTransient<IDistrictService, DistrictService>();
            serviceCollection.AddTransient<IConfigurationService, ConfigurationService>();
            serviceCollection.AddTransient<IExternalUserService, ExternalUserService>();
            serviceCollection.AddTransient<IPortalNewService, PortalNewService>();
            serviceCollection.AddTransient<IUserSuggestionService, UserSuggestionService>();
            serviceCollection.AddTransient<IExternalLinkService, ExternalLinkService>();

            //Degree
            serviceCollection.AddTransient<IRegistryPatternService, RegistryPatternService>();

            //Intranet
            serviceCollection.AddTransient<ISurveyService, SurveyService>();
            serviceCollection.AddTransient<ISurveyItemService, SurveyItemService>();
            serviceCollection.AddTransient<IQuestionService , QuestionService>();
            serviceCollection.AddTransient<IAnswerService , AnswerService>();
            serviceCollection.AddTransient<IAnswerByUserService, AnswerByUserService>();
            serviceCollection.AddTransient<ISurveyUserService , SurveyUserService>();
            serviceCollection.AddTransient<IAcademicSummariesService, AcademicSummariesService>();
            serviceCollection.AddTransient<IForumService, ForumService>();
            serviceCollection.AddTransient<IForumCareerService, ForumCareerService>();
            serviceCollection.AddTransient<ITopicService, TopicService>();
            serviceCollection.AddTransient<IPostService, PostService>();
            serviceCollection.AddTransient<IEventService, EventService>();
            serviceCollection.AddTransient<IEventTypeService, EventTypeService>();
            serviceCollection.AddTransient<IEventRoleService, EventRoleService>();
            serviceCollection.AddTransient<IEventCareerService, EventCareerService>();
            serviceCollection.AddTransient<IUserEventService, UserEventService>();
            serviceCollection.AddTransient<IEventFileService, EventFileService>();
            serviceCollection.AddTransient<IEventCertificationService, EventCertificationService>();
            serviceCollection.AddTransient<IGradeReportService, GradeReportService>();
            serviceCollection.AddTransient<IUniversityAuthorityService, UniversityAuthorityService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();

            //JobExchange
            serviceCollection.AddTransient<ICoordinatorCareerService, CoordinatorCareerService>();
            serviceCollection.AddTransient<ICompanyService, CompanyService>();
            serviceCollection.AddTransient<IEmployeeSurveyService, EmployeeSurveyService>();
            serviceCollection.AddTransient<IStudentExperienceService, StudentExperienceService>();
            serviceCollection.AddTransient<IJobOfferCareerService, JobOfferCareerService>();
            serviceCollection.AddTransient<IJobOfferService, JobOfferService>();
            serviceCollection.AddTransient<IJobOfferAbilityService, JobOfferAbilityService>();
            serviceCollection.AddTransient<IJobOfferLanguageService, JobOfferLanguageService>();
            serviceCollection.AddTransient<IJobOfferApplicationService, JobOfferApplicationService>();
            serviceCollection.AddTransient<ICurriculumVitaeService, CurriculumVitaeService>();
            serviceCollection.AddTransient<IAgreementFormatService, AgreementFormatService>();
            serviceCollection.AddTransient<IAgreementTemplateService, AgreementTemplateService>();

            serviceCollection.AddTransient<IStudentAcademicEducationService, StudentAcademicEducationService>();
            serviceCollection.AddTransient<IStudentCertificateService, StudentCertificateService>();
            serviceCollection.AddTransient<IStudentAbilityService, StudentAbilityService>();
            serviceCollection.AddTransient<IStudentLanguageService, StudentLanguageService>();
            serviceCollection.AddTransient<ILanguageService, LanguageService>();
            serviceCollection.AddTransient<IAbilityService, AbilityService>();

            serviceCollection.AddTransient<IIncubationCallService, IncubationCallService>();
            serviceCollection.AddTransient<ISectorService, SectorService>();
            serviceCollection.AddTransient<IChannelContactService, ChannelContactService>();
            serviceCollection.AddTransient<ISedeService, SedeService>();
            serviceCollection.AddTransient<IImageCompanyService, ImageCompanyService>();
            serviceCollection.AddTransient<IAgreementService, AgreementService>();
            serviceCollection.AddTransient<IInternshipRequestService, InternshipRequestService>();
            serviceCollection.AddTransient<ICompanyTypeService, CompanyTypeService>();
            serviceCollection.AddTransient<ICompanySizeService, CompanySizeService>();
            serviceCollection.AddTransient<IEconomicActivityService, EconomicActivityService>();
            serviceCollection.AddTransient<IDidacticalMaterialService, DidacticalMaterialService>();
            serviceCollection.AddTransient<IDidacticalMaterialFileService, DidacticalMaterialFileService>();
            serviceCollection.AddTransient<IEconomicActivitySectionService, EconomicActivitySectionService>();
            serviceCollection.AddTransient<IEconomicActivityDivisionService, EconomicActivityDivisionService>();
            serviceCollection.AddTransient<IStudentComplementaryStudyService, StudentComplementaryStudyService>();
            serviceCollection.AddTransient<IFavoriteCompanyService, FavoriteCompanyService>();
            serviceCollection.AddTransient<IStudentGraduatedSurveyService, StudentGraduatedSurveyService>();

            serviceCollection.AddTransient<IWorkInteractionCommunicationService, WorkInteractionCommunicationService>();

            //Teacher Management
            serviceCollection.AddTransient<ITeacherService, TeacherService>();
            serviceCollection.AddTransient<ITeacherDedicationService, TeacherDedicationService>();

            // Enrollment
            serviceCollection.AddTransient<IPostulantService, PostulantService>();
            serviceCollection.AddTransient<ISectionService, SectionService>();

            //Laurassia
            serviceCollection.AddTransient<IChatService, ChatService>();
            serviceCollection.AddTransient<IMessageService, MessageService>();
            serviceCollection.AddTransient<IRecordService, RecordService>();


            serviceCollection.AddTransient<ITutoringAnnouncementService, TutoringAnnouncementService>();
            serviceCollection.AddTransient<ITutoringAnnouncementRoleService, TutoringAnnouncementRoleService>();
            serviceCollection.AddTransient<ITutoringAnnouncementCareerService, TutoringAnnouncementCareerService>();

        }

        private static string GetDataConnectionStringFromConfig(IConfiguration configuration)
        {
            //return new DatabaseConfiguration().GetDataConnectionString();

            switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
            {
                case ConstantHelpers.DATABASES.MYSQL:
                    return configuration.GetConnectionString("MySqlDefaultConnection");
                case ConstantHelpers.DATABASES.SQL:
                    return configuration.GetConnectionString("SqlDefaultConnection");
                default:
                    return configuration.GetConnectionString("MySqlDefaultConnection");
            }
        }
    }
}
