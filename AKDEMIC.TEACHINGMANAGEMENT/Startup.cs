using System;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Factories;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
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
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Logging;
using Microsoft.Extensions.Hosting;
using AKDEMIC.CORE.Filters;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using AKDEMIC.SERVICE.Services.Generals;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom.Models;
using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom;
using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx;
using System.Runtime.InteropServices;
using System.IO;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Implementations;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Razor;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using System.Collections.Generic;
using AKDEMIC.CORE.Handlers;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Implementations;
using AKDEMIC.REPOSITORY.Repositories.ResolutiveActs.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.ResolutiveActs.Implementations;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using AKDEMIC.SERVICE.Services.Server.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Server.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Server.Implementations;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Teams;
using AKDEMIC.CORE.Validators;

namespace AKDEMIC.TEACHINGMANAGEMENT
{
    public class Startup
    {
        private IWebHostEnvironment CurrentEnvironment { get; set; }

        public Startup(IWebHostEnvironment env, IConfiguration configuration)
        {
            Configuration = configuration;
            CurrentEnvironment = env;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.s
        public void ConfigureServices(IServiceCollection services)
        {
            #region Database

            services.AddDbContext<AkdemicContext>(options =>
            {
                /*if (CurrentEnvironment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                }*/

                switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
                {
                    case ConstantHelpers.DATABASES.MYSQL:
                        options.UseMySql(Configuration.GetConnectionString("MySqlDefaultConnection"),
                            new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]),
                            mySqlOptions => mySqlOptions.EnableRetryOnFailure());

                        break;
                    case ConstantHelpers.DATABASES.SQL:
                        //options.UseSqlServer(Configuration.GetConnectionString("MySqlDefaultConnection"), mySqlOptions => mySqlOptions.EnableRetryOnFailure());
                        options.UseSqlServer(Configuration.GetConnectionString("SqlDefaultConnection"), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());
                        break;
                }
            });

            services.AddIdentity<ApplicationUser, ApplicationRole>(setup =>
            {
                setup.Password.RequireDigit = false;
                setup.Password.RequiredLength = 5;
                setup.Password.RequireLowercase = false;
                setup.Password.RequireNonAlphanumeric = false;
                setup.Password.RequireUppercase = false;
            })
                .AddPasswordValidator<CustomPasswordValidator<ApplicationUser>>()
                .AddEntityFrameworkStores<AkdemicContext>()
                .AddDefaultTokenProviders()
                .AddTokenProvider<EmailTokenProvider<ApplicationUser>>("Default");

            #endregion

            #region Logging

            if (CurrentEnvironment.IsDevelopment())
            {
                IdentityModelEventSource.ShowPII = true;
            }

            #endregion

            #region OpenIdConnect

