using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.AcademicExchange.Implementations;
using AKDEMIC.REPOSITORY.Repositories.AcademicExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Admission.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Degree.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Degree.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Evaluation.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Evaluation.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Indicators.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Indicators.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.AcademicExchange.Implementations;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Implementations;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Evaluation.Implementations;
using AKDEMIC.SERVICE.Services.Evaluation.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Indicators.Implementations;
using AKDEMIC.SERVICE.Services.Indicators.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.INDICATORS
{
    public static class ConfigureContainerExtensions
    {
        public static void AddRepository(this IServiceCollection serviceCollection)
        {
            // General
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(ICountryRepository), typeof(CountryRepository));

            // Teacher Management
            serviceCollection.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            serviceCollection.AddScoped(typeof(ITeacherDedicationRepository), typeof(TeacherDedicationRepository));

            // Enrollment
            serviceCollection.AddScoped(typeof(IPostulantRepository), typeof(PostulantRepository));

            serviceCollection.AddScoped(typeof(IFacultyRepository) , typeof(FacultyRepository));
            serviceCollection.AddScoped(typeof(ICurriculumRepository), typeof(CurriculumRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));

            serviceCollection.AddScoped(typeof(IVacantRepository), typeof(VacantRepository));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(IApplicationTermRepository), typeof(ApplicationTermRepository));
            serviceCollection.AddScoped(typeof(IStudentSectionRepository), typeof(StudentSectionRepository));

            //Intranet
            serviceCollection.AddScoped(typeof(IAcademicSummariesRepository), typeof(AcademicSummariesRepository));
            serviceCollection.AddScoped(typeof(IAcademicHistoryRepository), typeof(AcademicHistoryRepository));

            //Investigation
            serviceCollection.AddScoped(typeof(IProjectRepository), typeof(ProjectRepository));

            //AcademicExchange 
            serviceCollection.AddScoped(typeof(IAcademicAgreementRepository), typeof(AcademicAgreementRepository));
            serviceCollection.AddScoped(typeof(IPostulationRepository), typeof(PostulationRepository));

            //Degree
            serviceCollection.AddScoped(typeof(IRegistryPatternRepository), typeof(RegistryPatternRepository));

            //Scale
            serviceCollection.AddScoped(typeof(IWorkerDinaRepository), typeof(WorkerDinaRepository));

            serviceCollection.AddScoped(typeof(IResearchPerYearRepository), typeof(ResearchPerYearRepository));

        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            // General
            serviceCollection.AddTransient<IAcademicProgramService, AcademicProgramService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<ICountryService, CountryService>();

            // Teacher Management
            serviceCollection.AddTransient<ITeacherService, TeacherService>();
            serviceCollection.AddTransient<ITeacherDedicationService, TeacherDedicationService>();

            // Enrollment
            serviceCollection.AddTransient<IPostulantService, PostulantService>();
            serviceCollection.AddTransient<IVacantService, VacantService>();
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<IStudentSectionService, StudentSectionService>();

            serviceCollection.AddTransient<IApplicationTermService, ApplicationTermService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();
            serviceCollection.AddTransient<ICurriculumService, CurriculumService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();

            //Intranet
            serviceCollection.AddTransient<IAcademicSummariesService, AcademicSummariesService>();
            serviceCollection.AddTransient<IAcademicHistoryService, AcademicHistoryService>();

            //Investigation
            serviceCollection.AddTransient<IProjectService, ProjectService>();

            //AcademicExchange
            serviceCollection.AddTransient<IAcademicAgreementService, AcademicAgreementService>();
            serviceCollection.AddTransient<IPostulationService, PostulationService>();

            //Degree
            serviceCollection.AddTransient<IRegistryPatternService, RegistryPatternService>();

            //Scale
            serviceCollection.AddTransient<IWorkerDinaService, WorkerDinaService>();

            serviceCollection.AddTransient<IResearchPerYearService, ResearchPerYearService>();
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
