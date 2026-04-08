using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ConfigurationViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Route("admin/configuracion")]
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IDisapprovedCourseConceptService _disapprovedCourseConceptService;
        private readonly IExtraCreditConfigurationService _extraCreditConfigurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IAverageGradeCreditConfigurationService _averageGradeCreditConfigurationService;
        private readonly IRoleManualService _roleManualService;
        private readonly IRoleService _roleService;

        public ConfigurationController(IDataTablesService dataTablesService, IConfigurationService configurationService,
            IDisapprovedCourseConceptService disapprovedCourseConceptService,
            IExtraCreditConfigurationService extraCreditConfigurationService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IAverageGradeCreditConfigurationService averageGradeCreditConfigurationService,
            IRoleManualService roleManualService,
            IRoleService roleService) : base(dataTablesService)
        {
            _configurationService = configurationService;
            _disapprovedCourseConceptService = disapprovedCourseConceptService;
            _extraCreditConfigurationService = extraCreditConfigurationService;
            _storageCredentials = storageCredentials;
            _averageGradeCreditConfigurationService = averageGradeCreditConfigurationService;
            _roleManualService = roleManualService;
            _roleService = roleService;
        }

        /// <summary>
        /// Vista de variable de configuración del sistema. Retorna la vista con la configuración actual del sistema.
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var values = await _configurationService.GetDataDictionary();

            var integrated = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.General.INTEGRATED_SYSTEM));

            var loginBackgroundImagePath = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LOGIN_BACKGROUND_IMAGE);

            var model = new ConfigurationViewModel
            {
                EnrollmentLoginBackgroundImagePath = loginBackgroundImagePath,

                DisapprovedCoursesLimit = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT)),
                MinutesBetweenShifts = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.MINUTES_BETWEEN_SHIFTS)),
                AdmissionEnrollmentType = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADMISSION_TYPE)),
                RequireStudentInformation = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_STUDENT_INFORMATION_UPDATE)),
                ReservationTimeLimit = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.RESERVATION_TIME_LIMIT)),
                ReservationRenewable = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.RESERVATION_RENEWABLE_PER_SEMESTER)),
                ExtraCreditsModality = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTRA_CREDITS_MODALITY)),
                UnbeatenStudentsCreditsByRange = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENTS_CREDITS_BY_RANGE)),
                UnbeatenStudentCredits = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_CREDITS)),
                AdmissionEnrollmentProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADMISSION_ENROLLMENT_PROCEDURE),

                //Matricula Regular
                ExonerateRegularStudentsFromPayment = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATE_REGULAR_STUDENTS_FROM_PAYMENT)),
                RegularEnrollmentProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE),
                //UnbeatenStudentWeightedAverage = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_WEIGHTED_AVERAGE)),
                UnbeatenStudentEnrollmentProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_ENROLLMENT_PROCEDURE),

                IrregularStudentTermLimit = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_STUDENT_TERM_LIMIT)),

                //Curso desaprobado sin cambio de curricula
                //model.DisaprovedCourseModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_MODALITY));
                //model.CostPerDisaprovedCourseCredit = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CREDIT_COST));
                //model.DisaprovedCourseProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_PROCEDURE);

                ////Curso desaprobado con cambio de curricula
                //model.DisaprovedCourseWithCurriculumChangeModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CURRICULUM_CHANGE_MODALITY));
                //model.CostPerDisaprovedCourseWithCurriculumChangeCredit = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CURRICULUM_CHANGE_CREDIT_COST));
                //model.DisaprovedCourseWithCurriculumChangeProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CURRICULUM_CHANGE_PROCEDURE);

                //Matricula especial
                SpecialEnrollmentModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_MODALITY)),
                SpecialEnrollmentProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_PROCEDURE),
                CostPerSpecialEnrollmentCredit = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_CREDIT_COST)),

                //Matrícula extemporanea
                //model.ExtemporaneousEnrollmentSurcharge = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_SURCHARGE));
                ExtemporaneousEnrollmentSurchargeProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_SURCHARGE_PROCEDURE),
                ExtemporaneousEnrollmentModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_MODALITY)),

                PedagogicalHourTime = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME)),
                InstitutionRUC = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_RUC),
                InstitutionName = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_NAME),
                InstitutionCode = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_CODE),
                InstitutionPhoneNumber = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_PHONENUMBER),
                InstitutionEmail = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_EMAIL),
                InstitutionAcronym = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_ACRONYM),
                InstitutionWebsite = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_WEBSITE),
                JobExchangeWebsite = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.JOBEXCHANGE_WEBSITE),
                InstitutionAddress = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_ADDRESS),
                InstitutionValidity = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_VALIDITY),
                InstitutionINEICode = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_INEI_CODE),
                InstitutionGradeCode = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_GRADE_CODE),
                InstitutionManagementType = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_MANAGEMENT_TYPE),
                InstitutionConstitutionType = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_CONSTITUIION_TYPE),
                InstitutionAuthorizationType = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_AUTHORIZATION_TYPE),

                AcademicYearDispersion = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION)),
                AcademicYearDispersionAdmin = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION_ADMIN)),

                MinimumGradingScale = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.MINIMUM_GRADING_SCALE)),
                MaximumGradingScale = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.MAXIMUM_GRADING_SCALE)),
                DisplayAverageGradeByEvaluationType = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DISPLAY_AVERAGE_GRADE_BY_EVALUATION_TYPE)),

                TermCreditsModality = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.TERM_CREDITS_MODALITY)),
                RegularMaximumCredits = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_MAXIMUM_CREDITS)),

                EnrollmentPaymentMethod = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD)),

                ReservationProcedure = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.RESERVATION_PROCEDURE),

                EnrollmentTurnOnlyForRegular = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_TURN_ONLY_FOR_REGULAR)),

                ////Curso desaprobado con cambio de curricula
                //SecondTimeCourseModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_TIME_COURSE_MODALITY)),
                //SecondTimeCourseTotalCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_TIME_COURSE_TOTAL_COST_CONCEPT),
                //SecondTimeCourseCreditCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_TIME_COURSE_CREDIT_COST_CONCEPT),

                //ThirdTimeCourseModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.THIRD_TIME_COURSE_MODALITY)),
                //ThirdTimeCourseTotalCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.THIRD_TIME_COURSE_TOTAL_COST_CONCEPT),
                //ThirdTimeCourseCreditCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.THIRD_TIME_COURSE_CREDIT_COST_CONCEPT),

                //FourthTimeCourseModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FOURTH_TIME_COURSE_MODALITY)),
                //FourthTimeCourseTotalCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FOURTH_TIME_COURSE_TOTAL_COST_CONCEPT),
                //FourthTimeCourseCreditCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FOURTH_TIME_COURSE_CREDIT_COST_CONCEPT),

                //EnableParallelCourses = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_PARALLEL_COURSES)),
                FirstParallelCourseQuantity = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FIRST_PARALLEL_COURSE_QUANTITY)),
                SecondParallelCourseQuantity = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_PARALLEL_COURSE_QUANTITY)),
                FirstParallelCourseAcademicYear = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FIRST_PARALLEL_COURSE_ACADEMIC_YEAR)),
                SecondParallelCourseAcademicYear = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_PARALLEL_COURSE_ACADEMIC_YEAR)),

                /**MANAGEABLE CODE**/
                StudentCodeFormat = GetConfigurationValue(values, ConstantHelpers.Configuration.Enrollment.NEW_STUDENT_CODE_FORMAT),
                /****/

                EnableChannels = bool.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION)),

                DirectedCourseCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DIRECTED_COURSE_COST_CONCEPT),
                ReentryCostConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REENTRY_COST_CONCEPT),
                AllowTeacherTimeCrossing = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.ALLOW_TEACHER_TIME_CROSSING)),

                EnableStudentGroupSelection = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_STUDENT_GROUP_SELECTION)),

                RequireEnrollmentReception = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_ENROLLMENT_RECEPTION)),

                EnableCreditsForLowGradeStudents = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CREDITS_FOR_LOW_GRADE_STUDENTS)),
                LowGradeStudentsMaximumGrade = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LOW_GRADE_STUDENTS_MAXIMUM_GRADE)),
                LowGradeStudentsCredits = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LOW_GRADE_STUDENTS_CREDITS)),

                EnableMultipleGradesEquivalence = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_MULTIPLE_GRADES_EQUIVALENCE)),
                EnableDisapprovedCourseEquivalence = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_DISAPPROVED_COURSE_EQUIVALENCE)),

                RequireAllCoursesForEntrants = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_ALL_COURSES_FOR_ENTRANTS)),
                ValidateOnlyCurrentPaymentsEnrollment = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.VALIDATE_ONLY_CURRENT_PAYMENTS_ENROLLMENT)),
                LimitEnrollmentToStudentCampus = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LIMIT_ENROLLMENT_TO_STUDENT_CAMPUS)),

                EnablePaymentExtraAcademicYears = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS)),
                PaymentExtraAcademicYearsConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS_CONCEPT),
                ExtraAcademicYearsGracePeriod = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTRA_ACADEMIC_YEARS_GRACE_PERIOD)),

                ExoneratedCourseAverageGrade = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_AVERAGE_GRADE)),
                ExoneratedCourseConcept = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_CONCEPT),
                ExoneratedCourseStartDate = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_START_DATE),
                ExoneratedCourseEndDate = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_END_DATE),

                AllowStudentEnrollmentReset = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ALLOW_STUDENT_ENROLLMENT_RESET)),
                IncludeCreditsAcademicYearCalculation = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.INCLUDE_CREDITS_TO_ENROLL_IN_ACADEMIC_YEAR_CALCULATION)),

                SummerCourseCountsTry = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY)),

                EnableStudentStatusByGrade = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_STUDENT_STATUS_BY_GRADE)),
                UnbeatenStudentLessThanGrade = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_LESS_THAN_GRADE)),
                HighPerformanceStudentMinGrade = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.HIGH_PERFORMANCE_STUDENT_MIN_GRADE)),
                RegularStudentMinGrade = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_STUDENT_MIN_GRADE)),
                RepeaterStudentLessThanGrade = decimal.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REPEATER_STUDENT_LESS_THAN_GRADE)),

                SanctionedStudentTermsToStudy = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SANCTIONED_STUDENT_TERMS_TO_STUDY)),

                RequiredStudentPortfolio = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRED_STUDENT_PORTFOLIO)),

            };

            var enabledPreEnrollmentSurvey = Guid.TryParse(GetConfigurationValue(values, ConstantHelpers.Configuration.Enrollment.PRE_ENROLLMENT_SURVEY), out var preEnrollmentSurvey);

            model.EnabledPreEnrollmentSurvey = enabledPreEnrollmentSurvey;
            if (enabledPreEnrollmentSurvey)
                model.PreEnrollmentSurvey = $"{preEnrollmentSurvey}";


            if (model.ExtraCreditsModality == ConstantHelpers.Configuration.Enrollment.ExtraCreditModality.UNBEATEN_STUDENTS)
            {
                model.ExtraCreditConfigurations = (await _extraCreditConfigurationService.GetAll())
                    .Select(x => new ExtraCreditConfigurationViewModel
                    {
                        Id = x.Id,
                        Name = x.AverageGradeStart.HasValue ? $"{x.AverageGradeStart} - {x.AverageGradeEnd}" : $"",
                        Credits = x.Credits,
                        Start = x.AverageGradeStart,
                        End = x.AverageGradeEnd,
                        MeritType = x.MeritType
                    }).ToList();
            }
            else
            {
                model.ExtraCreditConfigurations = (await _extraCreditConfigurationService.GetAll())
                    .Select(x => new ExtraCreditConfigurationViewModel
                    {
                        Id = x.Id,
                        Name = x.MeritType.HasValue ? ConstantHelpers.ACADEMIC_ORDER.VALUES[x.MeritType.Value] : $"",
                        Credits = x.Credits,
                        Start = x.AverageGradeStart,
                        End = x.AverageGradeEnd,
                        MeritType = x.MeritType
                    }).ToList();

                if (model.ExtraCreditConfigurations.Count == 0)
                {
                    model.ExtraCreditConfigurations.AddRange(new List<ExtraCreditConfigurationViewModel>()
                    {
                        new ExtraCreditConfigurationViewModel
                        {
                            Name = ConstantHelpers.ACADEMIC_ORDER.VALUES[ConstantHelpers.ACADEMIC_ORDER.UPPER_THIRD],
                            Credits = 0,
                            MeritType = ConstantHelpers.ACADEMIC_ORDER.UPPER_THIRD
                        },
                        new ExtraCreditConfigurationViewModel
                        {
                            Name = ConstantHelpers.ACADEMIC_ORDER.VALUES[ConstantHelpers.ACADEMIC_ORDER.UPPER_FIFTH],
                            Credits = 0,
                            MeritType = ConstantHelpers.ACADEMIC_ORDER.UPPER_FIFTH
                        },
                        new ExtraCreditConfigurationViewModel
                        {
                            Name = ConstantHelpers.ACADEMIC_ORDER.VALUES[ConstantHelpers.ACADEMIC_ORDER.UPPER_TENTH],
                            Credits = 0,
                            MeritType = ConstantHelpers.ACADEMIC_ORDER.UPPER_TENTH
                        }
                    });
                }
            }

            model.AverageGradeCredits = (await _averageGradeCreditConfigurationService.GetAll())
               .Select(x => new AverageGradeCreditsViewModel
               {
                   Id = x.Id,
                   Name = x.Name,
                   Credits = x.Credits,
                   Start = x.AverageGradeStart,
                   End = x.AverageGradeEnd,
                   GreaterThan = x.GreaterThan,
                   LessThan = x.LessThan
               }).ToList();

            ViewData["Integrated"] = integrated;

            return View(model);
        }
        /// <summary>
        /// Método para actualizar la información de las variables de configuración
        /// </summary>
        /// <param name="model">Parámetros de configuración</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADMISSION_TYPE, model.AdmissionEnrollmentType.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.MINUTES_BETWEEN_SHIFTS, model.MinutesBetweenShifts.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.RESERVATION_TIME_LIMIT, model.ReservationTimeLimit.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_STUDENT_INFORMATION_UPDATE, model.RequireStudentInformation.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.RESERVATION_RENEWABLE_PER_SEMESTER, model.ReservationRenewable.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT, model.DisapprovedCoursesLimit.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTRA_CREDITS_MODALITY, model.ExtraCreditsModality.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENTS_CREDITS_BY_RANGE, model.UnbeatenStudentsCreditsByRange.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_CREDITS, model.UnbeatenStudentCredits.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADMISSION_ENROLLMENT_PROCEDURE, model.AdmissionEnrollmentProcedure);

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE, model.RegularEnrollmentProcedure);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATE_REGULAR_STUDENTS_FROM_PAYMENT, model.ExonerateRegularStudentsFromPayment.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_ENROLLMENT_PROCEDURE, model.UnbeatenStudentEnrollmentProcedure);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_MULTIPLE_GRADES_EQUIVALENCE, model.EnableMultipleGradesEquivalence.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_DISAPPROVED_COURSE_EQUIVALENCE, model.EnableDisapprovedCourseEquivalence.ToString());

            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_MODALITY, model.DisaprovedCourseModality.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CREDIT_COST, model.CostPerDisaprovedCourseCredit.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_PROCEDURE, model.DisaprovedCourseProcedure);

            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CURRICULUM_CHANGE_MODALITY, model.DisaprovedCourseWithCurriculumChangeModality.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CURRICULUM_CHANGE_CREDIT_COST, model.CostPerDisaprovedCourseWithCurriculumChangeCredit.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DISAPROVED_COURSE_CURRICULUM_CHANGE_PROCEDURE, model.DisaprovedCourseWithCurriculumChangeProcedure);

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_PROCEDURE, model.SpecialEnrollmentProcedure);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_MODALITY, model.SpecialEnrollmentModality.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_CREDIT_COST, model.CostPerSpecialEnrollmentCredit.ToString());

            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_SURCHARGE, model.ExtemporaneousEnrollmentSurcharge.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_SURCHARGE_PROCEDURE, model.ExtemporaneousEnrollmentSurchargeProcedure);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_MODALITY, model.ExtemporaneousEnrollmentModality.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME, model.PedagogicalHourTime.ToString());


            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_STUDENT_TERM_LIMIT, model.IrregularStudentTermLimit.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_WEIGHTED_AVERAGE, model.UnbeatenStudentWeightedAverage.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRED_STUDENT_PORTFOLIO, model.RequiredStudentPortfolio.ToString());


            if (model.EnrollmentLoginBackgroundImage != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var imagePath = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.LOGIN_BACKGROUND_IMAGE);

                if (!string.IsNullOrEmpty(imagePath))
                    await storage.TryDelete(imagePath, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION);

                var fileUrl = await storage.UploadFile(model.EnrollmentLoginBackgroundImage.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION,
                    Path.GetExtension(model.EnrollmentLoginBackgroundImage.FileName));

                await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.Enrollment.LOGIN_BACKGROUND_IMAGE, fileUrl);
            }


            if (model.EnabledPreEnrollmentSurvey)
            {
                await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.PRE_ENROLLMENT_SURVEY, model.PreEnrollmentSurvey.ToString());
            }
            else
            {
                await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.PRE_ENROLLMENT_SURVEY, "");
            }
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_RUC, model.InstitutionRUC);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_NAME, model.InstitutionName);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_PHONENUMBER, model.InstitutionPhoneNumber);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_CODE, model.InstitutionCode);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_EMAIL, model.InstitutionEmail);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_ADDRESS, model.InstitutionAddress);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_ACRONYM, model.InstitutionAcronym);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_WEBSITE, model.InstitutionWebsite);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_VALIDITY, model.InstitutionValidity);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_MANAGEMENT_TYPE, model.InstitutionManagementType);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_CONSTITUIION_TYPE, model.InstitutionConstitutionType);

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.JOBEXCHANGE_WEBSITE, model.JobExchangeWebsite);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_INEI_CODE, model.InstitutionINEICode);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_GRADE_CODE, model.InstitutionGradeCode);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_AUTHORIZATION_TYPE, model.InstitutionAuthorizationType);

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION, model.AcademicYearDispersion.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION_ADMIN, model.AcademicYearDispersionAdmin.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DISPLAY_AVERAGE_GRADE_BY_EVALUATION_TYPE, model.DisplayAverageGradeByEvaluationType.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.MINIMUM_GRADING_SCALE, model.MinimumGradingScale.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.MAXIMUM_GRADING_SCALE, model.MaximumGradingScale.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.TERM_CREDITS_MODALITY, model.TermCreditsModality.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_MAXIMUM_CREDITS, model.RegularMaximumCredits.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD, model.EnrollmentPaymentMethod.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.RESERVATION_PROCEDURE, model.ReservationProcedure);

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_TURN_ONLY_FOR_REGULAR, model.EnrollmentTurnOnlyForRegular.ToString());

            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_TIME_COURSE_MODALITY, model.SecondTimeCourseModality.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_TIME_COURSE_TOTAL_COST_CONCEPT, model.SecondTimeCourseTotalCostConcept);
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_TIME_COURSE_CREDIT_COST_CONCEPT, model.SecondTimeCourseCreditCostConcept);

            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.THIRD_TIME_COURSE_MODALITY, model.ThirdTimeCourseModality.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.THIRD_TIME_COURSE_TOTAL_COST_CONCEPT, model.ThirdTimeCourseTotalCostConcept);
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.THIRD_TIME_COURSE_CREDIT_COST_CONCEPT, model.ThirdTimeCourseCreditCostConcept);

            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FOURTH_TIME_COURSE_MODALITY, model.FourthTimeCourseModality.ToString());
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FOURTH_TIME_COURSE_TOTAL_COST_CONCEPT, model.FourthTimeCourseTotalCostConcept);
            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FOURTH_TIME_COURSE_CREDIT_COST_CONCEPT, model.FourthTimeCourseCreditCostConcept);

            //await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_PARALLEL_COURSES, model.EnableParallelCourses.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FIRST_PARALLEL_COURSE_QUANTITY, model.FirstParallelCourseQuantity.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_PARALLEL_COURSE_QUANTITY, model.SecondParallelCourseQuantity.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.FIRST_PARALLEL_COURSE_ACADEMIC_YEAR, model.FirstParallelCourseAcademicYear.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SECOND_PARALLEL_COURSE_ACADEMIC_YEAR, model.SecondParallelCourseAcademicYear.ToString());


            /**MANAGEABLE CODE**/
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.NEW_STUDENT_CODE_FORMAT, model.StudentCodeFormat);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.NEW_STUDENT_CODE_USE_DOCUMENT, model.NewStudentCodeUseDocument.ToString());

            /****/
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION, model.EnableChannels.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DIRECTED_COURSE_COST_CONCEPT, model.DirectedCourseCostConcept == null ? "" : model.DirectedCourseCostConcept.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REENTRY_COST_CONCEPT, model.ReentryCostConcept == null ? "" : model.ReentryCostConcept.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.ALLOW_TEACHER_TIME_CROSSING, model.AllowTeacherTimeCrossing.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_STUDENT_GROUP_SELECTION, model.EnableStudentGroupSelection.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_ENROLLMENT_RECEPTION, model.RequireEnrollmentReception.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CREDITS_FOR_LOW_GRADE_STUDENTS, model.EnableCreditsForLowGradeStudents.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LOW_GRADE_STUDENTS_MAXIMUM_GRADE, model.LowGradeStudentsMaximumGrade.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LOW_GRADE_STUDENTS_CREDITS, model.LowGradeStudentsCredits.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_ALL_COURSES_FOR_ENTRANTS, model.RequireAllCoursesForEntrants.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS, model.EnablePaymentExtraAcademicYears.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS_CONCEPT, model.PaymentExtraAcademicYearsConcept);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTRA_ACADEMIC_YEARS_GRACE_PERIOD, model.ExtraAcademicYearsGracePeriod.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_AVERAGE_GRADE, model.ExoneratedCourseAverageGrade.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_CONCEPT, model.ExoneratedCourseConcept);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_START_DATE, model.ExoneratedCourseStartDate);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_END_DATE, model.ExoneratedCourseEndDate);

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.VALIDATE_ONLY_CURRENT_PAYMENTS_ENROLLMENT, model.ValidateOnlyCurrentPaymentsEnrollment.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LIMIT_ENROLLMENT_TO_STUDENT_CAMPUS, model.LimitEnrollmentToStudentCampus.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ALLOW_STUDENT_ENROLLMENT_RESET, model.AllowStudentEnrollmentReset.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.INCLUDE_CREDITS_TO_ENROLL_IN_ACADEMIC_YEAR_CALCULATION, model.IncludeCreditsAcademicYearCalculation.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY, model.SummerCourseCountsTry.ToString());

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_STUDENT_STATUS_BY_GRADE, model.EnableStudentStatusByGrade.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_LESS_THAN_GRADE, model.UnbeatenStudentLessThanGrade.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.HIGH_PERFORMANCE_STUDENT_MIN_GRADE, model.HighPerformanceStudentMinGrade.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_STUDENT_MIN_GRADE, model.RegularStudentMinGrade.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REPEATER_STUDENT_LESS_THAN_GRADE, model.RepeaterStudentLessThanGrade.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SANCTIONED_STUDENT_TERMS_TO_STUDY, model.SanctionedStudentTermsToStudy.ToString());

            var concepts = await _disapprovedCourseConceptService.GetAll();
            await _disapprovedCourseConceptService.DeleteRange(concepts);

            if (model.Concepts.Any())
            {
                var newConcepts = new List<DisapprovedCourseConcept>();

                foreach (var item in model.Concepts)
                {
                    var concept = new DisapprovedCourseConcept
                    {
                        ConceptId = item.ConceptId,
                        IsCostPerCredit = item.IsCostPerCredit,
                        Try = item.Try,
                        AdmissionTypeId = item.AdmissionTypeId,
                        //PaymentCategoryId = item.PaymentCategoryId
                    };

                    newConcepts.Add(concept);
                }

                await _disapprovedCourseConceptService.InsertRange(newConcepts);
            }


            await _extraCreditConfigurationService.DeleteAll();
            if (model.ExtraCreditConfigurations != null && model.ExtraCreditConfigurations.Any())
            {
                var creditsConfigurations = new List<ExtraCreditConfiguration>();

                foreach (var item in model.ExtraCreditConfigurations)
                {
                    var extraCreditConfiguration = new ExtraCreditConfiguration
                    {
                        AverageGradeStart = item.Start,
                        AverageGradeEnd = item.End,
                        Credits = item.Credits,
                        MeritType = item.MeritType
                    };

                    creditsConfigurations.Add(extraCreditConfiguration);
                }

                await _extraCreditConfigurationService.InsertRange(creditsConfigurations);
            }

            await _averageGradeCreditConfigurationService.DeleteAll();
            if (model.AverageGradeCredits != null && model.AverageGradeCredits.Any())
            {
                var averageGradeCredits = new List<AverageGradeCreditConfiguration>();

                foreach (var item in model.AverageGradeCredits)
                {
                    var averageGradeCredit = new AverageGradeCreditConfiguration
                    {
                        AverageGradeStart = item.Start,
                        AverageGradeEnd = item.End,
                        Credits = item.Credits,
                        GreaterThan = item.GreaterThan,
                        LessThan = item.LessThan,
                        Name = item.Name
                    };

                    averageGradeCredits.Add(averageGradeCredit);
                }

                await _averageGradeCreditConfigurationService.InsertRange(averageGradeCredits);
            }

            return Ok();
        }
        /// <summary>
        /// Retorna la lista de conceptos asignados a las asignaturas desaprobadas
        /// </summary>
        /// <returns>Lista de conceptos</returns>
        [HttpGet("conceptos-cursos/get")]
        public async Task<IActionResult> GetDisapprovedCourseConcepts()
        {
            var concepts = await _disapprovedCourseConceptService.GetAll();

            var result = concepts
                .Select(x => new
                {
                    x.Id,
                    x.ConceptId,
                    x.Concept.Description,
                    x.Try,
                    x.IsCostPerCredit,
                    x.AdmissionTypeId,
                    AdmissionType = x.AdmissionTypeId.HasValue ? x.AdmissionType.Name : ""
                }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de créditos extra según configuración
        /// </summary>
        /// <returns>Lista de créditos extra</returns>
        [HttpGet("creditos-extra/get")]
        public async Task<IActionResult> GetExtraCreditsConfigurations()
        {
            var result = await _extraCreditConfigurationService.GetDataDatatable();
            return Ok(result);
        }
        /// <summary>
        /// Método privado que permite actualizar una variable de configuración
        /// </summary>
        /// <param name="key">Llave única del registro</param>
        /// <param name="value">Nuevo valor de configuración</param>
        private async Task UpdateConfigurationValue(string key, string value)
        {
            if (value != null)
            {
                Configuration configuration = await _configurationService.GetByKey(key);

                if (configuration != null)
                {
                    configuration.Value = value;
                }
                else
                {
                    configuration = new Configuration
                    {
                        Key = key,
                        Value = value
                    };
                    await _configurationService.Add(configuration);
                }

                await _configurationService.Update(configuration);
            }
        }
        /// <summary>
        /// Retorna el valor de una variable de configuración
        /// </summary>
        /// <param name="list">Lista de valores actuales</param>
        /// <param name="key">Variable de configuración a buscar</param>
        /// <returns>Valor de la variable</returns>
        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :

                CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];
        }

        #region Gestión de Manuales
        [HttpGet("manuales/get")]
        public async Task<IActionResult> GetManuals(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _roleManualService.GetDataDatatable(sentParameters, ConstantHelpers.Solution.Enrollment, search);
            return Ok(result);
        }

        [HttpPost("manuales/crear")]
        public async Task<IActionResult> InsertManual([Bind(Prefix = "CreateManual")] RoleManualViewModel model)
        {
            var manuals = await _roleManualService.GetAllBySolution(ConstantHelpers.Solution.Enrollment);
            if (manuals.Any(x => x.RoleId == model.RoleId))
                return BadRequest("Ya existe un manual para el rol seleccionado");
            if (model.ManualFile == null)
                return BadRequest("Debe seleccionar un archivo");

            var manual = new RoleManual
            {
                RoleId = model.RoleId,
                Solution = ConstantHelpers.Solution.Enrollment,
            };
            var role = await _roleService.Get(model.RoleId);
            var fileName = $"{ConstantHelpers.Solution.Values[ConstantHelpers.Solution.Enrollment]} - {role.Name}".RemoveAccents();
            var storage = new CloudStorageService(_storageCredentials);
            manual.FileUrl = await storage.UploadFile(model.ManualFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS,
                fileName, Path.GetExtension(model.ManualFile.FileName), null);

            await _roleManualService.Insert(manual);
            return Ok();
        }

        [HttpPost("manuales/actualizar")]
        public async Task<IActionResult> UpdateManual([Bind(Prefix = "EditManual")] RoleManualViewModel model)
        {
            var manuals = await _roleManualService.GetAllBySolution(ConstantHelpers.Solution.Enrollment);
            if (manuals.Any(x => x.Id != model.Id && x.RoleId == model.RoleId))
                return BadRequest("Ya existe un manual para el rol seleccionado");

            var manual = await _roleManualService.Get(model.Id);
            manual.RoleId = model.RoleId;

            if (model.ManualFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(manual.FileUrl, ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS);

                var role = await _roleService.Get(model.RoleId);
                var fileName = $"{ConstantHelpers.Solution.Values[ConstantHelpers.Solution.Enrollment]} - {role.Name}".RemoveAccents();

                manual.FileUrl = await storage.UploadFile(model.ManualFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS,
                    fileName, Path.GetExtension(model.ManualFile.FileName), null);
            }

            await _roleManualService.Update(manual);
            return Ok();
        }

        [HttpPost("manuales/eliminar")]
        public async Task<IActionResult> DeleteManual(Guid id)
        {
            var manual = await _roleManualService.Get(id);
            var storage = new CloudStorageService(_storageCredentials);
            await storage.TryDelete(manual.FileUrl, ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS);
            await _roleManualService.DeleteById(id);
            return Ok();
        }
        #endregion
    }
}