            if (CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = "oidc";
                    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultForbidScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignOutScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                })
                    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                    {
                        options.SlidingExpiration = true;
                        options.AccessDeniedPath = "/acceso-denegado";
                    })
                    .AddOpenIdConnect("oidc", options =>
                    {
                        options.Authority = CORE.Helpers.GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment());

                        options.RequireHttpsMetadata = false;
                        options.AuthenticationMethod = OpenIdConnectRedirectBehavior.RedirectGet;

                        options.ClientId = "teachingmanagement";
                        options.ClientSecret = "secret";
                        options.ResponseType = OpenIdConnectResponseType.Code;

                        options.Scope.Clear();
                        options.Scope.Add("openid");
                        options.Scope.Add("profile");
                        options.Scope.Add("roles");

                        // keeps id_token smaller
                        options.GetClaimsFromUserInfoEndpoint = true;
                        options.SaveTokens = true;

                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            NameClaimType = ClaimTypes.Name,
                            RoleClaimType = ClaimTypes.Role,
                        };

                        options.RemoteAuthenticationTimeout = TimeSpan.FromHours(1);
                        options.Events.OnRemoteFailure = RemoteAuthFail;
                    });

                // add automatic token management
                services.AddAccessTokenManagement();
            }

            #endregion OpenIdConnect

            #region Other

            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));
            services.Configure<ZoomCredentials>(Configuration.GetSection("ZoomCredentials"));
            services.Configure<WebExCredentials>(Configuration.GetSection("WebExCredentials"));
            services.Configure<FormOptions>(x => x.ValueCountLimit = 20480);

            #endregion

            #region Repositories / Services

            // DocumentaryProcedure
            services.AddScoped(typeof(IDependencyRepository), typeof(DependencyRepository));
            services.AddTransient<IDependencyService, DependencyService>();

            // General
            services.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            services.AddTransient<IAcademicProgramService, AcademicProgramService>();
            services.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            services.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            services.AddTransient<IUserService, UserService>();
            services.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            services.AddTransient<ITermService, TermService>();
            services.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            services.AddTransient<ICareerService, CareerService>();
            services.AddScoped(typeof(ICountryRepository), typeof(CountryRepository));
            services.AddTransient<ICountryService, CountryService>();
            services.AddScoped(typeof(IPositionRepository), typeof(PositionRepository));
            services.AddTransient<IPositionService, PositionService>();
            services.AddScoped(typeof(IContractRepository), typeof(ContractRepository));
            services.AddTransient<IContractService, ContractService>();
            services.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            services.AddTransient<IRoleService, RoleService>();
            services.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            services.AddTransient<IConfigurationService, ConfigurationService>();
            services.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            services.AddTransient<ICareerService, CareerService>();
            services.AddScoped(typeof(ICampusRepository), typeof(CampusRepository));
            services.AddTransient<ICampusService, CampusService>();
            services.AddScoped(typeof(ITeacherInformationRepository), typeof(TeacherInformationRepository));
            services.AddTransient<ITeacherInformationService, TeacherInformationService>();
            services.AddScoped(typeof(IUserDependencyRepository), typeof(UserDependencyRepository));
            services.AddTransient<IUserDependencyService, UserDependencyService>();
            services.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            services.AddTransient<IStudentService, StudentService>();
            services.AddScoped(typeof(IUserAnnouncementRepository), typeof(UserAnnouncementRepository));
            services.AddTransient<IUserAnnouncementService, UserAnnouncementService>();
            services.AddScoped(typeof(IBeginningAnnouncementRepository), typeof(BeginningAnnouncementRepository));
            services.AddTransient<IBeginningAnnouncementService, BeginningAnnouncementService>();
            services.AddScoped(typeof(ICareerAccreditationRepository), typeof(CareerAccreditationRepository));
            services.AddTransient<ICareerAccreditationService, CareerAccreditationService>();
            services.AddScoped(typeof(ICareerLicensureRepository), typeof(CareerLicensureRepository));
            services.AddTransient<ICareerLicensureService, CareerLicensureService>();

            // Teacher Management 
            services.AddScoped(typeof(IActivityRepository), typeof(ActivityRepository));
            services.AddTransient<IActivityService, ActivityService>();
            services.AddScoped(typeof(IAcademicSecretaryRepository), typeof(AcademicSecretaryRepository));
            services.AddTransient<IAcademicSecretaryService, AcademicSecretaryService>();
            services.AddScoped(typeof(ICourseComponentRepository), typeof(CourseComponentRepository));
            services.AddTransient<ICourseComponentService, CourseComponentService>();
            services.AddScoped(typeof(ICourseSyllabusRepository), typeof(CourseSyllabusRepository));
            services.AddTransient<ICourseSyllabusService, CourseSyllabusService>();
            services.AddScoped(typeof(ICourseUnitRepository), typeof(CourseUnitRepository));
            services.AddTransient<ICourseUnitService, CourseUnitService>();
            services.AddScoped(typeof(ICourseTypeRepository), typeof(CourseTypeRepository));
            services.AddTransient<ICourseTypeService, CourseTypeService>();
            services.AddScoped(typeof(IDigitalResourceRepository), typeof(DigitalResourceRepository));
            services.AddTransient<IDigitalResourceService, DigitalResourceService>();
            services.AddScoped(typeof(IDigitalDocumentRepository), typeof(DigitalDocumentRepository));
            services.AddTransient<IDigitalDocumentService, DigitalDocumentService>();
            services.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            services.AddTransient<ITeacherService, TeacherService>();
            services.AddScoped(typeof(ITermInformRepository), typeof(TermInformRepository));
            services.AddTransient<ITermInformService, TermInformService>();
            services.AddScoped(typeof(ITeacherDedicationRepository), typeof(TeacherDedicationRepository));
            services.AddTransient<ITeacherDedicationService, TeacherDedicationService>();
            services.AddScoped(typeof(ITeacherExperienceRepository), typeof(TeacherExperienceRepository));
            services.AddTransient<ITeacherExperienceService, TeacherExperienceService>();
            services.AddScoped(typeof(ITeacherAssistanceRepository), typeof(TeacherAssistanceRepository));
            services.AddTransient<ITeacherAssistanceService, TeacherAssistanceService>();
            services.AddScoped(typeof(IScoreInputScheduleRepository), typeof(ScoreInputScheduleRepository));
            services.AddTransient<IScoreInputScheduleService, ScoreInputScheduleService>();
            services.AddScoped(typeof(IScoreInputScheduleDetailRepository), typeof(ScoreInputScheduleDetailRepository));
            services.AddTransient<IScoreInputScheduleDetailService, ScoreInputScheduleDetailService>();
            services.AddScoped(typeof(ISyllabusTeacherRepository), typeof(SyllabusTeacherRepository));
            services.AddTransient<ISyllabusTeacherService, SyllabusTeacherService>();
            services.AddScoped(typeof(ITeacherScheduleRepository), typeof(TeacherScheduleRepository));
            services.AddTransient<ITeacherScheduleService, TeacherScheduleService>();
            services.AddScoped(typeof(IUnitResourceRepository), typeof(UnitResourceRepository));
            services.AddTransient<IUnitResourceService, UnitResourceService>();
            services.AddScoped(typeof(ITeachingLoadTypeRepository), typeof(TeachingLoadTypeRepository));
            services.AddTransient<ITeachingLoadTypeService, TeachingLoadTypeService>();
            services.AddScoped(typeof(INonTeachingLoadRepository), typeof(NonTeachingLoadRepository));
            services.AddTransient<INonTeachingLoadService, NonTeachingLoadService>();
            services.AddScoped(typeof(IUnitActivityRepository), typeof(UnitActivityRepository));
            services.AddTransient<IUnitActivityService, UnitActivityService>();
            services.AddScoped(typeof(ISyllabusRequestRepository), typeof(SyllabusRequestRepository));
            services.AddTransient<ISyllabusRequestService, SyllabusRequestService>();
            services.AddScoped(typeof(ITeacherTermInformRepository), typeof(TeacherTermInformRepository));
            services.AddTransient<ITeacherTermInformService, TeacherTermInformService>();
            services.AddScoped(typeof(INonTeachingLoadScheduleRepositoy), typeof(NonTeachingLoadScheduleRepositoy));
            services.AddTransient<INonTeachingLoadScheduleService, NonTeachingLoadScheduleService>();
            services.AddScoped(typeof(ITeacherAcademicChargeRepository), typeof(TeacherAcademicChargeRepository));
            services.AddTransient<ITeacherAcademicChargeService, TeacherAcademicChargeService>();
            services.AddScoped(typeof(IPerformanceEvaluationRepository), typeof(PerformanceEvaluationRepository));
            services.AddTransient<IPerformanceEvaluationService, PerformanceEvaluationService>();
            services.AddScoped(typeof(IPerformanceEvaluationTemplateRepository), typeof(PerformanceEvaluationTemplateRepository));
            services.AddTransient<IPerformanceEvaluationTemplateService, PerformanceEvaluationTemplateService>();
            services.AddScoped(typeof(IPerformanceEvaluationQuestionRepository), typeof(PerformanceEvaluationQuestionRepository));
            services.AddTransient<IPerformanceEvaluationQuestionService, PerformanceEvaluationQuestionService>();
            services.AddScoped(typeof(IPerformanceEvaluationUserRepository), typeof(PerformanceEvaluationUserRepository));
            services.AddTransient<IPerformanceEvaluationUserService, PerformanceEvaluationUserService>();
            services.AddScoped(typeof(IPerformanceEvaluationRubricRepository), typeof(PerformanceEvaluationRubricRepository));
            services.AddTransient<IPerformanceEvaluationRubricService, PerformanceEvaluationRubricService>();
            services.AddScoped(typeof(IPerformanceEvaluationCriterionRepository), typeof(PerformanceEvaluationCriterionRepository));
            services.AddTransient<IPerformanceEvaluationCriterionService, PerformanceEvaluationCriterionService>();
            services.AddScoped(typeof(IEvaluationTypeRepository), typeof(EvaluationTypeRepository));
            services.AddTransient<IEvaluationTypeService, EvaluationTypeService>();
            services.AddScoped(typeof(IClassRescheduleRepository), typeof(ClassRescheduleRepository));
            services.AddTransient<IClassRescheduleService, ClassRescheduleService>();
            services.AddScoped(typeof(ICourseSyllabusObservationRepository), typeof(CourseSyllabusObservationRepository));
            services.AddTransient<ICourseSyllabusObservationService, CourseSyllabusObservationService>();
            services.AddScoped(typeof(ITeacherPortfolioRepository), typeof(TeacherPortfolioRepository));
            services.AddTransient<ITeacherPortfolioService, TeacherPortfolioService>();
            services.AddScoped(typeof(IPerformanceEvaluationRatingScaleRepository), typeof(PerformanceEvaluationRatingScaleRepository));
            services.AddTransient<IPerformanceEvaluationRatingScaleService, PerformanceEvaluationRatingScaleService>();
            services.AddScoped(typeof(ICareerCourseEquivalenceRepository), typeof(CareerCourseEquivalenceRepository));
            services.AddTransient<ICareerCourseEquivalenceService, CareerCourseEquivalenceService>();

            // Intranet
            services.AddScoped(typeof(IClassRepository), typeof(ClassRepository));
            services.AddTransient<IClassService, ClassService>();
            services.AddScoped(typeof(ISurveyRepository), typeof(SurveyRepository));
            services.AddTransient<ISurveyService, SurveyService>();
            services.AddScoped(typeof(ISurveyItemRepository), typeof(SurveyItemRepository));
            services.AddTransient<ISurveyItemService, SurveyItemService>();
            services.AddScoped(typeof(ISurveyUserRepository), typeof(SurveyUserRepository));
            services.AddTransient<ISurveyUserService, SurveyUserService>();
            services.AddScoped(typeof(ITeacherSurveyRepository), typeof(TeacherSurveyRepository));
            services.AddTransient<ITeacherSurveyService, TeacherSurveyService>();
            services.AddScoped(typeof(IQuestionRepository), typeof(QuestionRepository));
            services.AddTransient<IQuestionService, QuestionService>();
            services.AddScoped(typeof(IAnswerRepository), typeof(AnswerRepository));
            services.AddTransient<IAnswerService, AnswerService>();
            services.AddScoped(typeof(IClassScheduleRepository), typeof(ClassScheduleRepository));
            services.AddTransient<IClassScheduleService, ClassScheduleService>();
            services.AddScoped(typeof(IGradeRepository), typeof(GradeRepository));
            services.AddTransient<IGradeService, GradeService>();
            services.AddScoped(typeof(ISubstituteExamRepository), typeof(SubstituteExamRepository));
            services.AddTransient<ISubstituteExamService, SubstituteExamService>();
            services.AddScoped(typeof(IAnswerByUserRepository), typeof(AnswerByUserRepository));
            services.AddTransient<IAnswerByUserService, AnswerByUserService>();
            services.AddScoped(typeof(IClassStudentRepository), typeof(ClassStudentRepository));
            services.AddTransient<IClassStudentService, ClassStudentService>();
            services.AddScoped(typeof(IDirectedCourseRepository), typeof(DirectedCourseRepository));
            services.AddTransient<IDirectedCourseService, DirectedCourseService>();
            services.AddScoped(typeof(IDirectedCourseStudentRepository), typeof(DirectedCourseStudentRepository));
            services.AddTransient<IDirectedCourseStudentService, DirectedCourseStudentService>();
            services.AddScoped(typeof(IHolidayRepository), typeof(HolidayRepository));
            services.AddTransient<IHolidayService, HolidayService>();
            services.AddScoped(typeof(IEvaluationReportRepository), typeof(EvaluationReportRepository));
            services.AddTransient<IEvaluationReportService, EvaluationReportService>();
            
            // Enrollment 
            services.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            services.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            services.AddScoped(typeof(ICourseRepository), typeof(CourseRepository));
            services.AddTransient<ICourseService, CourseService>();
            services.AddScoped(typeof(ICourseTermRepository), typeof(CourseTermRepository));
            services.AddTransient<ICourseTermService, CourseTermService>();
            services.AddScoped(typeof(ICurriculumRepository), typeof(CurriculumRepository));
            services.AddTransient<ICurriculumService, CurriculumService>();
            services.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            services.AddTransient<IFacultyService, FacultyService>();
            services.AddScoped(typeof(IResolutionRepository), typeof(ResolutionRepository));
            services.AddTransient<IResolutionService, ResolutionService>();
            services.AddScoped(typeof(ISectionRepository), typeof(SectionRepository));
            services.AddTransient<ISectionService, SectionService>();
            services.AddScoped(typeof(ITeacherSectionRepository), typeof(TeacherSectionRepository));
            services.AddTransient<ITeacherSectionService, TeacherSectionService>();
            services.AddScoped(typeof(IWorkingDayRepository), typeof(WorkingDayRepository));
            services.AddTransient<IWorkingDayService, WorkingDayService>();
            services.AddScoped(typeof(IStudentSectionRepository), typeof(StudentSectionRepository));
            services.AddTransient<IStudentSectionService, StudentSectionService>();
            services.AddScoped(typeof(IAcademicYearCoursePreRequisiteRepository), typeof(AcademicYearCoursePreRequisiteRepository));
            services.AddTransient<IAcademicYearCoursePreRequisiteService, AcademicYearCoursePreRequisiteService>();
            services.AddScoped(typeof(IAcademicProgramCurriculumRepository), typeof(AcademicProgramCurriculumRepository));
            services.AddTransient<IAcademicProgramCurriculumService, AcademicProgramCurriculumService>();
            services.AddScoped(typeof(IAcademicYearCreditRepository), typeof(AcademicYearCreditRepository));
            services.AddTransient<IAcademicYearCreditService, AcademicYearCreditService>();

            services.AddScoped(typeof(IEvaluationRepository), typeof(EvaluationRepository));
            services.AddTransient<IEvaluationService, EvaluationService>();
            services.AddScoped(typeof(IAreaRepository), typeof(AreaRepository));
            services.AddTransient<IAreaService, AreaService>();
            services.AddScoped(typeof(ICompetenceEvaluationRepository), typeof(CompetenceEvaluationRepository));
            services.AddTransient<ICompetenceEvaluationService, CompetenceEvaluationService>();
            services.AddScoped(typeof(IClassroomRepository), typeof(ClassroomRepository));
            services.AddTransient<IClassroomService, ClassroomService>();
            services.AddScoped(typeof(ISectionCodeRepository), typeof(SectionCodeRepository));
            services.AddTransient<ISectionCodeService, SectionCodeService>();
            services.AddScoped(typeof(ISectionGroupRepository), typeof(SectionGroupRepository));
            services.AddTransient<ISectionGroupService, SectionGroupService>();
            services.AddScoped(typeof(ICourseSyllabusWeekRepository), typeof(CourseSyllabusWeekRepository));
            services.AddTransient<ICourseSyllabusWeekService, CourseSyllabusWeekService>();
            services.AddScoped(typeof(ICourseSyllabusTeacherRepository), typeof(CourseSyllabusTeacherRepository));
            services.AddTransient<ICourseSyllabusTeacherService, CourseSyllabusTeacherService>();
            services.AddScoped(typeof(ICourseCertificateRepository), typeof(CourseCertificateRepository));
            services.AddTransient<ICourseCertificateService, CourseCertificateService>();
            services.AddScoped(typeof(IAcademicYearCourseCertificateRepository), typeof(AcademicYearCourseCertificateRepository));
            services.AddTransient<IAcademicYearCourseCertificateService, AcademicYearCourseCertificateService>();
            services.AddScoped(typeof(ICompetencieRepository), typeof(CompetencieRepository));
            services.AddTransient<ICompetencieService, CompetencieService>();
            services.AddScoped(typeof(ITmpEnrollmentRepository), typeof(TmpEnrollmentRepository));
            services.AddTransient<ITmpEnrollmentService, TmpEnrollmentService>();
            services.AddScoped(typeof(IEnrollmentTurnRepository), typeof(EnrollmentTurnRepository));
            services.AddTransient<IEnrollmentTurnService, EnrollmentTurnService>();
            services.AddScoped(typeof(ISectionEvaluationRepository), typeof(SectionEvaluationRepository));
            services.AddTransient<ISectionEvaluationService, SectionEvaluationService>();

            // Scale  
            services.AddScoped(typeof(IAcademicDepartmentRepository), typeof(AcademicDepartmentRepository));
            services.AddTransient<IAcademicDepartmentService, AcademicDepartmentService>();
            services.AddScoped(typeof(IWorkerLaborConditionRepository), typeof(WorkerLaborConditionRepository));
            services.AddTransient<IWorkerLaborConditionService, WorkerLaborConditionService>();
            services.AddScoped(typeof(IWorkerLaborInformationRepository), typeof(WorkerLaborInformationRepository));
            services.AddTransient<IWorkerLaborInformationService, WorkerLaborInformationService>();
            services.AddScoped(typeof(IWorkerLaborCategoryRepository), typeof(WorkerLaborCategoryRepository));
            services.AddTransient<IWorkerLaborCategoryService, WorkerLaborCategoryService>();
            services.AddScoped(typeof(IConceptRepository), typeof(ConceptRepository));
            services.AddTransient<IConceptService, ConceptService>();
            services.AddScoped(typeof(IWorkerLaborConditionService), typeof(WorkerLaborConditionService));
            services.AddTransient<IWorkerLaborConditionRepository, WorkerLaborConditionRepository>();
            services.AddScoped(typeof(IWorkerLaborCategoryService), typeof(WorkerLaborCategoryService));

            services.AddTransient<IScaleExtraPerformanceEvaluationFieldRepository, ScaleExtraPerformanceEvaluationFieldRepository>();
            services.AddScoped(typeof(IScaleExtraPerformanceEvaluationFieldService), typeof(ScaleExtraPerformanceEvaluationFieldService));

            services.AddTransient<IWorkerLaborConditionRepository, WorkerLaborConditionRepository>();
            services.AddScoped(typeof(IWorkerLaborCategoryService), typeof(WorkerLaborCategoryService));
            services.AddTransient<IWorkerLaborCategoryRepository, WorkerLaborCategoryRepository>();
            services.AddScoped(typeof(IWorkerLaborRegimeService), typeof(WorkerLaborRegimeService));
            services.AddTransient<IWorkerLaborRegimeRepository, WorkerLaborRegimeRepository>();
            services.AddScoped(typeof(IWorkerSchoolDegreeService), typeof(WorkerSchoolDegreeService));
            services.AddTransient<IWorkerSchoolDegreeRepository, WorkerSchoolDegreeRepository>();
            services.AddScoped(typeof(IWorkerBachelorDegreeService), typeof(WorkerBachelorDegreeService));
            services.AddTransient<IWorkerBachelorDegreeRepository, WorkerBachelorDegreeRepository>();
            services.AddScoped(typeof(IWorkerDoctoralDegreeService), typeof(WorkerDoctoralDegreeService));
            services.AddTransient<IWorkerDoctoralDegreeRepository, WorkerDoctoralDegreeRepository>();
            services.AddScoped(typeof(IWorkerMasterDegreeService), typeof(WorkerMasterDegreeService));
            services.AddTransient<IWorkerMasterDegreeRepository, WorkerMasterDegreeRepository>();
            services.AddScoped(typeof(IWorkerDiplomateService), typeof(WorkerDiplomateService));
            services.AddTransient<IWorkerDiplomateRepository, WorkerDiplomateRepository>();
            services.AddScoped(typeof(IWorkerOtherStudyService), typeof(WorkerOtherStudyService));
            services.AddTransient<IWorkerOtherStudyRepository, WorkerOtherStudyRepository>();
            services.AddScoped(typeof(IWorkerProfessionalSchoolService), typeof(WorkerProfessionalSchoolService));
            services.AddTransient<IWorkerProfessionalSchoolRepository, WorkerProfessionalSchoolRepository>();
            services.AddScoped(typeof(IWorkerProfessionalTitleService), typeof(WorkerProfessionalTitleService));
            services.AddTransient<IWorkerProfessionalTitleRepository, WorkerProfessionalTitleRepository>();
            services.AddScoped(typeof(IWorkerSecondSpecialtyService), typeof(WorkerSecondSpecialtyService));
            services.AddTransient<IWorkerSecondSpecialtyRepository, WorkerSecondSpecialtyRepository>();
            services.AddScoped(typeof(IWorkerTechnicalStudyService), typeof(WorkerTechnicalStudyService));
            services.AddTransient<IWorkerTechnicalStudyRepository, WorkerTechnicalStudyRepository>();
            services.AddScoped(typeof(IWorkerTrainingService), typeof(WorkerTrainingService));
            services.AddTransient<IWorkerTrainingRepository, WorkerTrainingRepository>();
            services.AddScoped(typeof(IScaleExtraPerformanceEvaluationFieldRepository), typeof(ScaleExtraPerformanceEvaluationFieldRepository));
            services.AddTransient<IScaleExtraPerformanceEvaluationFieldService, ScaleExtraPerformanceEvaluationFieldService>();

            services.AddScoped(typeof(IDocumentService), typeof(DocumentService));
            services.AddTransient<IDocumentRepository, DocumentRepository>();

            services.AddScoped(typeof(IGeneralLinkService), typeof(GeneralLinkService));
            services.AddTransient<IGeneralLinkRepository, GeneralLinkRepository>();

            services.AddScoped(typeof(INonTeachingLoadActivityService), typeof(NonTeachingLoadActivityService));
            services.AddTransient<INonTeachingLoadActivityRepository, NonTeachingLoadActivityRepository>();

            services.AddScoped(typeof(INonTeachingLoadDeliverableService), typeof(NonTeachingLoadDeliverableService));
            services.AddTransient<INonTeachingLoadDeliverableRepository, NonTeachingLoadDeliverableRepository>();

            services.AddScoped(typeof(ITeachingLoadSubTypeService), typeof(TeachingLoadSubTypeService));
            services.AddTransient<ITeachingLoadSubTypeRepository, TeachingLoadSubTypeRepository>();

            services.AddScoped(typeof(IExtraTeachingLoadService), typeof(ExtraTeachingLoadService));
            services.AddTransient<IExtraTeachingLoadRepository, ExtraTeachingLoadRepository>();

            services.AddScoped(typeof(IAcademicCalendarDateService), typeof(AcademicCalendarDateService));
            services.AddTransient<IAcademicCalendarDateRepository, AcademicCalendarDateRepository>();
            #endregion

            #region Application Services
            services.RemoveCollection<IHtmlGenerator, DefaultHtmlGenerator>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<ISmsService, SmsService>();
            services.AddTransient<ITextSharpService, TextSharpService>();
            services.AddTransient<IZoomService, ZoomService>();
            services.AddTransient<IWebExService, WebExService>();
            services.AddTransient<ITeamService, TeamService>();
            services.AddTransient<IHtmlGenerator, CustomHtmlGenerator>();
            services.AddTransient<IDataTablesService, DataTablesService>();
            services.AddTransient<ISelect2Service, Select2Service>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddScoped<IViewRenderService, ViewRenderService>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            if (!CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.ConfigureApplicationCookie(options =>
                {
                    options.LoginPath = "/login";
                    options.Cookie.Name = "TEACHERXAUTH";
                    options.AccessDeniedPath = "/acceso-denegado";
                });
            }

            services.ConfigureNonBreakingSameSiteCookies();

            Action<MvcOptions> setupAction = (options) => { };

            if (!CurrentEnvironment.IsDevelopment())
            {
                setupAction = (options) =>
                {
                    options.Filters.Add(new ErrorHandlerAttribute());
                };
                services.AddControllersWithViews();
            }
            else
            {
                services.AddControllersWithViews().AddRazorRuntimeCompilation();
            }

            services.AddRazorPages().AddMvcOptions(setupAction);
            //.AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
            //.AddDataAnnotationsLocalization(options =>
            //{
            //    options.DataAnnotationLocalizerProvider = (type, factory) => new DataAnnotationStringLocalizer
            //    (
            //        factory?.Create(type),
            //        factory?.Create(typeof(ValidationMessages))
            //    );
            //});

            //services.AddLocalization(options => options.ResourcesPath = "Resources");

            services.Configure<ReportSettings>(Configuration.GetSection(nameof(ReportSettings)));
            services.Configure<AppCustomSettings>(Configuration.GetSection(ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]));
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

            #endregion
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, AkdemicContext context)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                //app.UseBrowserLink();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseStatusCodePagesWithReExecute("/error/{0}");
                app.UseExceptionHandler("/error/500");
            }

            //var supportedCultures = new[]
            //{
            //    new CultureInfo(ConstantHelpers.Language.Spanish),
            //    new CultureInfo(ConstantHelpers.Language.English),
            //};

            //app.UseRequestLocalization(new RequestLocalizationOptions
            //{
            //    DefaultRequestCulture = new RequestCulture(ConstantHelpers.Language.Spanish),
            //    // Formatting numbers, dates, etc.
            //    SupportedCultures = supportedCultures,
            //    // UI strings that we have localized.
            //    SupportedUICultures = supportedCultures,
            //    RequestCultureProviders = new List<IRequestCultureProvider>
            //    {
            //        // Order is important, its in which order they will be evaluated
            //        new QueryStringRequestCultureProvider(),
            //        new CookieRequestCultureProvider(),
            //        new RequestCultureProviderManager()
            //        //new RequestCultureProviderCustom()
            //    }
            //});

            // Install the dependencies packages for HTML to PDF conversion in Linux
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(CORE.Helpers.ConstantHelpers.AzureEnvironment.AZURE_ENVIRONMENT_VARIABLE)))
                CORE.Helpers.GeneralHelpers.ExecuteBashShellScript(Path.Combine(env.ContentRootPath, CORE.Helpers.ConstantHelpers.AzureEnvironment.AZURE_SHELL_SCRIPT_PATH));

            app.UseStaticFiles();
            app.UseRouting();

            if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                var forwardOptions = new ForwardedHeadersOptions
                {
                    ForwardedHeaders = ForwardedHeaders.All,
                    //RequireHeaderSymmetry = fale
                };
                forwardOptions.KnownNetworks.Clear();
                forwardOptions.KnownProxies.Clear();
                app.UseForwardedHeaders(forwardOptions);
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                name: "areaRoute",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }

        private Task RemoteAuthFail(RemoteFailureContext context) { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; }
    }
}
