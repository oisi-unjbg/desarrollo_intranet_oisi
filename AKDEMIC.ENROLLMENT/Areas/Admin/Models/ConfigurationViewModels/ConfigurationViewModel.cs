using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        [Display(Name = "Límite de cursos desaprobados para ser irregular (Más cursos = repitentes)")]
        public int DisapprovedCoursesLimit { get; set; }

        [Display(Name = "Dispersión en minutos entre turnos de matrícula")]
        public int MinutesBetweenShifts { get; set; }

        [Display(Name = "Tipo de Matrícula de Admisión")]
        public byte AdmissionEnrollmentType { get; set; }

        [Display(Name = "Solicitar actualizar información del estudiante al matricularse")]
        public bool RequireStudentInformation { get; set; }

        [Display(Name = "Tiempo máximo de reserva de matrícula")]
        public int ReservationTimeLimit { get; set; }

        [Display(Name = "Reserva de matrícula renovable por semestre")]
        public bool ReservationRenewable { get; set; }

        [Display(Name = "Modalidad para ampliación de créditos")]
        public int ExtraCreditsModality { get; set; }

        public List<ExtraCreditConfigurationViewModel> ExtraCreditConfigurations { get; set; }

        public List<AverageGradeCreditsViewModel> AverageGradeCredits { get; set; }

        [Display(Name = "Adicionar créditos en base al promedio")]
        public bool UnbeatenStudentsCreditsByRange { get; set; }

        [Display(Name = "Cantidad de créditos disponibles para estudiantes invictos")]
        public decimal UnbeatenStudentCredits { get; set; }

        //Matrícula para estudiantes ingresantes
        [Display(Name = "Costo fijo por todos los cursos")]
        public string AdmissionEnrollmentProcedure { get; set; }

        //Matrícula para estudiantes regulares
        [Display(Name = "Exonerar del pago a los estudiantes con todos los cursos aprobados")]
        public bool ExonerateRegularStudentsFromPayment { get; set; }

        [Display(Name = "Costo fijo por todos los cursos")]
        public string RegularEnrollmentProcedure { get; set; }

        [Display(Name = "Costo fijo por todos los cursos para estudiantes invictos")]
        public string UnbeatenStudentEnrollmentProcedure { get; set; }
        //Matricula para estudiantes irregular
        [Display(Name = "Nro. máximo de semestres consecutivos en RIESGO ACADÉMICO")]
        public int IrregularStudentTermLimit { get; set; }

        //Curso desaprobado sin cambio de curricula
        //[Display(Name = "Pago por derecho de Matrícula para casos de Segunda, Tercera o Cuarta Matrícula sin cambio de currículo. (Costo por cada asignatura desaprobada)")]
        //public byte DisaprovedCourseModality { get; set; }

        //[Display(Name = "Costo Variable por crédito")]
        //public decimal CostPerDisaprovedCourseCredit { get; set; }

        //[Display(Name = "Costo fijo por curso")]
        //public string DisaprovedCourseProcedure { get; set; }

        ////Curso desaprobado con cambio de curricula
        //[Display(Name = "Pago por derecho de Matrícula para casos de Segunda, Tercera o Cuarta Matrícula con cambio de currículo. (Costo por cada asignatura desaprobada)")]
        //public byte DisaprovedCourseWithCurriculumChangeModality { get; set; }

        //[Display(Name = "Costo Variable por crédito")]
        //public decimal CostPerDisaprovedCourseWithCurriculumChangeCredit { get; set; }

        //[Display(Name = "Costo fijo por curso")]
        //public string DisaprovedCourseWithCurriculumChangeProcedure { get; set; }

        //Matricula irregular menor a 12 creditos
        [Display(Name = "Pago por derecho de Matrícula para casos de matrícula especial por ciclo menor a 12 créditos")]
        public byte SpecialEnrollmentModality { get; set; }

        [Display(Name = "Costo fijo por todos los cursos")]
        public string SpecialEnrollmentProcedure { get; set; }

        [Display(Name = "Costo Variable por crédito")]
        public decimal CostPerSpecialEnrollmentCredit { get; set; }

        //Recargo extemporaneo
        [Display(Name = "Pago por derecho de Matrícula Extemporánea")]
        public byte ExtemporaneousEnrollmentModality { get; set; }

        [Display(Name = "Concepto relacionado a la Matrícula Extemporánea")]
        public string ExtemporaneousEnrollmentSurchargeProcedure { get; set; }

        //[Display(Name = "Recargo por matrícula extemporánea")]
        //public decimal ExtemporaneousEnrollmentSurcharge { get; set; }

        [Display(Name = "Tiempo por hora pedagógica")]
        public int PedagogicalHourTime { get; set; }

        public List<DisapprovedCourseViewModel> Concepts { get; set; } = new List<DisapprovedCourseViewModel>();

        public List<string> NewEvaluations { get; set; }

        [Display(Name = "Siglas de la Institución")]
        [StringLength(10, ErrorMessage = "El campo no puede exceder {0} caracteres.")]
        public string InstitutionAcronym { get; set; }

        [Display(Name = "Nombre de la Institución")]
        [StringLength(300, ErrorMessage = "El campo no puede exceder {0} caracteres.")]
        public string InstitutionName { get; set; }

        [Display(Name = "Teléfono de la Institución")]
        [StringLength(10, ErrorMessage = "El campo no puede exceder {0} caracteres.")]
        public string InstitutionPhoneNumber { get; set; }

        [Display(Name = "RUC")]
        [StringLength(maximumLength: 11, MinimumLength = 11, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.STRING_LENGTH)]
        public string InstitutionRUC { get; set; }

        [Display(Name = "Tipo de Autorización")]
        public string InstitutionAuthorizationType { get; set; }

        [Display(Name = "Vigencia")]
        public string InstitutionValidity { get; set; }

        [Display(Name = "Tipo Gestión")]
        public string InstitutionManagementType { get; set; }

        [Display(Name = "Tipo Constittución")]
        public string InstitutionConstitutionType { get; set; }

        [Display(Name = "Dirección legal")]
        [StringLength(500, ErrorMessage = "El campo no puede exceder {0} caracteres.")]
        public string InstitutionAddress { get; set; }

        [Display(Name = "Correo Institucional")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        [StringLength(100, ErrorMessage = "El campo no puede exceder {0} caracteres.")]
        public string InstitutionEmail { get; set; }

        [Display(Name = "Código")]
        public string InstitutionCode { get; set; }

        [Display(Name = "Código Grados")]
        public string InstitutionGradeCode { get; set; }

        [Display(Name = "Código INEI")]
        public string InstitutionINEICode { get; set; }

        [Display(Name = "Sitio Web")]
        [StringLength(200, ErrorMessage = "El campo no puede exceder {0} caracteres.")]
        public string InstitutionWebsite { get; set; }

        [Display(Name = "Sitio Bolsa Laboral")]
        [StringLength(200, ErrorMessage = "El campo no puede exceder {0} caracteres.")]
        public string JobExchangeWebsite { get; set; }

        [Display(Name = "Dispersión máxima de ciclos entre cursos (estudiante)")]
        public int AcademicYearDispersion { get; set; }

        [Display(Name = "Dispersión máxima de ciclos entre cursos (coord.)")]
        public int AcademicYearDispersionAdmin { get; set; }

        [Display(Name = "Mostrar sub-promedio por tipo de evaluación")]
        public bool DisplayAverageGradeByEvaluationType { get; set; }

        [Display(Name = "Rango de notas en la escala de calificaciones")]
        public int MinimumGradingScale { get; set; }

        [Display(Name = "Nota máxima en la escala de calificaciones")]
        public int MaximumGradingScale { get; set; }

        [Display(Name = "Modalidad de máximo de créditos a llevar por un estudiante regular")]
        public int TermCreditsModality { get; set; }

        [Display(Name = "Máximo de créditos")]
        public decimal RegularMaximumCredits { get; set; }

        [Display(Name = "Modalidad de pago antes o despues de matricularse (proforma)")]
        public byte EnrollmentPaymentMethod { get; set; }

        [Display(Name = "Costo de la reserva de matrícula")]
        public string ReservationProcedure { get; set; }

        [Display(Name = "Generar turno de matrícula solo para estudiantes regulares e invictos")]
        public bool EnrollmentTurnOnlyForRegular { get; set; }

        [Display(Name = "Pago por derecho de Matrícula para casos de Segunda Matrícula. (Costo por cada asignatura desaprobada)")]
        public byte SecondTimeCourseModality { get; set; }

        [Display(Name = "Costo fijo por cada asignatura")]
        public string SecondTimeCourseTotalCostConcept { get; set; }

        [Display(Name = "Costo por crédito desaprobado")]
        public string SecondTimeCourseCreditCostConcept { get; set; }

        [Display(Name = "Pago por derecho de Matrícula para casos de Tercera Matrícula. (Costo por cada asignatura desaprobada)")]
        public byte ThirdTimeCourseModality { get; set; }

        [Display(Name = "Costo fijo por cada asignatura")]
        public string ThirdTimeCourseTotalCostConcept { get; set; }

        [Display(Name = "Costo por crédito desaprobado")]
        public string ThirdTimeCourseCreditCostConcept { get; set; }

        ///
        [Display(Name = "Pago por derecho de Matrícula para casos de Cuarta Matrícula. (Costo por cada asignatura desaprobada)")]
        public byte FourthTimeCourseModality { get; set; }

        [Display(Name = "Costo fijo por cada asignatura")]
        public string FourthTimeCourseTotalCostConcept { get; set; }

        [Display(Name = "Costo por crédito desaprobado")]
        public string FourthTimeCourseCreditCostConcept { get; set; }

        //[Display(Name = "Permitir matrícula en cursos paralelos")]
        //public bool EnableParallelCourses { get; set; }

        [Display(Name = "Ciclo")]
        public int FirstParallelCourseAcademicYear { get; set; }

        [Display(Name = "Cantidad de cursos")]
        public int FirstParallelCourseQuantity { get; set; }

        [Display(Name = "Ciclo")]
        public int SecondParallelCourseAcademicYear { get; set; }

        [Display(Name = "Cantidad de cursos")]
        public int SecondParallelCourseQuantity { get; set; }

        /**MANEGEABLE CODE**/
        [Display(Name = "Formato del código de estudiante")]
        public string StudentCodeFormat { get; set; }
        /****/
        [Display(Name = "Habilitar selección de canal en inscripción")]
        public bool EnableChannels { get; set; }

        [Display(Name = "Costo fijo por curso dirigido matriculado")]
        public string DirectedCourseCostConcept { get; set; }

        [Display(Name = "Cobro adicional por reincorporación")]
        public string ReentryCostConcept { get; set; }

        [Display(Name = "Permitir el cruce de horarios del mismo docente en la Gestión de Horarios")]
        public bool AllowTeacherTimeCrossing { get; set; }

        [Display(Name = "Permitir la selección de grupos de la sección desde la matrícula")]
        public bool EnableStudentGroupSelection { get; set; }

        [Display(Name = "¿La recepción de la ficha de matrícula será obligatoria?")]
        public bool RequireEnrollmentReception { get; set; }

        [Display(Name = "Habilitar créditos limitados para alumnos con bajo ponderado")]
        public bool EnableCreditsForLowGradeStudents { get; set; }

        [Display(Name = "Alumnos con ponderado menor o igual a")]
        public decimal LowGradeStudentsMaximumGrade { get; set; }

        [Display(Name = "Máximo de créditos disponibles")]
        public decimal LowGradeStudentsCredits { get; set; }

        [Display(Name = "Habilitar encuesta pre matrícula")]
        public bool EnabledPreEnrollmentSurvey { get; set; }
        [Display(Name = "Encuesta pre matricula")]
        public string PreEnrollmentSurvey { get; set; }

        [Display(Name = "Permitir el promedio de notas pasadas (reemplazar nota) en la Gestión de Equivalencias")]
        public bool EnableMultipleGradesEquivalence { get; set; }

        [Display(Name = "Permitir la equivalencia de Cursos Desaprobados")]
        public bool EnableDisapprovedCourseEquivalence { get; set; }

        [Display(Name = "Requerir todos los cursos de 1er ciclo en la matrícula de ingresantes")]
        public bool RequireAllCoursesForEntrants { get; set; }

        [Display(Name = "Validar pagos únicamente del periodo actual en la matrícula")]
        public bool ValidateOnlyCurrentPaymentsEnrollment { get; set; }

        [Display(Name = "Limitar la matrícula a secciones de su sede (se validará que tenga un horario en un aula de la sede)")]
        public bool LimitEnrollmentToStudentCampus { get; set; }

        [Display(Name = "Habilitar el cobro extra por ciclos regulares adicionales")]
        public bool EnablePaymentExtraAcademicYears { get; set; }

        [Display(Name = "Concepto del pago por ciclos extra")]
        public string PaymentExtraAcademicYearsConcept { get; set; }

        [Display(Name = "Ciclos de gracia")]
        public int ExtraAcademicYearsGracePeriod { get; set; }

        [Display(Name = "Rango de fechas para la matrícula en curso exonerado")]
        public string ExoneratedCourseStartDate { get; set; }
        [Display(Name = "Fecha fin para la matrícula en curso exonerado")]
        public string ExoneratedCourseEndDate { get; set; }
        [Display(Name = "Promedio ponderado requerido para la matrícula en curso exonerado")]
        public decimal ExoneratedCourseAverageGrade { get; set; }
        [Display(Name = "Concepto del pago por curso exonerado")]
        public string ExoneratedCourseConcept { get; set; }

        [Display(Name = "Permitir a los estudiantes rehacer su matrícula")]
        public bool AllowStudentEnrollmentReset { get; set; }

        [Display(Name = "Incluir los créditos a matricularse en el cálculo de ciclo del estudiante")]
        public bool IncludeCreditsAcademicYearCalculation { get; set; }

        public string EnrollmentLoginBackgroundImagePath { get; set; }

        [Display(Name = "Imagen de fondo del Login")]
        public IFormFile EnrollmentLoginBackgroundImage { get; set; }

        [Display(Name = "Considerar matrícula de verano como intento adicional de cursos desaprobados")]
        public bool SummerCourseCountsTry { get; set; }

        [Display(Name = "Habilitar cálculo de estado según promedio semestral")]
        public bool EnableStudentStatusByGrade { get; set; }

        [Display(Name = "Invictos: Promedio Ponderado aprobado menor a")]
        public decimal UnbeatenStudentLessThanGrade { get; set; }

        [Display(Name = "Alto rendimiento: Promedio Ponderado aprobado mayor o igual a")]
        public decimal HighPerformanceStudentMinGrade { get; set; }

        [Display(Name = "Regular: Promedio Ponderado mayor o igual a")]
        public decimal RegularStudentMinGrade { get; set; }

        [Display(Name = "Repitente: Promedio Ponderado menor a")]
        public decimal RepeaterStudentLessThanGrade { get; set; }

        [Display(Name = "Periodos Regulares para que retorne un Sancionado")]
        public int SanctionedStudentTermsToStudy { get; set; }

        [Display(Name = "Portafolio estudiante obligatorio")]
        public bool RequiredStudentPortfolio { get; set; }
        [Display(Name = "Usar documento como código de estudiante")]
        public bool NewStudentCodeUseDocument { get; set; }

        public RoleManualViewModel RoleManualFields { get; set; }
    }
}
