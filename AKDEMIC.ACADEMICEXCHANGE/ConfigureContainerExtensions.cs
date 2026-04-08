
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.AcademicExchange.Implementations;
using AKDEMIC.REPOSITORY.Repositories.AcademicExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Admission.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.AcademicExchange.Implementations;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.ACADEMICEXCHANGE
{
    public static class ConfigureContainerExtensions
    {
        public static void AddRepository(this IServiceCollection serviceCollection)
        {

            // Base
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddTransient<IDataTablesService, DataTablesService>();
            serviceCollection.AddTransient<ISelect2Service, Select2Service>();

            serviceCollection.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            serviceCollection.AddScoped(typeof(IAcademicAgreementRepository), typeof(AcademicAgreementRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            serviceCollection.AddScoped(typeof(IQuestionnaireRepository), typeof(QuestionnaireRepository));
            serviceCollection.AddScoped(typeof(IPostulationRepository), typeof(PostulationRepository));
            serviceCollection.AddScoped(typeof(IQuestionnaireSectionRepository), typeof(QuestionnaireSectionRepository));
            serviceCollection.AddScoped(typeof(IQuestionnaireQuestionRepository), typeof(QuestionnaireQuestionRepository));
            serviceCollection.AddScoped(typeof(IQuestionnaireAnswerRepository), typeof(QuestionnaireAnswerRepository));
            serviceCollection.AddScoped(typeof(IQuestionnaireAnswerByUserRepository), typeof(QuestionnaireAnswerByUserRepository));
            serviceCollection.AddScoped(typeof(IPostulationRepository), typeof(PostulationRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(IGalleryRepository), typeof(GalleryRepository));
            serviceCollection.AddScoped(typeof(ILivingCostRepository), typeof(LivingCostRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(IScholarshipRepository), typeof(ScholarshipRepository));
            serviceCollection.AddScoped(typeof(IScholarshipFileRepository), typeof(ScholarshipFileRepository));
            serviceCollection.AddScoped(typeof(IAcademicSummariesRepository), typeof(AcademicSummariesRepository));
            serviceCollection.AddScoped(typeof(IPostulationFileRepository), typeof(PostulationFileRepository));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(IPostulationInformationRepository), typeof(PostulationInformationRepository));
            serviceCollection.AddScoped(typeof(IAcademicExchangeNewsRepository), typeof(AcademicExchangeNewsRepository));
            serviceCollection.AddScoped(typeof(IAcademicAgreementTypeRepository), typeof(AcademicAgreementTypeRepository));
            serviceCollection.AddScoped(typeof(IAgreementTypeRepository), typeof(AgreementTypeRepository));
            serviceCollection.AddScoped(typeof(IAeContactMessageRepository), typeof(AeContactMessageRepository));

            //admision
            serviceCollection.AddScoped(typeof(IAdmissionTypeRepository), typeof(AdmissionTypeRepository));
            serviceCollection.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            serviceCollection.AddScoped(typeof(ICurriculumRepository), typeof(CurriculumRepository));
        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IConfigurationService, ConfigurationService>();
            serviceCollection.AddTransient<IAcademicAgreementService, AcademicAgreementService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();
            serviceCollection.AddTransient<IQuestionnaireService, QuestionnaireService>();
            serviceCollection.AddTransient<IPostulationService, PostulationService>();
            serviceCollection.AddTransient<IQuestionnaireSectionService, QuestionnaireSectionService>();
            serviceCollection.AddTransient<IQuestionnaireQuestionService, QuestionnaireQuestionService>();
            serviceCollection.AddTransient<IQuestionnaireAnswerService, QuestionnaireAnswerService>();
            serviceCollection.AddTransient<IQuestionnaireAnswerByUserService, QuestionnaireAnswerByUserService>();
            serviceCollection.AddTransient<IPostulationService, PostulationService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<ILivingCostService, LivingCostService>();
            serviceCollection.AddTransient<IGalleryService, GalleryService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<IScholarshipService, ScholarshipService>();
            serviceCollection.AddTransient<IScholarshipFileService, ScholarshipFileService>();
            serviceCollection.AddTransient<IAcademicSummariesService, AcademicSummariesService>();
            serviceCollection.AddTransient<IPostulationFileService, PostulationFileService>();
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<IPostulationInformationService, PostulationInformationService>();
            serviceCollection.AddTransient<IAcademicExchangeNewsService, AcademicExchangeNewsService>();
            serviceCollection.AddTransient<IAcademicAgreementTypeService, AcademicAgreementTypeService>();
            serviceCollection.AddTransient<IAgreementTypeService, AgreementTypeService>();
            serviceCollection.AddTransient<IAeContactMessageService, AeContactMessageService>();

            //admision
            serviceCollection.AddTransient<IAdmissionTypeService, AdmissionTypeService>();
            serviceCollection.AddTransient<IAcademicProgramService, AcademicProgramService>();
            serviceCollection.AddTransient<ICurriculumService, CurriculumService>();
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
                    return string.Empty;
            }
        }

      
    }
}
