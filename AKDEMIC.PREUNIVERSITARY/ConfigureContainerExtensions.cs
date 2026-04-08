

using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Admission.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Preuniversitary.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Preuniversitary.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Implementations;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.PREUNIVERSITARY
{
    public static class ConfigureContainerExtensions
    {
        public static void AddDbContext(this IServiceCollection serviceCollection, IConfiguration configuration,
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
                        options.UseMySql(dataConnectionString ?? GetDataConnectionStringFromConfig(configuration), new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]), mySqlOptions => mySqlOptions.EnableRetryOnFailure());

                        break;
                    case ConstantHelpers.DATABASES.SQL:
                        options.UseSqlServer(dataConnectionString ?? GetDataConnectionStringFromConfig(configuration), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());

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

            // Base
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            serviceCollection.AddScoped(typeof(IPreuniversitaryGroupRepository), typeof(PreuniversitaryGroupRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryTermRepository), typeof(PreuniversitaryTermRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryUserGroupRepository), typeof(PreuniversitaryUserGroupRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryScheduleRepository), typeof(PreuniversitaryScheduleRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryCourseRepository), typeof(PreuniversitaryCourseRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryPostulantRepository), typeof(PreuniversitaryPostulantRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryTemaryRepository), typeof(PreuniversitaryTemaryRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryAssistanceRepository), typeof(PreuniversitaryAssistanceRepository));
            serviceCollection.AddScoped(typeof(IApplicationTermRepository), typeof(ApplicationTermRepository));
            serviceCollection.AddScoped(typeof(ICourseTermRepository), typeof(CourseTermRepository));
            serviceCollection.AddScoped(typeof(ITeacherSectionRepository), typeof(TeacherSectionRepository));
            serviceCollection.AddScoped(typeof(IAreaRepository), typeof(AreaRepository));
            serviceCollection.AddScoped(typeof(IClassroomRepository), typeof(ClassroomRepository));
            serviceCollection.AddScoped(typeof(ICountryRepository), typeof(CountryRepository));
            serviceCollection.AddScoped(typeof(IDepartmentRepository), typeof(DepartmentRepository));
            serviceCollection.AddScoped(typeof(IProvinceRepository), typeof(ProvinceRepository));
            serviceCollection.AddScoped(typeof(IDistrictRepository), typeof(DistrictRepository));
            serviceCollection.AddScoped(typeof(IAdmissionTypeRepository), typeof(AdmissionTypeRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            serviceCollection.AddScoped(typeof(IClassroomTypeRepository), typeof(ClassroomTypeRepository));
            serviceCollection.AddScoped(typeof(ICampusRepository), typeof(CampusRepository));
            serviceCollection.AddScoped(typeof(ICampusCareerRepository), typeof(CampusCareerRepository));
            serviceCollection.AddScoped(typeof(IBuildingRepository), typeof(BuildingRepository));
            //serviceCollection.AddScoped(typeof(ISimulationSubjectRepository), typeof(SimulationSubjectRepository));
            //serviceCollection.AddScoped(typeof(IAdmissionSubjectRepository), typeof(AdmissionSubjectRepository));
            //serviceCollection.AddScoped(typeof(ISimulationSubjectAreaRepository), typeof(SimulationSubjectAreaRepository));
            //serviceCollection.AddScoped(typeof(IAdmissionSubjectAreaRepository), typeof(AdmissionSubjectAreaRepository));
            serviceCollection.AddScoped(typeof(IProcedureRepository), typeof(ProcedureRepository));
            serviceCollection.AddScoped(typeof(ICourseTypeRepository), typeof(CourseTypeRepository));
            serviceCollection.AddScoped(typeof(ICurriculumAreaRepository), typeof(CurriculumAreaRepository));
            serviceCollection.AddScoped(typeof(IEvaluationTypeRepository), typeof(EvaluationTypeRepository));
            serviceCollection.AddScoped(typeof(ISchoolRepository), typeof(SchoolRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryChannelRepository), typeof(PreuniversitaryChannelRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryExamRepository), typeof(PreuniversitaryExamRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryExamClassroomRepository), typeof(PreuniversitaryExamClassroomRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryExamTeacherRepository), typeof(PreuniversitaryExamTeacherRepository));
            serviceCollection.AddScoped(typeof(IPreuniversitaryExamClassroomPostulantRepository), typeof(PreuniversitaryExamClassroomPostulantRepository));

            serviceCollection.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<ISelect2Service, Select2Service>();

            serviceCollection.AddTransient<IPreuniversitaryGroupService, PreuniversitaryGroupService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<ITeacherService, TeacherService>();
            serviceCollection.AddTransient<IPreuniversitaryTermService, PreuniversitaryTermService>();
            serviceCollection.AddTransient<IPreuniversitaryUserGroupService, PreuniversitaryUserGroupService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IPreuniversitaryScheduleService, PreuniversitaryScheduleService>();
            serviceCollection.AddTransient<IPreuniversitaryCourseService, PreuniversitaryCourseService>();
            serviceCollection.AddTransient<IPreuniversitaryPostulantService, PreuniversitaryPostulantService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IRoleService, RoleService>();
            serviceCollection.AddTransient<IPreuniversitaryTemaryService, PreuniversitaryTemaryService>();
            serviceCollection.AddTransient<IPreuniversitaryAssistanceService, PreuniversitaryAssistanceService>();
            serviceCollection.AddTransient<IApplicationTermService, ApplicationTermService>();
            serviceCollection.AddTransient<ICourseTermService, CourseTermService>();
            serviceCollection.AddTransient<ITeacherSectionService, TeacherSectionService>();
            serviceCollection.AddTransient<IAreaService, AreaService>();
            serviceCollection.AddTransient<IClassroomService, ClassroomService>();
            serviceCollection.AddTransient<ICountryService, CountryService>();
            serviceCollection.AddTransient<IDepartmentService, DepartmentService>();
            serviceCollection.AddTransient<IProvinceService, ProvinceService>();
            serviceCollection.AddTransient<IDistrictService, DistrictService>();
            serviceCollection.AddTransient<IAdmissionTypeService, AdmissionTypeService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();
            serviceCollection.AddTransient<IClassroomTypeService, ClassroomTypeService>();
            serviceCollection.AddTransient<ICampusService, CampusService>();
            serviceCollection.AddTransient<ICampusCareerService, CampusCareerService>();
            serviceCollection.AddTransient<IBuildingService, BuildingService>();
            //serviceCollection.AddTransient<ISimulationSubjectService, SimulationSubjectService>();
            //serviceCollection.AddTransient<IAdmissionSubjectService, AdmissionSubjectService>();
            //serviceCollection.AddTransient<ISimulationSubjectAreaService, SimulationSubjectAreaService>();
            //serviceCollection.AddTransient<IAdmissionSubjectAreaService, AdmissionSubjectAreaService>();
            serviceCollection.AddTransient<IProcedureService, ProcedureService>();
            serviceCollection.AddTransient<ICourseTypeService, CourseTypeService>();
            serviceCollection.AddTransient<ICurriculumAreaService, CurriculumAreaService>();
            serviceCollection.AddTransient<IEvaluationTypeService, EvaluationTypeService>();
            serviceCollection.AddTransient<ISchoolService, SchoolService>();
            serviceCollection.AddTransient<IPreuniversitaryChannelService, PreuniversitaryChannelService>();
            serviceCollection.AddTransient<IPreuniversitaryExamService, PreuniversitaryExamService>();
            serviceCollection.AddTransient<IPreuniversitaryExamClassroomService, PreuniversitaryExamClassroomService>();
            serviceCollection.AddTransient<IPreuniversitaryExamTeacherService, PreuniversitaryExamTeacherService>();
            serviceCollection.AddTransient<IPreuniversitaryExamClassroomPostulantService, PreuniversitaryExamClassroomPostulantService>();

            serviceCollection.AddTransient<IConfigurationService, ConfigurationService>();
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
