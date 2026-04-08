using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Admission.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Degree.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Degree.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Geo.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Geo.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare.Implementations;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Cafeteria.Implementations;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Implementations;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Geo.Implementations;
using AKDEMIC.SERVICE.Services.Geo.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Implementations;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Implementations;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.INSTITUTIONALWELFARE
{
    public static class ConfigureContainerExtensions
    {
        public static void AddRepository(this IServiceCollection serviceCollection)
        {
            // Base
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // General
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped(typeof(IRecordHistoryRepository), typeof(RecordHistoryRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            serviceCollection.AddScoped(typeof(IUserNotificationRepository), typeof(UserNotificationRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            serviceCollection.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            serviceCollection.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            serviceCollection.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            serviceCollection.AddScoped(typeof(IDepartmentRepository), typeof(DepartmentRepository));
            serviceCollection.AddScoped(typeof(IProvinceRepository), typeof(ProvinceRepository));
            serviceCollection.AddScoped(typeof(IDistrictRepository), typeof(DistrictRepository));
            serviceCollection.AddScoped(typeof(IDeanRepository), typeof(DeanRepository));
            serviceCollection.AddScoped(typeof(IRecordHistoryObservationRepository), typeof(RecordHistoryObservationRepository));
            serviceCollection.AddScoped(typeof(IHolidayRepository), typeof(HolidayRepository));

            // Documentary Procedure
            serviceCollection.AddScoped(typeof(IProcedureRepository), typeof(ProcedureRepository));
            serviceCollection.AddScoped(typeof(IProcedureDependencyRepository), typeof(ProcedureDependencyRepository));
            serviceCollection.AddScoped(typeof(IProcedureRequirementRepository), typeof(ProcedureRequirementRepository));
            serviceCollection.AddScoped(typeof(IUITRepository), typeof(UITRepository));
            serviceCollection.AddScoped(typeof(IUserProcedureRepository), typeof(UserProcedureRepository));
            serviceCollection.AddScoped(typeof(IUserProcedureDerivationRepository), typeof(UserProcedureDerivationRepository));
            serviceCollection.AddScoped(typeof(IUserDependencyRepository), typeof(UserDependencyRepository));
            serviceCollection.AddScoped(typeof(IDependencyRepository), typeof(DependencyRepository));
            serviceCollection.AddScoped(typeof(IDocumentTypeRepository), typeof(DocumentTypeRepository));
            serviceCollection.AddScoped(typeof(IInternalProcedureRepository), typeof(InternalProcedureRepository));
            serviceCollection.AddScoped(typeof(IUserInternalProcedureRepository), typeof(UserInternalProcedureRepository));

            // Economic Management
            serviceCollection.AddScoped(typeof(IPaymentRepository), typeof(PaymentRepository));
            serviceCollection.AddScoped(typeof(IInvoiceRepository), typeof(InvoiceRepository));
            serviceCollection.AddScoped(typeof(IInvoiceDetailsRepository), typeof(InvoiceDetailsRepository));
            serviceCollection.AddScoped(typeof(IConceptRepository), typeof(ConceptRepository));
            serviceCollection.AddScoped(typeof(IClassifierRepository), typeof(ClassifierRepository));

            // Enrollment
            serviceCollection.AddScoped(typeof(ICampusRepository), typeof(CampusRepository));
            serviceCollection.AddScoped(typeof(ICourseRepository), typeof(CourseRepository));
            serviceCollection.AddScoped(typeof(IEvaluationRepository), typeof(EvaluationRepository));
            serviceCollection.AddScoped(typeof(ISectionRepository), typeof(SectionRepository));
            serviceCollection.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            serviceCollection.AddScoped(typeof(IStudentSectionRepository), typeof(StudentSectionRepository));
            serviceCollection.AddScoped(typeof(IResolutionRepository), typeof(ResolutionRepository));
            serviceCollection.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            serviceCollection.AddScoped(typeof(IStudentSectionRepository), typeof(StudentSectionRepository));
            serviceCollection.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            serviceCollection.AddScoped(typeof(IEnrollmentReservationRepository), typeof(EnrollmentReservationRepository));
            serviceCollection.AddScoped(typeof(IClassScheduleRepository), typeof(ClassScheduleRepository));
            serviceCollection.AddScoped(typeof(IAdmissionTypeRepository), typeof(AdmissionTypeRepository));
            serviceCollection.AddScoped(typeof(IPostulantRepository), typeof(PostulantRepository));
            serviceCollection.AddScoped(typeof(IEnrollmentReservationRepository), typeof(EnrollmentReservationRepository));
            serviceCollection.AddScoped(typeof(IWorkingDayRepository), typeof(WorkingDayRepository));
            serviceCollection.AddScoped(typeof(ICurriculumRepository), typeof(CurriculumRepository));
            serviceCollection.AddScoped(typeof(ITeacherSectionRepository), typeof(TeacherSectionRepository));
            serviceCollection.AddScoped(typeof(ICourseUnitRepository), typeof(CourseUnitRepository));
            serviceCollection.AddScoped(typeof(IAdmissionTypeRepository), typeof(AdmissionTypeRepository));
            serviceCollection.AddScoped(typeof(IBuildingRepository), typeof(BuildingRepository));
            serviceCollection.AddScoped(typeof(IAreaRepository), typeof(AreaRepository));
            serviceCollection.AddScoped(typeof(IClassroomRepository), typeof(ClassroomRepository));

            // Intranet
            serviceCollection.AddScoped(typeof(IAcademicHistoryDocumentRepository), typeof(AcademicHistoryDocumentRepository));
            serviceCollection.AddScoped(typeof(IAcademicRecordDepartmentRepository), typeof(AcademicRecordDepartmentRepository));
            serviceCollection.AddScoped(typeof(IAcademicCalendarDateRepository), typeof(AcademicCalendarDateRepository));
            serviceCollection.AddScoped(typeof(IAcademicHistoryRepository), typeof(AcademicHistoryRepository));
            serviceCollection.AddScoped(typeof(IAcademicSummariesRepository), typeof(AcademicSummariesRepository));
            serviceCollection.AddScoped(typeof(IWorkingDayRepository), typeof(WorkingDayRepository));
            serviceCollection.AddScoped(typeof(ISurveyRepository), typeof(SurveyRepository));
            serviceCollection.AddScoped(typeof(ISurveyUserRepository), typeof(SurveyUserRepository));
            serviceCollection.AddScoped(typeof(ISurveyItemRepository), typeof(SurveyItemRepository));
            serviceCollection.AddScoped(typeof(IAnswerByUserRepository), typeof(AnswerByUserRepository));
            serviceCollection.AddScoped(typeof(IAnswerRepository), typeof(AnswerRepository));
            serviceCollection.AddScoped(typeof(IQuestionRepository), typeof(QuestionRepository));
            serviceCollection.AddScoped(typeof(IStudentAbsenceJustificationRepository), typeof(StudentAbsenceJustificationRepository));
            serviceCollection.AddScoped(typeof(IUserAbsenceJustificationRepository), typeof(UserAbsenceJustificationRepository));
            serviceCollection.AddScoped(typeof(IClassRepository), typeof(ClassRepository));
            serviceCollection.AddScoped(typeof(IClassStudentRepository), typeof(ClassStudentRepository));
            serviceCollection.AddScoped(typeof(ICourseTermRepository), typeof(CourseTermRepository));
            serviceCollection.AddScoped(typeof(IClassScheduleRepository), typeof(ClassScheduleRepository));
            serviceCollection.AddScoped(typeof(IClassRescheduleRepository), typeof(ClassRescheduleRepository));
            serviceCollection.AddScoped(typeof(IClassStudentRepository), typeof(ClassStudentRepository));
            serviceCollection.AddScoped(typeof(IStudentObservationRepository), typeof(StudentObservationRepository));
            serviceCollection.AddScoped(typeof(ITutorialRepository), typeof(TutorialRepository));
            serviceCollection.AddScoped(typeof(ITutorialStudentRepository), typeof(TutorialStudentRepository));
            serviceCollection.AddScoped(typeof(IEventRepository), typeof(EventRepository));
            serviceCollection.AddScoped(typeof(IEventTypeRepository), typeof(EventTypeRepository));
            serviceCollection.AddScoped(typeof(IEventRoleRepository), typeof(EventRoleRepository));
            serviceCollection.AddScoped(typeof(IUserEventRepository), typeof(UserEventRepository));
            serviceCollection.AddScoped(typeof(IEvaluationReportRepository), typeof(EvaluationReportRepository));
            serviceCollection.AddScoped(typeof(IExtracurricularCourseRepository), typeof(ExtracurricularCourseRepository));
            serviceCollection.AddScoped(typeof(IExtracurricularCourseGroupRepository), typeof(ExtracurricularCourseGroupRepository));
            serviceCollection.AddScoped(typeof(IExtracurricularCourseGroupStudentRepository), typeof(ExtracurricularCourseGroupStudentRepository));
            serviceCollection.AddScoped(typeof(IExtracurricularCourseGroupAssistanceRepository), typeof(ExtracurricularCourseGroupAssistanceRepository));
            serviceCollection.AddScoped(typeof(IExtracurricularCourseGroupAssistanceStudentRepository), typeof(ExtracurricularCourseGroupAssistanceStudentRepository));
            serviceCollection.AddScoped(typeof(IExtracurricularActivityRepository), typeof(ExtracurricularActivityRepository));
            serviceCollection.AddScoped(typeof(IExtracurricularActivityStudentRepository), typeof(ExtracurricularActivityStudentRepository));
            serviceCollection.AddScoped(typeof(IGradeRepository), typeof(GradeRepository));
            serviceCollection.AddScoped(typeof(IGradeCorrectionRepository), typeof(GradeCorrectionRepository));
            serviceCollection.AddScoped(typeof(IGradeRegistrationRepository), typeof(GradeRegistrationRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalAlertRepository), typeof(InstitutionalAlertRepository));
            serviceCollection.AddScoped(typeof(IPsychologicalDiagnosticRepository), typeof(PsychologicalDiagnosticRepository));
            serviceCollection.AddScoped(typeof(IAnnouncementRepository), typeof(AnnouncementRepository));
            serviceCollection.AddScoped(typeof(IRolAnnouncementRepository), typeof(RolAnnouncementRepository));
            serviceCollection.AddScoped(typeof(IForumRepository), typeof(ForumRepository));
            serviceCollection.AddScoped(typeof(IPostRepository), typeof(PostRepository));
            serviceCollection.AddScoped(typeof(ISubstituteExamRepository), typeof(SubstituteExamRepository));
            serviceCollection.AddScoped(typeof(IClassRepository), typeof(ClassRepository));
            serviceCollection.AddScoped(typeof(IUserEventRepository), typeof(UserEventRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalAlertRepository), typeof(InstitutionalAlertRepository));
            serviceCollection.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            serviceCollection.AddScoped(typeof(IConnectionRepository), typeof(ConnectionRepository));
            serviceCollection.AddScoped(typeof(ITopicRepository), typeof(TopicRepository));
            serviceCollection.AddScoped(typeof(IDirectedCourseRepository), typeof(DirectedCourseRepository));
            serviceCollection.AddScoped(typeof(IGradeReportRepository), typeof(GradeReportRepository));
            serviceCollection.AddScoped(typeof(IDigitizedSignatureRepository), typeof(DigitizedSignatureRepository));
            serviceCollection.AddScoped(typeof(IUniversityAuthorityRepository), typeof(UniversityAuthorityRepository));
            serviceCollection.AddScoped(typeof(IWelfareCategoryRepository), typeof(WelfareCategoryRepository));
            serviceCollection.AddScoped(typeof(ISuggestionsAndTipRepository), typeof(SuggestionsAndTipRepository));
            
            serviceCollection.AddScoped(typeof(ICategorizationLevelRepository), typeof(CategorizationLevelRepository));
            serviceCollection.AddScoped(typeof(IDeanFacultyRepository), typeof(DeanFacultyRepository));
            
            serviceCollection.AddScoped(typeof(IStudentFamilyRepository), typeof(StudentFamilyRepository));

            serviceCollection.AddScoped(typeof(IPsychologicalRecordRepository), typeof(PsychologicalRecordRepository));
            serviceCollection.AddScoped(typeof(INutritionalRecordRepository), typeof(NutritionalRecordRepository));
            serviceCollection.AddScoped(typeof(IApplicationTermAdmissionTypeRepository), typeof(ApplicationTermAdmissionTypeRepository));
            serviceCollection.AddScoped(typeof(IApplicationTermRepository), typeof(ApplicationTermRepository));
            serviceCollection.AddScoped(typeof(IMedicalAppointmentRequestRepository), typeof(MedicalAppointmentRequestRepository));
            serviceCollection.AddScoped(typeof(IMedicalAppointmentRepository), typeof(MedicalAppointmentRepository));

            //TeachingManagement
            serviceCollection.AddScoped(typeof(ICourseComponentRepository), typeof(CourseComponentRepository));

            //Geo
            serviceCollection.AddScoped(typeof(ILaboratoryRequestRepository), typeof(LaboratoryRequestRepository));

            //Degree
            serviceCollection.AddScoped(typeof(IRegistryPatternRepository), typeof(RegistryPatternRepository));

            serviceCollection.AddScoped(typeof(IAcademicDepartmentRepository), typeof(AcademicDepartmentRepository));

            //CAFETERIA
            


            //INSTITUTIONAL WELFARE
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareSectionRepository), typeof(InstitutionalWelfareSectionRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareRecordRepository), typeof(InstitutionalWelfareRecordRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareQuestionRepository), typeof(InstitutionalWelfareQuestionRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareAnswerRepository), typeof(InstitutionalWelfareAnswerRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareAnswerByStudentRepository), typeof(InstitutionalWelfareAnswerByStudentRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalRecordCategorizationByStudentRepository), typeof(InstitutionalRecordCategorizationByStudentRepository));
            serviceCollection.AddScoped(typeof(ICategorizationLevelHeaderRepository), typeof(CategorizationLevelHeaderRepository));


            serviceCollection.AddScoped(typeof(IStudentIncomeScoreRepository), typeof(StudentIncomeScoreRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareAnswerRepository), typeof(InstitutionalWelfareAnswerRepository));

            serviceCollection.AddScoped(typeof(IMedicalDiagnosticRepository), typeof(MedicalDiagnosticRepository));

            serviceCollection.AddScoped(typeof(IInstitutionalWelfareProductRepository), typeof(InstitutionalWelfareProductRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareUserProductRepository), typeof(InstitutionalWelfareUserProductRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareScholarshipTypeRepository), typeof(InstitutionalWelfareScholarshipTypeRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareScholarshipRepository), typeof(InstitutionalWelfareScholarshipRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareScholarshipRequirementRepository), typeof(InstitutionalWelfareScholarshipRequirementRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareScholarshipFormatRepository), typeof(InstitutionalWelfareScholarshipFormatRepository));
            serviceCollection.AddScoped(typeof(IScholarshipStudentRepository), typeof(ScholarshipStudentRepository));
            serviceCollection.AddScoped(typeof(ICafobeRequestRepository), typeof(CafobeRequestRepository));
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareDisabilityRepository), typeof(InstitutionalWelfareDisabilityRepository));
            serviceCollection.AddScoped(typeof(ICafobeRequestDetailRepository), typeof(CafobeRequestDetailRepository));
            serviceCollection.AddScoped(typeof(IWelfareAlertRepository), typeof(WelfareAlertRepository));

            //cafeteria

            serviceCollection.AddScoped(typeof(ICafeteriaStudentManagmentRepository), typeof(CafeteriaStudentManagmentRepository));

            //Tutoring
            serviceCollection.AddScoped(typeof(ITutoringStudentRepository), typeof(TutoringStudentRepository));
            serviceCollection.AddScoped(typeof(ITutoringSessionRepository), typeof(TutoringSessionRepository));
            serviceCollection.AddScoped(typeof(ISupportOfficeUserRepository), typeof(SupportOfficeUserRepository));
            serviceCollection.AddScoped(typeof(ITutoringSessionProblemRepository), typeof(TutoringSessionProblemRepository));
            serviceCollection.AddScoped(typeof(ITutoringSessionStudentRepository), typeof(TutoringSessionStudentRepository));
            serviceCollection.AddScoped(typeof(IHistoryReferredTutoringStudentRepository), typeof(HistoryReferredTutoringStudentRepository));
            serviceCollection.AddScoped(typeof(ITutorRepository), typeof(TutorRepository));
            serviceCollection.AddScoped(typeof(ISupportOfficeRepository), typeof(SupportOfficeRepository));
            serviceCollection.AddScoped(typeof(ITutoringProblemRepository), typeof(TutoringProblemRepository));
            serviceCollection.AddScoped(typeof(ITutoringAttendanceRepository), typeof(TutoringAttendanceRepository));
            serviceCollection.AddScoped(typeof(ITutoringAttendanceProblemRepository), typeof(TutoringAttendanceProblemRepository));
            serviceCollection.AddScoped(typeof(ITutorTutoringStudentRepository), typeof(TutorTutoringStudentRepository));
            serviceCollection.AddScoped(typeof(ISupportOfficeRepository), typeof(SupportOfficeRepository));
            serviceCollection.AddScoped(typeof(IUserRoleRepository), typeof(UserRoleRepository));


            //TUTORING
            serviceCollection.AddScoped(typeof(ISupportOfficeRepository), typeof(SupportOfficeRepository));
        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            //General
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IRecordHistoryService, RecordHistoryService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<ICareerService, CareerService>();
            serviceCollection.AddTransient<IUserNotificationService, UserNotificationService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IRoleService, RoleService>();
            serviceCollection.AddTransient<IAcademicProgramService, AcademicProgramService>();
            serviceCollection.AddTransient<IStudentService, StudentService>();
            serviceCollection.AddTransient<ITeacherService, TeacherService>();
            serviceCollection.AddTransient<IDepartmentService, DepartmentService>();
            serviceCollection.AddTransient<IProvinceService, ProvinceService>();
            serviceCollection.AddTransient<IDistrictService, DistrictService>();
            serviceCollection.AddTransient<IDeanService, DeanService>();
            serviceCollection.AddTransient<IRecordHistoryObservationService, RecordHistoryObservationService>();
            serviceCollection.AddTransient<IHolidayService, HolidayService>();

            // Documentary Procedure
            serviceCollection.AddTransient<IProcedureService, ProcedureService>();
            serviceCollection.AddTransient<IProcedureDependencyService, ProcedureDependencyService>();
            serviceCollection.AddTransient<IProcedureRequirementService, ProcedureRequirementService>();
            serviceCollection.AddTransient<IUITService, UITService>();
            serviceCollection.AddTransient<IUserProcedureService, UserProcedureService>();
            serviceCollection.AddTransient<IUserProcedureDerivationService, UserProcedureDerivationService>();
            serviceCollection.AddTransient<IUserDependencyService, UserDependencyService>();
            serviceCollection.AddTransient<IDependencyService, DependencyService>();
            serviceCollection.AddTransient<IDocumentTypeService, DocumentTypeService>();
            serviceCollection.AddTransient<IInternalProcedureService, InternalProcedureService>();
            serviceCollection.AddTransient<IUserInternalProcedureService, UserInternalProcedureService>();

            // Economic Management
            serviceCollection.AddTransient<IPaymentService, PaymentService>();
            serviceCollection.AddTransient<IInvoiceService, InvoiceService>();
            serviceCollection.AddTransient<IInvoiceDetailsService, InvoiceDetailsService>();
            serviceCollection.AddTransient<IConceptService, ConceptService>();
            serviceCollection.AddTransient<IClassifierService, ClassifierService>();

            // Enrollment
            serviceCollection.AddTransient<ICampusService, CampusService>();
            serviceCollection.AddTransient<IEvaluationService, EvaluationService>();
            serviceCollection.AddTransient<ISectionService, SectionService>();
            serviceCollection.AddTransient<IFacultyService, FacultyService>();
            serviceCollection.AddTransient<ICourseService, CourseService>();
            serviceCollection.AddTransient<IStudentSectionService, StudentSectionService>();
            serviceCollection.AddTransient<IResolutionService, ResolutionService>();
            serviceCollection.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            serviceCollection.AddTransient<IWorkingDayService, WorkingDayService>();
            serviceCollection.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            serviceCollection.AddTransient<IStudentSectionService, StudentSectionService>();
            serviceCollection.AddTransient<IResolutionService, ResolutionService>();
            serviceCollection.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            serviceCollection.AddTransient<IClassScheduleService, ClassScheduleService>();
            serviceCollection.AddTransient<IResolutionService, ResolutionService>();
            serviceCollection.AddTransient<IPostulantService, PostulantService>();
            serviceCollection.AddTransient<IEnrollmentReservationService, EnrollmentReservationService>();
            serviceCollection.AddTransient<IWorkingDayService, WorkingDayService>();
            serviceCollection.AddTransient<IAdmissionTypeService, AdmissionTypeService>();
            serviceCollection.AddTransient<IAreaService, AreaService>();
            serviceCollection.AddTransient<IBuildingService, BuildingService>();
            serviceCollection.AddTransient<ICurriculumService, CurriculumService>();
            serviceCollection.AddTransient<ITeacherSectionService, TeacherSectionService>();
            serviceCollection.AddTransient<IAdmissionTypeService, AdmissionTypeService>();
            serviceCollection.AddTransient<IAreaService, AreaService>();
            serviceCollection.AddTransient<IClassroomService, ClassroomService>();
            serviceCollection.AddTransient<ICourseUnitService, CourseUnitService>();

            // Intranet
            //serviceCollection.AddTransient<IWorkingDayService, WorkingDayService>();
            serviceCollection.AddTransient<IAcademicHistoryDocumentService, AcademicHistoryDocumentService>();
            serviceCollection.AddTransient<IAcademicRecordDepartmentService, AcademicRecordDepartmentService>();
            serviceCollection.AddTransient<IAcademicCalendarDateService, AcademicCalendarDateService>();
            serviceCollection.AddTransient<IAcademicHistoryService, AcademicHistoryService>();
            serviceCollection.AddTransient<IAcademicSummariesService, AcademicSummariesService>();
            serviceCollection.AddTransient<ISurveyService, SurveyService>();
            serviceCollection.AddTransient<ISurveyUserService, SurveyUserService>();
            serviceCollection.AddTransient<ISurveyItemService, SurveyItemService>();
            serviceCollection.AddTransient<IAnswerByUserService, AnswerByUserService>();
            serviceCollection.AddTransient<IAnswerService, AnswerService>();
            serviceCollection.AddTransient<IQuestionService, QuestionService>();
            serviceCollection.AddTransient<ICourseTermService, CourseTermService>();
            serviceCollection.AddTransient<IClassService, ClassService>();
            serviceCollection.AddTransient<IClassScheduleService, ClassScheduleService>();
            serviceCollection.AddTransient<IClassStudentService, ClassStudentService>();
            serviceCollection.AddTransient<IClassRescheduleService, ClassRescheduleService>();
            serviceCollection.AddTransient<IQuestionService, QuestionService>();
            serviceCollection.AddTransient<IUserAbsenceJustificationService, UserAbsenceJustificationService>();
            serviceCollection.AddTransient<IStudentAbsenceJustificationService, StudentAbsenceJustificationService>();
            serviceCollection.AddTransient<IEvaluationReportService, EvaluationReportService>();
            serviceCollection.AddTransient<IExtracurricularCourseService, ExtracurricularCourseService>();
            serviceCollection.AddTransient<IExtracurricularCourseGroupService, ExtracurricularCourseGroupService>();
            serviceCollection.AddTransient<IExtracurricularCourseGroupStudentService, ExtracurricularCourseGroupStudentService>();
            serviceCollection.AddTransient<IStudentObservationService, StudentObservationService>();
            serviceCollection.AddTransient<IExtracurricularCourseGroupAssistanceService, ExtracurricularCourseGroupAssistanceService>();
            serviceCollection.AddTransient<IExtracurricularCourseGroupAssistanceStudentService, ExtracurricularCourseGroupAssistanceStudentService>();
            serviceCollection.AddTransient<IExtracurricularActivityService, ExtracurricularActivityService>();
            serviceCollection.AddTransient<IExtracurricularActivityStudentService, ExtracurricularActivityStudentService>();
            serviceCollection.AddTransient<IGradeService, GradeService>();
            serviceCollection.AddTransient<IGradeCorrectionService, GradeCorrectionService>();
            serviceCollection.AddTransient<IGradeRegistrationService, GradeRegistrationService>();
            serviceCollection.AddTransient<IInstitutionalAlertService, InstitutionalAlertService>();
            serviceCollection.AddTransient<IUserEventService, UserEventService>();
            serviceCollection.AddTransient<ITutorialService, TutorialService>();
            serviceCollection.AddTransient<ITutorialStudentService, TutorialStudentService>();
            serviceCollection.AddTransient<IEventService, EventService>();
            serviceCollection.AddTransient<IEventTypeService, EventTypeService>();
            serviceCollection.AddTransient<IEventRoleService, EventRoleService>();
            serviceCollection.AddTransient<IPsychologicalDiagnosticService, PsychologicalDiagnosticService>();
            serviceCollection.AddTransient<IAnnouncementService, AnnouncementService>();
            serviceCollection.AddTransient<IRolAnnouncementService, RolAnnouncementService>();
            serviceCollection.AddTransient<ISubstituteExamService, SubstituteExamService>();
            serviceCollection.AddTransient<IClassService, ClassService>();
            serviceCollection.AddTransient<IForumService, ForumService>();
            serviceCollection.AddTransient<IPostService, PostService>();
            serviceCollection.AddTransient<IUserEventService, UserEventService>();
            serviceCollection.AddTransient<IInstitutionalAlertService, InstitutionalAlertService>();
            serviceCollection.AddTransient<IConfigurationService, ConfigurationService>();
            serviceCollection.AddTransient<IConnectionService, ConnectionService>();
            serviceCollection.AddTransient<ITopicService, TopicService>();
            serviceCollection.AddTransient<IDirectedCourseService, DirectedCourseService>();
            serviceCollection.AddTransient<IGradeReportService, GradeReportService>();
            serviceCollection.AddTransient<IDigitizedSignatureService, DigitizedSignatureService>();
            serviceCollection.AddTransient<IUniversityAuthorityService, UniversityAuthorityService>();
            serviceCollection.AddTransient<ISuggestionsAndTipService, SuggestionsAndTipService>();
            serviceCollection.AddTransient<IWelfareCategoryService, WelfareCategoryService>();            
            serviceCollection.AddTransient<ICategorizationLevelService, CategorizationLevelService>();            
            serviceCollection.AddTransient<IDeanFacultyService, DeanFacultyService>();
            serviceCollection.AddTransient<IPsychologicalRecordService, PsychologicalRecordService>();
            serviceCollection.AddTransient<INutritionalRecordService, NutritionalRecordService>();
            serviceCollection.AddTransient<IStudentFamilyService, StudentFamilyService>();
            serviceCollection.AddTransient<IMedicalAppointmentRequestService, MedicalAppointmentRequestService>();
            serviceCollection.AddTransient<IMedicalAppointmentService, MedicalAppointmentService>();

            //TeachingManagement
            serviceCollection.AddTransient<ICourseComponentService, CourseComponentService>();

            //Geo
            serviceCollection.AddTransient<ILaboratoryRequestService, LaboratoryRequestService>();

            //Degree
            serviceCollection.AddTransient<IRegistryPatternService, RegistryPatternService>();
            serviceCollection.AddTransient<IAcademicDepartmentService, AcademicDepartmentService>();

            //InstitutionalWelfare
            serviceCollection.AddTransient<IInstitutionalWelfareAnswerByStudentService, InstitutionalWelfareAnswerByStudentService>();
            serviceCollection.AddTransient<IInstitutionalWelfareAnswerService, InstitutionalWelfareAnswerService>();
            serviceCollection.AddTransient<IInstitutionalWelfareQuestionService, InstitutionalWelfareQuestionService>();
            serviceCollection.AddTransient<IInstitutionalWelfareRecordService, InstitutionalWelfareRecordService>();
            serviceCollection.AddTransient<IInstitutionalWelfareSectionService, InstitutionalWelfareSectionService>();
            serviceCollection.AddTransient<ICategorizationLevelHeaderService, CategorizationLevelHeaderService>();

            serviceCollection.AddTransient<IAcademicDepartmentService, AcademicDepartmentService>();

            serviceCollection.AddTransient<IMedicalDiagnosticService, MedicalDiagnosticService>();
            serviceCollection.AddTransient<IApplicationTermService, ApplicationTermService>();
            serviceCollection.AddTransient<IApplicationTermAdmissionTypeService, ApplicationTermAdmissionTypeService>();
            serviceCollection.AddTransient<ICafobeRequestService, CafobeRequestService>();
            serviceCollection.AddTransient<IInstitutionalWelfareDisabilityService, InstitutionalWelfareDisabilityService>();
            serviceCollection.AddTransient<ICafobeRequestDetailService, CafobeRequestDetailService>();
            serviceCollection.AddTransient<IWelfareAlertService, WelfareAlertService>();


            //CAFETERIA

            serviceCollection.AddTransient<ICafeteriaStudentManagmentService, CafeteriaStudentManagmentService>();


            //INSTITUTIONAL WELFARE
            serviceCollection.AddTransient<IInstitutionalWelfareSectionService, InstitutionalWelfareSectionService>();
            serviceCollection.AddTransient<IInstitutionalWelfareRecordService, InstitutionalWelfareRecordService>();
            serviceCollection.AddTransient<IInstitutionalWelfareQuestionService, InstitutionalWelfareQuestionService>();
            serviceCollection.AddTransient<IInstitutionalWelfareAnswerService, InstitutionalWelfareAnswerService>();
            serviceCollection.AddTransient<IInstitutionalWelfareAnswerByStudentService, InstitutionalWelfareAnswerByStudentService>();
            serviceCollection.AddTransient<IInstitutionalRecordCategorizationByStudentService, InstitutionalRecordCategorizationByStudentService>();
            serviceCollection.AddScoped(typeof(IInstitutionalWelfareAnswerService), typeof(InstitutionalWelfareAnswerService));

            serviceCollection.AddTransient<IStudentIncomeScoreService, StudentIncomeScoreService>();


            serviceCollection.AddTransient<IInstitutionalWelfareProductService, InstitutionalWelfareProductService>();
            serviceCollection.AddTransient<IInstitutionalWelfareUserProductService, InstitutionalWelfareUserProductService>();
            serviceCollection.AddTransient<IInstitutionalWelfareScholarshipTypeService, InstitutionalWelfareScholarshipTypeService>();
            serviceCollection.AddTransient<IInstitutionalWelfareScholarshipService, InstitutionalWelfareScholarshipService>();
            serviceCollection.AddTransient<IInstitutionalWelfareScholarshipRequirementService, InstitutionalWelfareScholarshipRequirementService>();
            serviceCollection.AddTransient<IInstitutionalWelfareScholarshipFormatService, InstitutionalWelfareScholarshipFormatService>();
            serviceCollection.AddTransient<IScholarshipStudentService, ScholarshipStudentService>();

            //Tutoring
            serviceCollection.AddTransient<ITutoringStudentService, TutoringStudentService>();
            serviceCollection.AddTransient<ITutoringSessionService, TutoringSessionService>();
            serviceCollection.AddTransient<ISupportOfficeUserService, SupportOfficeUserService>();
            serviceCollection.AddTransient<ITutoringSessionProblemService, TutoringSessionProblemService>();
            serviceCollection.AddTransient<ITutoringSessionStudentService, TutoringSessionStudentService>();
            serviceCollection.AddTransient<IHistoryReferredTutoringStudentService, HistoryReferredTutoringStudentService>();
            serviceCollection.AddTransient<ITutorService, TutorService>();
            serviceCollection.AddTransient<ISupportOfficeService, SupportOfficeService>();
            serviceCollection.AddTransient<ITutoringProblemService, TutoringProblemService>();
            serviceCollection.AddTransient<ITutoringAttendanceService, TutoringAttendanceService>();
            serviceCollection.AddTransient<ITutoringAttendanceProblemService, TutoringAttendanceProblemService>();
            serviceCollection.AddTransient<ITutorTutoringStudentService, TutorTutoringStudentService>();
            serviceCollection.AddTransient<ISupportOfficeService, SupportOfficeService>();


            serviceCollection.AddTransient<IUserRoleService, UserRoleService>();

            //TUTORING
            serviceCollection.AddTransient<ISupportOfficeService, SupportOfficeService>();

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
