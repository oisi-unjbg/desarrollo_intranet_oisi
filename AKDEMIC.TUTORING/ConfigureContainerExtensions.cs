using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Factories;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Server.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Server.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.Server.Implementations;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Implementations;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.TUTORING
{
    public static class ConfigureContainerExtensions
    {
        public static void AddRepository(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        }

        public static void AddScopedServices(this IServiceCollection serviceCollection)
        {
            // General
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IDepartmentRepository), typeof(DepartmentRepository));
            serviceCollection.AddScoped(typeof(IProvinceRepository), typeof(ProvinceRepository));
            serviceCollection.AddScoped(typeof(IDistrictRepository), typeof(DistrictRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            serviceCollection.AddScoped(typeof(ICampusRepository), typeof(CampusRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            serviceCollection.AddScoped(typeof(IBuildingRepository), typeof(BuildingRepository));
            serviceCollection.AddScoped(typeof(IClassroomRepository), typeof(ClassroomRepository));
            serviceCollection.AddScoped(typeof(IUserRoleRepository), typeof(UserRoleRepository));
            serviceCollection.AddScoped(typeof(INotificationRepository), typeof(NotificationRepository));
            serviceCollection.AddScoped(typeof(IUserNotificationRepository), typeof(UserNotificationRepository));

            // Intranet
            serviceCollection.AddScoped(typeof(IClassRepository), typeof(ClassRepository));
            serviceCollection.AddScoped(typeof(IAcademicHistoryDocumentRepository), typeof(AcademicHistoryDocumentRepository));
            serviceCollection.AddScoped(typeof(IStudentInformationRepository), typeof(StudentInformationRepository));
            serviceCollection.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            serviceCollection.AddScoped(typeof(IAcademicSummariesRepository), typeof(AcademicSummariesRepository));
            serviceCollection.AddScoped(typeof(ICurriculumRepository), typeof(CurriculumRepository));
            serviceCollection.AddScoped(typeof(IClassScheduleRepository), typeof(ClassScheduleRepository));
            serviceCollection.AddScoped(typeof(IGradeRepository), typeof(GradeRepository));
            serviceCollection.AddScoped(typeof(IClassStudentRepository), typeof(ClassStudentRepository));

            // Tutoring
            serviceCollection.AddScoped(typeof(ITutorRepository), typeof(TutorRepository));
            serviceCollection.AddScoped(typeof(ITutoringStudentRepository), typeof(TutoringStudentRepository));
            serviceCollection.AddScoped(typeof(ITutoringAnnouncementRepository), typeof(TutoringAnnouncementRepository));
            serviceCollection.AddScoped(typeof(ITutoringCoordinatorRepository), typeof(TutoringCoordinatorRepository));
            serviceCollection.AddScoped(typeof(ITutorTutoringStudentRepository), typeof(TutorTutoringStudentRepository));
            serviceCollection.AddScoped(typeof(ITutoringAnnouncementRoleRepository), typeof(TutoringAnnouncementRoleRepository));
            serviceCollection.AddScoped(typeof(ITutoringAnnouncementCareerRepository), typeof(TutoringAnnouncementCareerRepository));
            serviceCollection.AddScoped(typeof(ITutoringSessionRepository), typeof(TutoringSessionRepository));
            serviceCollection.AddScoped(typeof(ITutoringSessionStudentRepository), typeof(TutoringSessionStudentRepository));
            serviceCollection.AddScoped(typeof(ITutoringProblemRepository), typeof(TutoringProblemRepository));
            serviceCollection.AddScoped(typeof(ITutoringProblemFileRepository), typeof(TutoringProblemFileRepository));
            serviceCollection.AddScoped(typeof(ITutoringSessionProblemRepository), typeof(TutoringSessionProblemRepository));
            serviceCollection.AddScoped(typeof(ISupportOfficeUserRepository), typeof(SupportOfficeUserRepository));
            serviceCollection.AddScoped(typeof(ISupportOfficeRepository), typeof(SupportOfficeRepository));
            serviceCollection.AddScoped(typeof(ITutoringSuggestionRepository), typeof(TutoringSuggestionRepository));
            serviceCollection.AddScoped(typeof(ITutoringPlanRepository), typeof(TutoringPlanRepository));
            serviceCollection.AddScoped(typeof(ITutoringPlanHistoryRepository), typeof(TutoringPlanHistoryRepository));
            serviceCollection.AddScoped(typeof(ITutoringMessageRepository), typeof(TutoringMessageRepository));
            serviceCollection.AddScoped(typeof(ITutoringAttendanceRepository), typeof(TutoringAttendanceRepository));
            serviceCollection.AddScoped(typeof(ITutoringAttendanceProblemRepository), typeof(TutoringAttendanceProblemRepository));
            serviceCollection.AddScoped(typeof(IHistoryReferredTutoringStudentRepository), typeof(HistoryReferredTutoringStudentRepository));
            serviceCollection.AddScoped(typeof(ITutorWorkingPlanRepository), typeof(TutorWorkingPlanRepository));

            serviceCollection.AddScoped(typeof(IForumRepository), typeof(ForumRepository));
            serviceCollection.AddScoped(typeof(ITopicRepository), typeof(TopicRepository));
            serviceCollection.AddScoped(typeof(IPostRepository), typeof(PostRepository));
            serviceCollection.AddScoped(typeof(ITutoringFacultyCoordinatorRepository), typeof(TutoringFacultyCoordinatorRepository));

            // Scale
            serviceCollection.AddScoped(typeof(IAcademicDepartmentRepository), typeof(AcademicDepartmentRepository));

            // Teacher Management
            serviceCollection.AddScoped(typeof(REPOSITORY.Repositories.Generals.Interfaces.ITeacherRepository), typeof(REPOSITORY.Repositories.Generals.Implementations.TeacherRepository));

            //Enrollment
            serviceCollection.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            serviceCollection.AddScoped(typeof(IStudentSectionRepository), typeof(StudentSectionRepository));

            serviceCollection.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));

            serviceCollection.AddScoped(typeof(IGeneralLinkRepository), typeof(GeneralLinkRepository));
            serviceCollection.AddScoped(typeof(IEnrollmentTurnRepository), typeof(EnrollmentTurnRepository));
        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            // General
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IDepartmentService, DepartmentService>();
            serviceCollection.AddTransient<IProvinceService, ProvinceService>();
            serviceCollection.AddTransient<IDistrictService, DistrictService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IRoleService, RoleService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();
            serviceCollection.AddTransient<IBuildingService, BuildingService>();
            serviceCollection.AddTransient<ICampusService, CampusService>();
            serviceCollection.AddTransient<IClassroomService, ClassroomService>();
            serviceCollection.AddTransient<IUserRoleService, UserRoleService>();
            serviceCollection.AddTransient<INotificationService, NotificationService>();
            serviceCollection.AddTransient<IUserNotificationService, UserNotificationService>();

            // Intranet
            serviceCollection.AddTransient<IClassService, ClassService>();
            serviceCollection.AddTransient<IAcademicHistoryDocumentService, AcademicHistoryDocumentService>();
            serviceCollection.AddTransient<IStudentInformationService, StudentInformationService>();
            serviceCollection.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            serviceCollection.AddTransient<IAcademicSummariesService, AcademicSummariesService>();
            serviceCollection.AddTransient<ICurriculumService, CurriculumService>();
            serviceCollection.AddTransient<IClassScheduleService, ClassScheduleService>();
            serviceCollection.AddTransient<IGradeService, GradeService>();
            serviceCollection.AddTransient<IClassStudentService, ClassStudentService>();

            // Tutoring
            serviceCollection.AddTransient<ITutorService, TutorService>();
            serviceCollection.AddTransient<ITutoringStudentService, TutoringStudentService>();
            serviceCollection.AddTransient<ITutoringAnnouncementService, TutoringAnnouncementService>();
            serviceCollection.AddTransient<ITutoringCoordinatorService, TutoringCoordinatorService>();
            serviceCollection.AddTransient<ITutoringAnnouncementCareerService, TutoringAnnouncementCareerService>();
            serviceCollection.AddTransient<ITutoringAnnouncementRoleService, TutoringAnnouncementRoleService>();
            serviceCollection.AddTransient<ITutorTutoringStudentService, TutorTutoringStudentService>();
            serviceCollection.AddTransient<ITutoringSessionService, TutoringSessionService>();
            serviceCollection.AddTransient<ITutoringSessionStudentService, TutoringSessionStudentService>();
            serviceCollection.AddTransient<ITutoringProblemService, TutoringProblemService>();
            serviceCollection.AddTransient<ITutoringProblemFileService, TutoringProblemFileService>();
            serviceCollection.AddTransient<ITutoringSessionProblemService, TutoringSessionProblemService>();
            serviceCollection.AddTransient<ISupportOfficeService, SupportOfficeService>();
            serviceCollection.AddTransient<ISupportOfficeUserService, SupportOfficeUserService>();
            serviceCollection.AddTransient<ITutoringSessionProblemService, TutoringSessionProblemService>();
            serviceCollection.AddTransient<ITutoringSuggestionService, TutoringSuggestionService>();
            serviceCollection.AddTransient<ITutoringPlanService, TutoringPlanService>();
            serviceCollection.AddTransient<ITutoringPlanHistoryService, TutoringPlanHistoryService>();
            serviceCollection.AddTransient<ITutoringMessageService, TutoringMessageService>();
            serviceCollection.AddTransient<ITutoringAttendanceService, TutoringAttendanceService>();
            serviceCollection.AddTransient<ITutoringAttendanceProblemService, TutoringAttendanceProblemService>();
            serviceCollection.AddTransient<IForumService, ForumService>();
            serviceCollection.AddTransient<ITopicService, TopicService>();
            serviceCollection.AddTransient<IPostService, PostService>();
            serviceCollection.AddTransient<IHistoryReferredTutoringStudentService, HistoryReferredTutoringStudentService>();
            serviceCollection.AddTransient<ITutorWorkingPlanService,TutorWorkingPlanService>();

            serviceCollection.AddTransient<IDataTablesService, DataTablesService>();
            serviceCollection.AddTransient<ISelect2Service, Select2Service>();

            serviceCollection.AddTransient<ITutoringFacultyCoordinatorService, TutoringFacultyCoordinatorService>();

            //Scale
            serviceCollection.AddTransient<IAcademicDepartmentService, AcademicDepartmentService>();

            //Enrollment
            serviceCollection.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            serviceCollection.AddTransient<IStudentSectionService, StudentSectionService>();
            serviceCollection.AddTransient<IEnrollmentTurnService, EnrollmentTurnService>();

            // Teacher Management
            serviceCollection.AddTransient<SERVICE.Services.Generals.Interfaces.ITeacherService, SERVICE.Services.Generals.Implementations.TeacherService>();

            serviceCollection.AddTransient<IConfigurationService, ConfigurationService>();

            serviceCollection.AddTransient<IGeneralLinkService, GeneralLinkService>();
        }

        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.RemoveCollection<IHtmlGenerator, DefaultHtmlGenerator>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<AKDEMIC.TUTORING.Services.Email.IEmailSender, AKDEMIC.TUTORING.Services.Email.EmailSender>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<IHtmlGenerator, CustomHtmlGenerator>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddScoped<IViewRenderService, ViewRenderService>();
            services.AddTransient<IDataTablesService, DataTablesService>();
        }
    }
}
