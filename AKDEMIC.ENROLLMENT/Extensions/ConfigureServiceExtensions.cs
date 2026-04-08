using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Factories;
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
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare.Implementations;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Laurassia.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Laurassia.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Server.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Server.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Implementations;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Laurassia.Implementations;
using AKDEMIC.SERVICE.Services.Laurassia.Interfaces;
using AKDEMIC.SERVICE.Services.Server.Implementations;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Implementations;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.ENROLLMENT.Extensions
{
    public static class ConfigureServiceExtensions
    {
        public static void AddRepository(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        }

        public static void AddScopedServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IEnrollmentSurveyStudentRepository), typeof(EnrollmentSurveyStudentRepository));
            services.AddScoped(typeof(IUserProcedureRepository), typeof(UserProcedureRepository));

            services.AddScoped(typeof(IEnrollmentReservationRepository), typeof(EnrollmentReservationRepository));
            services.AddScoped(typeof(ICurriculumAreaRepository), typeof(CurriculumAreaRepository));
            services.AddScoped(typeof(IFacultyCurriculumAreaRepository), typeof(FacultyCurriculumAreaRepository));
            services.AddScoped(typeof(IEvaluationTypeRepository), typeof(EvaluationTypeRepository));
            services.AddScoped(typeof(IAreaRepository), typeof(AreaRepository));
            services.AddScoped(typeof(ICampusRepository), typeof(CampusRepository));
            services.AddScoped(typeof(IBuildingRepository), typeof(BuildingRepository));
            services.AddScoped(typeof(ICampusCareerRepository), typeof(CampusCareerRepository));
            services.AddScoped(typeof(IClassroomRepository), typeof(ClassroomRepository));
            services.AddScoped(typeof(IClassroomTypeRepository), typeof(ClassroomTypeRepository));
            services.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            services.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            services.AddScoped(typeof(ICurriculumRepository), typeof(CurriculumRepository));
            services.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            services.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            services.AddScoped(typeof(ICourseEquivalenceRepository), typeof(CourseEquivalenceRepository));
            services.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            services.AddScoped(typeof(IRecognitionRepository), typeof(RecognitionRepository));
            services.AddScoped(typeof(IAcademicHistoryRepository), typeof(AcademicHistoryRepository));
            services.AddScoped(typeof(IEnrollmentTurnRepository), typeof(EnrollmentTurnRepository));
            services.AddScoped(typeof(IEnrollmentConceptRepository), typeof(EnrollmentConceptRepository));
            services.AddScoped(typeof(IStudentSectionRepository), typeof(StudentSectionRepository));
            services.AddScoped(typeof(ITmpEnrollmentRepository), typeof(TmpEnrollmentRepository));
            services.AddScoped(typeof(ISectionRepository), typeof(SectionRepository));
            services.AddScoped(typeof(IAdminEnrollmentRepository), typeof(AdminEnrollmentRepository));
            services.AddScoped(typeof(ISectionCodeRepository), typeof(SectionCodeRepository));
            services.AddScoped(typeof(IClassStudentRepository), typeof(ClassStudentRepository));
            services.AddScoped(typeof(IExtraordinaryEvaluationStudentRepository), typeof(ExtraordinaryEvaluationStudentRepository));
            services.AddScoped(typeof(IExtraCreditConfigurationRepository), typeof(ExtraCreditConfigurationRepository));
            services.AddScoped(typeof(IGradeRegistrationRepository), typeof(GradeRegistrationRepository));


            services.AddScoped(typeof(IAcademicSummariesRepository), typeof(AcademicSummariesRepository));
            services.AddScoped(typeof(IApplicationTermRepository), typeof(ApplicationTermRepository));
            services.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            services.AddScoped(typeof(IDirectedCourseRepository), typeof(DirectedCourseRepository));
            services.AddScoped(typeof(IDirectedCourseStudentRepository), typeof(DirectedCourseStudentRepository));
            services.AddScoped(typeof(ICourseRepository), typeof(CourseRepository));
            services.AddScoped(typeof(ICompetenceEvaluationRepository), typeof(CompetenceEvaluationRepository));
            services.AddScoped(typeof(IEnrollmentShiftRepository), typeof(EnrollmentShiftRepository));
            services.AddScoped(typeof(ICareerEnrollmentShiftRepository), typeof(CareerEnrollmentShiftRepository));

            services.AddScoped(typeof(IPostulantAdmissionRequirementRepository), typeof(PostulantAdmissionRequirementRepository));
            services.AddScoped(typeof(IAdmissionRequirementRepository), typeof(AdmissionRequirementRepository));
            services.AddScoped(typeof(IAdmissionTypeDescountRepository), typeof(AdmissionTypeDescountRepository));
            services.AddScoped(typeof(IDistrictRepository), typeof(DistrictRepository));
            services.AddScoped(typeof(IProvinceRepository), typeof(ProvinceRepository));
            services.AddScoped(typeof(IDepartmentRepository), typeof(DepartmentRepository));
            services.AddScoped(typeof(ICountryRepository), typeof(CountryRepository));
            services.AddScoped(typeof(IProcedureDependencyRepository), typeof(ProcedureDependencyRepository));
            services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            services.AddScoped(typeof(IPostulantRepository), typeof(PostulantRepository));
            services.AddScoped(typeof(IProcedureRepository), typeof(ProcedureRepository));
            services.AddScoped(typeof(IConceptRepository), typeof(ConceptRepository));
            services.AddScoped(typeof(IAdmissionTypeRepository), typeof(AdmissionTypeRepository));
            services.AddScoped(typeof(IPaymentRepository), typeof(PaymentRepository));


            services.AddScoped(typeof(ICalificationCriteriaRepository), typeof(CalificationCriteriaRepository));
            services.AddScoped(typeof(IEntrantEnrollmentRepository), typeof(EntrantEnrollmentRepository));
            services.AddScoped(typeof(ICourseTermRepository), typeof(CourseTermRepository));
            services.AddScoped(typeof(IClassScheduleRepository), typeof(ClassScheduleRepository));
            services.AddScoped(typeof(IVacantRepository), typeof(VacantRepository));
            services.AddScoped(typeof(ICareerTermRepository), typeof(CareerTermRepository));
            services.AddScoped(typeof(IResolutionRepository), typeof(ResolutionRepository));
            services.AddScoped(typeof(IElectiveCourseRepository), typeof(ElectiveCourseRepository));
            services.AddScoped(typeof(IStudentFamilyRepository), typeof(StudentFamilyRepository));


            services.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            services.AddScoped(typeof(ITeacherSectionRepository), typeof(TeacherSectionRepository));
            services.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            services.AddScoped(typeof(IAcademicProgramCurriculumRepository), typeof(AcademicProgramCurriculumRepository));
            //services.AddScoped(typeof(IAcademicYearRepository), typeof(AcademicYearRepository));
            services.AddScoped(typeof(ICourseComponentRepository), typeof(CourseComponentRepository));
            services.AddScoped(typeof(ICourseTypeRepository), typeof(CourseTypeRepository));
            services.AddScoped(typeof(IAcademicCalendarDateRepository), typeof(AcademicCalendarDateRepository));
            services.AddScoped(typeof(ICareerParallelCourseRepository), typeof(CareerParallelCourseRepository));
            services.AddScoped(typeof(IStudentInformationRepository), typeof(StudentInformationRepository));

            services.AddScoped(typeof(IAdmissionExamRepository), typeof(AdmissionExamRepository));
            services.AddScoped(typeof(IAdmissionExamClassroomRepository), typeof(AdmissionExamClassroomRepository));
            services.AddScoped(typeof(IAdmissionExamClassroomPostulantRepository), typeof(AdmissionExamClassroomPostulantRepository));
            services.AddScoped(typeof(IChannelRepository), typeof(ChannelRepository));
            services.AddScoped(typeof(IChannelCareerRepository), typeof(ChannelCareerRepository));
            services.AddScoped(typeof(IStudentObservationRepository), typeof(StudentObservationRepository));
            services.AddScoped(typeof(ITeachingHoursRangeRepository), typeof(TeachingHoursRangeRepository));
            services.AddScoped(typeof(IDisapprovedCourseRepository), typeof(DisapprovedCourseRepository));
            services.AddScoped(typeof(IEvaluationRepository), typeof(EvaluationRepository));
            services.AddScoped(typeof(ITeacherScheduleRepository), typeof(TeacherScheduleRepository));
            services.AddScoped(typeof(IBeginningAnnouncementRepository), typeof(BeginningAnnouncementRepository));
            services.AddScoped(typeof(IUserAnnouncementRepository), typeof(UserAnnouncementRepository));
            services.AddScoped(typeof(IDeanFacultyRepository), typeof(DeanFacultyRepository));
            //Laurassia
            services.AddScoped(typeof(IChatRepository), typeof(ChatRepository));
            services.AddScoped(typeof(IMessageRepository), typeof(MessageRepository));
            services.AddScoped(typeof(IRecordRepository), typeof(RecordRepository));

            services.AddScoped(typeof(IDisapprovedCourseConceptRepository), typeof(DisapprovedCourseConceptRepository));
            services.AddScoped(typeof(IEnrollmentMessageRepository), typeof(EnrollmentMessageRepository));
            services.AddScoped(typeof(ICourseCertificateRepository), typeof(CourseCertificateRepository));


            services.AddScoped(typeof(IInstitutionalWelfareRecordRepository), typeof(InstitutionalWelfareRecordRepository));
            services.AddScoped(typeof(IInstitutionalWelfareSectionRepository), typeof(InstitutionalWelfareSectionRepository));
            services.AddScoped(typeof(IInstitutionalWelfareAnswerByStudentRepository), typeof(InstitutionalWelfareAnswerByStudentRepository));
            services.AddScoped(typeof(IInstitutionalRecordCategorizationByStudentRepository), typeof(InstitutionalRecordCategorizationByStudentRepository));
            services.AddTransient(typeof(IInstitutionalWelfareAnswerRepository), typeof(InstitutionalWelfareAnswerRepository));
            services.AddTransient(typeof(IYearInformationRepository), typeof(YearInformationRepository));
            services.AddTransient(typeof(IEvaluationReportRepository), typeof(EvaluationReportRepository));

            services.AddTransient(typeof(IAcademicYearCreditRepository), typeof(AcademicYearCreditRepository));
            services.AddTransient(typeof(ISurveyRepository), typeof(SurveyRepository));
            services.AddTransient(typeof(ISupportOfficeRepository), typeof(SupportOfficeRepository));

            services.AddScoped(typeof(ICourseRecognitionRepository), typeof(CourseRecognitionRepository));
            services.AddScoped(typeof(ICurriculumEquivalenceRepository), typeof(CurriculumEquivalenceRepository));
            services.AddScoped(typeof(IAverageGradeCreditConfigurationRepository), typeof(AverageGradeCreditConfigurationRepository));

            services.AddScoped(typeof(IStudentScaleRepository), typeof(StudentScaleRepository));
            services.AddScoped(typeof(IEnrollmentFeeTermRepository), typeof(EnrollmentFeeTermRepository));
            services.AddScoped(typeof(IEnrollmentFeeRepository), typeof(EnrollmentFeeRepository));
            services.AddScoped(typeof(IEnrollmentFeeDetailRepository), typeof(EnrollmentFeeDetailRepository));
            services.AddScoped(typeof(IEnrollmentFeeTemplateRepository), typeof(EnrollmentFeeTemplateRepository));
            services.AddScoped(typeof(IEnrollmentFeeDetailTemplateRepository), typeof(EnrollmentFeeDetailTemplateRepository));
            services.AddScoped(typeof(ISpecialEnrollmentFeeDetailRepository), typeof(SpecialEnrollmentFeeDetailRepository));

            services.AddScoped(typeof(IGeneralLinkRepository), typeof(GeneralLinkRepository));

            services.AddScoped(typeof(IStudentPortfolioRepository), typeof(StudentPortfolioRepository));
            services.AddScoped(typeof(IStudentPortfolioTypeRepository), typeof(StudentPortfolioTypeRepository));
            services.AddScoped(typeof(IRoleManualRepository), typeof(RoleManualRepository));
            services.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
        }

        public static void AddTransientServices(this IServiceCollection services)
        {
            services.AddTransient<ISelect2Service, Select2Service>();
            services.AddTransient<IUserProcedureService, UserProcedureService>();

            services.AddTransient<IEnrollmentSurveyStudentService, EnrollmentSurveyStudentService>();
            services.AddTransient<IEnrollmentReservationService, EnrollmentReservationService>();
            services.AddTransient<ICurriculumAreaService, CurriculumAreaService>();
            services.AddTransient<IFacultyCurriculumAreaService, FacultyCurriculumAreaService>();
            services.AddTransient<IEvaluationTypeService, EvaluationTypeService>();
            services.AddTransient<IAreaService, AreaService>();
            services.AddTransient<ICampusService, CampusService>();
            services.AddTransient<IBuildingService, BuildingService>();
            services.AddTransient<ICampusCareerService, CampusCareerService>();
            services.AddTransient<IClassroomService, ClassroomService>();
            services.AddTransient<IClassroomTypeService, ClassroomTypeService>();
            services.AddTransient<ICareerService, CareerService>();
            services.AddTransient<IConfigurationService, ConfigurationService>();
            services.AddTransient<ICurriculumService, CurriculumService>();
            services.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            services.AddTransient<ITermService, TermService>();
            services.AddTransient<ICourseEquivalenceService, CourseEquivalenceService>();
            services.AddTransient<IStudentService, StudentService>();
            services.AddTransient<IRecognitionService, RecognitionService>();
            services.AddTransient<IAcademicHistoryService, AcademicHistoryService>();
            services.AddTransient<IEnrollmentTurnService, EnrollmentTurnService>();
            services.AddTransient<IEnrollmentConceptService, EnrollmentConceptService>();
            services.AddTransient<IStudentSectionService, StudentSectionService>();
            services.AddTransient<ITmpEnrollmentService, TmpEnrollmentService>();
            services.AddTransient<ISectionService, SectionService>();
            services.AddTransient<IAdminEnrollmentService, AdminEnrollmentService>();
            services.AddTransient<IAcademicSummariesService, AcademicSummariesService>();
            services.AddTransient<IApplicationTermService, ApplicationTermService>();
            services.AddTransient<IFacultyService, FacultyService>();
            services.AddTransient<IDirectedCourseService, DirectedCourseService>();
            services.AddTransient<IDirectedCourseStudentService, DirectedCourseStudentService>();
            services.AddTransient<ICompetenceEvaluationService, CompetenceEvaluationService>();
            services.AddTransient<ISectionCodeService, SectionCodeService>();
            services.AddTransient<IExtraordinaryEvaluationStudentService, ExtraordinaryEvaluationStudentService>();
            services.AddTransient<IExtraCreditConfigurationService, ExtraCreditConfigurationService>();
            services.AddTransient<IGradeRegistrationService, GradeRegistrationService>();

            services.AddTransient<IStudentInformationService, StudentInformationService>();
            services.AddTransient<IPostulantAdmissionRequirementService, PostulantAdmissionRequirementService>();
            services.AddTransient<IAdmissionRequirementService, AdmissionRequirementService>();
            services.AddTransient<IAdmissionTypeDescountService, AdmissionTypeDescountService>();
            services.AddTransient<IDistrictService, DistrictService>();
            services.AddTransient<IProvinceService, ProvinceService>();
            services.AddTransient<IDepartmentService, DepartmentService>();
            services.AddTransient<ICountryService, CountryService>();
            services.AddTransient<IProcedureDependencyService, ProcedureDependencyService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IPostulantService, PostulantService>();
            services.AddTransient<IProcedureService, ProcedureService>();
            services.AddTransient<IConceptService, ConceptService>();
            services.AddTransient<IAdmissionTypeService, AdmissionTypeService>();
            services.AddTransient<IPaymentService, PaymentService>();

            services.AddTransient<ICalificationCriteriaService, CalificationCriteriaService>();
            services.AddTransient<IEntrantEnrollmentService, EntrantEnrollmentService>();
            services.AddTransient<ICourseTermService, CourseTermService>();
            services.AddTransient<IClassScheduleService, ClassScheduleService>();
            services.AddTransient<IVacantService, VacantService>();
            services.AddTransient<ICareerTermService, CareerTermService>();
            services.AddTransient<IEnrollmentShiftService, EnrollmentShiftService>();
            services.AddTransient<ICareerEnrollmentShiftService, CareerEnrollmentShiftService>();
            services.AddTransient<IResolutionService, ResolutionService>();
            services.AddTransient<IElectiveCourseService, ElectiveCourseService>();
            services.AddTransient<IStudentFamilyService, StudentFamilyService>();

            services.AddTransient<ITeacherService, TeacherService>();
            services.AddTransient<ITeacherSectionService, TeacherSectionService>();
            services.AddTransient<IAcademicProgramService, AcademicProgramService>();
            services.AddTransient<IAcademicProgramCurriculumService, AcademicProgramCurriculumService>();
            //services.AddTransient<IAcademicYearService, AcademicYearService>();
            services.AddTransient<ICourseComponentService, CourseComponentService>();
            services.AddTransient<ICourseTypeService, CourseTypeService>();
            services.AddTransient<IAcademicCalendarDateService, AcademicCalendarDateService>();
            services.AddTransient<ICourseService, CourseService>();
            services.AddTransient<ICareerParallelCourseService, CareerParallelCourseService>();
            services.AddTransient<IClassStudentService, ClassStudentService>();

            services.AddTransient<IAdmissionExamService, AdmissionExamService>();
            services.AddTransient<IAdmissionExamClassroomService, AdmissionExamClassroomService>();
            services.AddTransient<IAdmissionExamClassroomPostulantService, AdmissionExamClassroomPostulantService>();
            services.AddTransient<IChannelCareerService, ChannelCareerService>();
            services.AddTransient<IChannelService, ChannelService>();
            services.AddTransient<IStudentObservationService, StudentObservationService>();
            services.AddTransient<ITeachingHoursRangeService, TeachingHoursRangeService>();
            services.AddTransient<IDisapprovedCourseService, DisapprovedCourseService>();
            services.AddTransient<IEvaluationService, EvaluationService>();
            services.AddTransient<ITeacherScheduleService, TeacherScheduleService>();
            services.AddTransient<IBeginningAnnouncementService, BeginningAnnouncementService>();
            services.AddTransient<IUserAnnouncementService, UserAnnouncementService>();
            services.AddTransient<IDeanFacultyService, DeanFacultyService>();

            //Laurassia
            services.AddTransient<IChatService, ChatService>();
            services.AddTransient<IMessageService, MessageService>();
            services.AddTransient<IRecordService, RecordService>();

            services.AddTransient<IDisapprovedCourseConceptService, DisapprovedCourseConceptService>();
            services.AddTransient<IEnrollmentMessageService, EnrollmentMessageService>();
            services.AddTransient<ICourseCertificateService, CourseCertificateService>();

            //institutionalwelfare
            services.AddTransient(typeof(IInstitutionalWelfareRecordService), typeof(InstitutionalWelfareRecordService));
            services.AddTransient(typeof(IInstitutionalWelfareSectionService), typeof(InstitutionalWelfareSectionService));
            services.AddTransient(typeof(IInstitutionalWelfareAnswerByStudentService), typeof(InstitutionalWelfareAnswerByStudentService));
            services.AddTransient(typeof(IInstitutionalRecordCategorizationByStudentService), typeof(InstitutionalRecordCategorizationByStudentService));
            services.AddTransient(typeof(IInstitutionalWelfareAnswerService), typeof(InstitutionalWelfareAnswerService));
            services.AddTransient(typeof(IYearInformationService), typeof(YearInformationService));
            services.AddTransient(typeof(IEvaluationReportService), typeof(EvaluationReportService));

            services.AddTransient(typeof(IAcademicYearCreditService), typeof(AcademicYearCreditService));
            services.AddTransient(typeof(ISurveyService), typeof(SurveyService));

            services.AddTransient(typeof(ISupportOfficeService), typeof(SupportOfficeService));

            services.AddTransient(typeof(ICourseRecognitionService), typeof(CourseRecognitionService));
            services.AddTransient(typeof(ICurriculumEquivalenceService), typeof(CurriculumEquivalenceService));
            services.AddTransient(typeof(IAverageGradeCreditConfigurationService), typeof(AverageGradeCreditConfigurationService));

            services.AddTransient(typeof(IStudentScaleService), typeof(StudentScaleService));
            services.AddTransient(typeof(IEnrollmentFeeTermService), typeof(EnrollmentFeeTermService));
            services.AddTransient(typeof(IEnrollmentFeeService), typeof(EnrollmentFeeService));
            services.AddTransient(typeof(IEnrollmentFeeDetailService), typeof(EnrollmentFeeDetailService));
            services.AddTransient(typeof(IEnrollmentFeeTemplateService), typeof(EnrollmentFeeTemplateService));
            services.AddTransient(typeof(IEnrollmentFeeDetailTemplateService), typeof(EnrollmentFeeDetailTemplateService));
            services.AddTransient(typeof(ISpecialEnrollmentFeeDetailService), typeof(SpecialEnrollmentFeeDetailService));

            services.AddTransient(typeof(IGeneralLinkService), typeof(GeneralLinkService));

            services.AddTransient(typeof(IRandomPasswordService), typeof(RandomPasswordService));

            services.AddTransient(typeof(IStudentPortfolioService), typeof(StudentPortfolioService));
            services.AddTransient(typeof(IStudentPortfolioTypeService), typeof(StudentPortfolioTypeService));
            services.AddTransient(typeof(IRoleManualService), typeof(RoleManualService));
            services.AddTransient(typeof(IRoleService), typeof(RoleService));

        }

        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.RemoveCollection<IHtmlGenerator, DefaultHtmlGenerator>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<IHtmlGenerator, CustomHtmlGenerator>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddScoped<IViewRenderService, ViewRenderService>();
            services.AddTransient<IDataTablesService, DataTablesService>();
        }
    }
}
