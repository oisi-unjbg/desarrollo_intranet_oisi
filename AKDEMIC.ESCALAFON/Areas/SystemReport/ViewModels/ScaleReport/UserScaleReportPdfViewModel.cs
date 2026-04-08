using System.Collections.Generic;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ScaleReport
{
    public class UserScaleReportPdfViewModelV2
    {
        public bool PERSONALINFO { get; set; } = false;
        public bool STUDY { get; set; } = false;
        public bool WORKEXPERIENCE { get; set; } = false;
        public bool WORKSITUATION { get; set; } = false;
        public bool CONTRACT { get; set; } = false;
        public bool NOMINATION { get; set; } = false;
        public bool PROMOTION { get; set; } = false;
        public bool DISPLACEMENT { get; set; } = false;
        public bool CHARGE { get; set; } = false;
        public bool MERITDEMERIT { get; set; } = false;
        public bool PAYEDLICENSE { get; set; } = false;
        public bool LICENSE { get; set; } = false;
        public bool COMMISSION { get; set; } = false;
        public bool ADMBORROWING { get; set; } = false;
        public bool FAMILYBONO { get; set; } = false;
        public bool OTHERBONO { get; set; } = false;
        public bool SCHOLARSHIP { get; set; } = false;
        public bool CESSATION { get; set; } = false;
        public bool INVESTIGATION { get; set; } = false;
        public bool QUINQUENIUM { get; set; } = false;

        #region Content
        public string ImagePathLogo { get; set; }
        public string Today { get; set; }
        public double TotalYears { get; set; }
        public double TotalMonths { get; set; }
        public double RemainingDays { get; set; }
        #endregion

        #region AQuienVaDirigidoHeader
        public string Title { get; set; }
        public string Name { get; set; }
        public string Charge { get; set; }
        public string Destiny { get; set; }
        public string ReportCode { get; set; }
        #endregion

        //Datos Personales
        public string FullName { get; set; }

        #region Estudios
        public List<StudyViewModel> TechnicalStudies { get; set; }
        public List<StudyViewModel> BachelorDegrees { get; set; }
        public List<StudyViewModel> ProfessionalTitles { get; set; }
        public List<StudyViewModel> SecondSpecialties { get; set; }
        public List<StudyViewModel> MasterDegrees { get; set; }
        public List<StudyViewModel> DoctoralDegrees { get; set; }
        #endregion

        //Trayectoria Laboral Anterior
        public List<ExperienciaLaboralAnterior> ExperienciasLaborales { get; set; }

        //Situacion Laboral
        public string JoinDate { get; set; }
        public string TeacherCondition { get; set; }

        public string Position { get; set; } //CargoActual
        public string PositionIssueAgency { get; set; } //Designacion
        public string Category { get; set; }
        public string Regime { get; set; }
        public string RegimeLegalRegulation { get; set; }
        public string RetirementSystemName { get; set; } //Regimen de Pensiones
        public string Faculty { get; set; } //Facultad

        //Contratos con la Universidad
        public List<Contrato> Contratos { get; set; }

        //Ingreso y Nombramiento ??
        public List<Contrato> Nombramientos { get; set; }

        //Ascensos
        public List<Contrato> Ascensos { get; set; }
        //Desplazamiento
        public List<Desplazamiento> Desplazamientos { get; set; }

        //Encargaturas
        public List<Encargatura> Encargaturas { get; set; }

        //Meritos y Demeritos
        public List<MeritosDemerito> MeritosDemeritos { get; set; }

        //Licencias con goce de haber
        public List<Licencia> LicenciasConGoze { get; set; }

        //Licencias sin goce de haber
        public List<Licencia> LicenciasSinGoze { get; set; }

        //Comision
        public List<Comision> Comisiones { get; set; }

        //Prestamos administrativos ??? no existe

        //Remuneracion Familiar
        public List<RemuneracionFamiliar> RemuneracionesFamiliares { get; set; }

        //Otras Bonificaciones ??

        //Becas Y/O Capacitacion ??

        //Ceses
        public List<Cese> Ceses { get; set; }

        //Proyecto e Investigaciones
        public List<Investigacion> Investigaciones { get; set; }

        //Reconocimiento de Tiempo de Servicio
        //Bonificacion Personal(QUINQUENIOS)
        public List<Quinquenio> Quinquenios { get; set; }

        //Proximo Quinquenio
        public string QuinquenioVigency { get; set; }

        //Permanencia en la Categoria - En contratos ??
        public List<Categoria> Categorias { get; set; }

    }

    public class UserScaleReportPdfViewModel
    {
        #region Content
        public string ImagePathLogo { get; set; }
        public string Today { get; set; }
        public double TotalYears { get; set; }
        public double TotalMonths { get; set; }
        public double RemainingDays { get; set; }
        #endregion

        #region AQuienVaDirigidoHeader
        public string Name { get; set; }
        public string Charge { get; set; }
        public string Destiny { get; set; }
        #endregion

        #region DatosPersonales
        public string FullName { get; set; }
        public string WorkerCode { get; set; }
        public string CivilStatus { get; set; }
        public string Birthplace { get; set; }
        #endregion

        #region Perfil Situacional
        public string LaborCategory { get; set; }
        public string LaborCondition { get; set; }
        public string Dedication { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string EntryModality { get; set; }
        public string EntryDate { get; set; }
        public string RetirementSystemName { get; set; }
        public string Tuition { get; set; } //Colegiatura
        public string Dni { get; set; }
        public string Birthday { get; set; }
        public string Age { get; set; }

        #endregion

        #region Estudios
        public List<StudyViewModel> TechnicalStudies { get; set; }
        public List<StudyViewModel> BachelorDegrees { get; set; }
        public List<StudyViewModel> ProfessionalTitles { get; set; }
        public List<StudyViewModel> SecondSpecialties { get; set; }
        public List<StudyViewModel> MasterDegrees { get; set; }
        public List<StudyViewModel> DoctoralDegrees { get; set; }
        #endregion

        //Carrera Laboral
        //Contratos
        public List<ContractsViewModel> Contracts { get; set; }

        //Licencias
        public List<AuthorizationViewModel> Licenses { get; set; }

        //Cargos Administrativos
        //Historioc
        public List<TermInformationViewModel> TermInformations { get; set; }

        //Record Laboral - Bonificación Personal
        public List<PersonalBonificationViewModel> PersonalBonifications { get; set; }

        //Familiares
        public List<FamilyDataViewModel> Family { get; set; }

        //Meritos
        public List<MeritViewModel> Merits { get; set; }

        //Demeritos
        public List<DemeritViewModel> Demerits { get; set; }


        #region OtrosAntiguos
        public string AcademicDepartment { get; set; }
        public string LaborRegimen { get; set; }
        public string LaborType { get; set; }
        public List<WorkExperienceViewModel> WorkExperiences { get; set; }
        //record-laboral
        public List<BenefitViewModel> Benefits { get; set; }
        //Investigaciones
        public List<InvestigationViewModel> Investigations { get; set; }
        //Evaluacion de DesempeñoLaboral
        public List<PerformanceEvaluationViewModel> PerformanceEvaluations { get; set; }
        //Permisos
        public List<AuthorizationViewModel> Permits { get; set; }
        //Vacaciones
        public List<AuthorizationViewModel> Vacations { get; set; }
        #endregion

    }

    //Estudios formacion
    public class StudyViewModel
    {
        public string Specialty { get; set; }
        public string Institution { get; set; }
        public string ExpeditionDate { get; set; }
    }

    //Bonificacion personal
    public class PersonalBonificationViewModel: GenericResolutionViewModel
    {
        public string BonificationType { get; set; }
        public string BonificationAmount { get; set; }
    }

    //Trayectoria laboral
    public class WorkExperienceViewModel
    {
        public string Position { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public string ExpeditionDate { get; set; }
        public string IssueAgency { get; set; }
        public string ResolutionNumber { get; set; }
    }

    #region Resolution Types

    //Generic
    public class GenericResolutionViewModel
    {
        public string ExpeditionDate { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public string ResolutionNumber { get; set; }
        public string IssueAgency { get; set; }
        public string Observation { get; set; }
        public string Vigency { get; set; }
    }

    //Contraros con la Universidad - se dividen en varios tipos
    public class ContractsViewModel: GenericResolutionViewModel
    {
        public string Position { get; set; }
        public string Condition { get; set; }
        public string Category { get; set; }
    }

    //TermInformation Historico
    public class TermInformationViewModel: GenericResolutionViewModel
    {
        public string Term { get; set; }
        public string Condition { get; set; }
        public string Regime { get; set; }
        public string ManagementPosition { get; set; }
        public string Category { get; set; }
    }

    //Meritos
    public class MeritViewModel: GenericResolutionViewModel
    {
        public string Amount { get; set; }
        public string MeritDate { get; set; }
        public string Dependency { get; set; }
    }

    //Demeritos
    public class DemeritViewModel: GenericResolutionViewModel
    {
        public string Amount { get; set; }
        public string DemeritDate { get; set; }
        public string Dependency { get; set; }
    }

    //record-laboral
    public class BenefitViewModel: GenericResolutionViewModel
    {
        public string Type { get; set; }
        public string Amount { get; set; }
    }

    //Investigaciones
    public class InvestigationViewModel: GenericResolutionViewModel
    {
        public string WorkTitle { get; set; }
        public string Type { get; set; }
    }

    //Evaluacion de Desempeño
    public class PerformanceEvaluationViewModel : GenericResolutionViewModel
    {
        public string EvaluationType { get; set; }
        public string Score { get; set; }
    }

    //Permisos Authorizaciones
    public class AuthorizationViewModel : GenericResolutionViewModel
    {
        public bool IsRemunerated { get; set; }
        public string AuthorizationTime { get; set; }
        public string Reason { get; set; }
    }

    public class FamilyDataViewModel
    {
        public string FullName { get; set; }
        public string Relationship { get; set; }       
    }


    #endregion

    #region v2

    public class ExperienciaLaboralAnterior
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public string Institution { get; set; } //WorkPlace
    }

    public class Contrato
    {
        public string ResolutionNumber { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public string Position { get; set; }
        public string Observation { get; set; }
        public string TeacherDedication { get; set; }
        public string Category { get; set; }
    }

    public class Desplazamiento
    {
        public string ResolutionNumber { get; set; }
        public string Reason { get; set; }
        public string FromDependency { get; set; }
        public string ToDependency { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
    }

    public class Encargatura
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string Position { get; set; }
        public string Dependency { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
    }

    public class MeritosDemerito
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string Dependency { get; set; }
    }

    public class Licencia
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public string Duration { get; set; }
        public string Observation { get; set; }
    }

    public class Comision
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string Reason { get; set; }
        public string IssueAgency { get; set; }
        public string Duration { get; set; }
    }


    public class RemuneracionFamiliar
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }

        //Datos del familiar ?
        public string FamilyMemberName { get; set; } // no existe en el registro a que familiar sera el beneficio
        public string FamilyMemberBirhtDate { get; set; } // no existe
        public string FamilyMemberRelationship { get; set; } // no existe
    }

    public class Cese
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string Reason { get; set; }

        public string Vigency { get; set; } //?
        public string RegimePension { get; set; } //?
    }

    public class Investigacion
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string Type { get; set; }
        public string ParticipationType { get; set; }
        public string Title { get; set; }
    }

    public class Quinquenio
    {
        public string ResolutionNumber { get; set; }
        public string ExpeditionDate { get; set; }
        public string IssueAgency { get; set; } //Unidad Operativa ??
        public string Vigency { get; set; } //EndDate??
        public string Amount { get; set; } //Quinquenio
        public string Observation { get; set; }

    }

    public class Categoria
    {
        public string Name { get; set; }
        public string TotalTime { get; set; }
        public string TotalTimeNumberFormat { get; set; }
    }

    #endregion
}
