using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.CurriculumViewModels
{
    public class CurriculumVitaeDataViewModel
    {
        public Guid CurriculumVitaeId { get; set; }
        public Guid StudentId { get; set; }
        public byte Type { get; set; }
        public string File { get; set; }
        public string Description { get; set; }
        public string LinkedIn { get; set; }

        public string DriverLicenseCode { get; set; }
        public string DriverLicenseCategory { get; set; }
        public int TiutionStatus { get; set; }
        public string TiutionNumber { get; set; }
        public IFormFile DisabilityCertificateFile { get; set; }
        public string DisabilityCertificatePath { get; set; }
        public string PhoneNumber { get; set; }
    }


    #region WizardFormData
    //Data para toda la vista
    public class CurriculumStudentInformationViewModel
    {
        public Guid CurriculumVitaeId { get; set; }
        public Guid StudentId { get; set; }

        #region Formacion Academica
        public int StudentCertificateType { get; set; }
        public int StudentCertificateLevel { get; set; }
        public int StudentCertificateMerit { get; set; }

        public string StudentCertificateDescription { get; set; }

        public string StudentCertificateInstitution { get; set; }

        public string CertificateDate { get; set; }
        public string CertificateFilePath { get; set; }
        public string MeritFilePath { get; set; }

        #endregion

    }

    #region Datos Generales
    //Obtener data para la vista parcial
    public class CurriculumGeneralInformationViewModel
    {
        public Guid CurriculumVitaeId { get; set; }
        public Guid StudentId { get; set; }
        public string Name { get; set; }
        public string PaternalSurName { get; set; }
        public string MaternalSurName { get; set; }
        public string Birthday { get; set; }
        public string Career { get; set; }
        public string Description { get; set; }
        public string Linkedin { get; set; }

        public string Dni { get; set; }
        public string Sex { get; set; }
        public string Department { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string CivilStatus { get; set; }
        public string PhoneNumber { get; set; }

        public string DriverLicenseCode { get; set; }
        public string DriverLicenseCategory { get; set; }
        public int TiutionStatus { get; set; }
        public string TiutionStatusText { get; set; }
        public string TiutionNumber { get; set; }
        public string DisabilityCertificatePath { get; set; }
    }
    //Data por secciones del wizzard de la vista
    public class CurriculumSaveGeneralInformationViewModel
    {
        public Guid CurriculumVitaeId { get; set; }
        public Guid StudentId { get; set; }
        public string Description { get; set; }
        public string LinkedIn { get; set; }

        public string DriverLicenseCode { get; set; }
        public string DriverLicenseCategory { get; set; }
        public int TiutionStatus { get; set; }
        public string TiutionNumber { get; set; }
        public IFormFile DisabilityCertificateFile { get; set; }
        public string PhoneNumber { get; set; }
    }
    #endregion


    #region Formacion Academica
    public class CurriculumAcademicFormationViewModel
    {
        public Guid StudentCertificateId { get; set; }
        public string StudentCertificateType { get; set; }
        public string StudentCertificateLevel { get; set; }
        public string StudentCertificateMerit { get; set; }
        public string StudentCertificateDescription { get; set; }
        public string StudentCertificateInstitution { get; set; }
        public string CertificateDate { get; set; }
    }

    //Data por secciones del wizzard de la vista
    public class CurriculumSaveAcademicFormationViewModel
    {
        public Guid StudentId { get; set; }
        public int StudentCertificateType { get; set; }
        public int StudentCertificateLevel { get; set; }
        public int StudentCertificateMerit { get; set; }

        public string StudentCertificateDescription { get; set; }

        public string StudentCertificateInstitution { get; set; }

        public string CertificateDate { get; set; }

        public IFormFile CertificateFile { get; set; }
        public IFormFile MeritFile { get; set; }
    }
    #endregion

    #region Cursos,Congresos,Talleres
    public class CurriculumComplementaryStudyViewModel
    {
        public Guid StudentComplementaryStudyId { get; set; }
        public string ComplementaryStudyType { get; set; }
        public string ComplementaryStudyDescription { get; set; }
        public string ComplementaryStudyInstitution { get; set; }
        public string ComplementaryStudyStartDate { get; set; }
        public string ComplementaryStudyEndDate { get; set; }
        public int ComplementaryStudyTotalHours { get; set; }  //Horas Lectivas
    }


    public class CurriculumSaveComplementaryStudyViewModel
    {
        public Guid StudentId { get; set; }
        public int ComplementaryStudyType { get; set; }
        public string ComplementaryStudyDescription { get; set; }
        public string ComplementaryStudyInstitution { get; set; }
        public string ComplementaryStudyStartDate { get; set; }
        public string ComplementaryStudyEndDate { get; set; }
        public int ComplementaryStudyTotalHours { get; set; }  //Horas Lectivas

        public IFormFile ComplementaryStudyCertificateFile { get; set; }
    }
    #endregion

    #region Certificaciones de especialidad

    public class CurriculumSpecialityCertificateViewModel
    {
        public Guid StudentSpecialityCertificateId { get; set; }
        public string SpecialityCertificateDescription { get; set; }
        public string SpecialityCertificateInstitution { get; set; }
        public string SpecialityCertificateStartDate { get; set; }
        public string SpecialityCertificateEndDate { get; set; }
    }

    public class CurriculumSaveSpecialityCertificateViewModel
    {
        public Guid StudentId { get; set; }
        public string SpecialityCertificateDescription { get; set; }
        public string SpecialityCertificateInstitution { get; set; }
        public string SpecialityCertificateStartDate { get; set; }
        public string SpecialityCertificateEndDate { get; set; }

        public bool HasExpirationDate { get; set; }
        public IFormFile SpecialityCertificateFile { get; set; }
    }
    #endregion

    #region Ofimatica - Dialecto o idiomas

    public class CurriculumAbilityLanguageViewModel
    {
        public Guid StudentId { get; set; }
        public Guid Id { get; set; } //Puede ser Ability o Language
        public int AbilityLanguageType { get; set; }
        public string Name { get; set; }
        public string AbilityLanguageTypeText { get; set; }
        public string AbilityLanguageLevel { get; set; }
    }

    public class CurriculumSaveAbilityLanguageViewModel
    {
        public Guid StudentId { get; set; }
        public Guid? AbilityId { get; set; }
        public Guid? LanguageId { get; set; }
        public int AbilityLanguageType { get; set; }
        public byte AbilityLanguageLevel { get; set; }
        public IFormFile AbilityLanguageDocumentFile { get; set; }
    }
    #endregion

    #region Experiencia Laboral

    public class CurriculumStudentExperienceViewModel
    {
        public Guid Id { get; set; }
        public string StudentExperienceCompanyName { get; set; }
        public string StudentExperienceIsPrivate { get; set; }
        public string StudentExperienceArea { get; set; }
        public string StudentExperiencePosition { get; set; }
        public string StudentExperienceStartDate { get; set; }
        public string StudentExperienceEndDate { get; set; }
    }

    public class CurriculumSaveStudentExperienceViewModel
    {
        public Guid StudentId { get; set; }
        public int StudentExperienceType { get; set; } //Tipo de experiencia
        public bool StudentExperienceIsPrivate { get; set; } //Tipo de Entidad
        public string StudentExperienceCompanyName { get; set; } //Nombre de la Entidad
        public string StudentExperienceCompanyAddress { get; set; } //Dirección de la Entidad
        public string StudentExperienceArea { get; set; } //Area
        public string StudentExperiencePosition { get; set; } //Cargo Ejercido
        public string StudentExperienceDescription { get; set; } //Funciones Principales
        public int StudentExperienceTerminationReason { get; set; } //Motivo de cese
        public int StudentExperienceLevel { get; set; } //Nivel
        public string StudentExperienceStartDate { get; set; } //Fecha de inicio
        public string StudentExperienceEndDate { get; set; } //Fecha de fin
        public decimal StudentExperienceAverageSalary { get; set; } //Pago promedio
        public int StudentExperienceContractType { get; set; } //Tipo Contrato
        public string StudentExperienceBossFullName { get; set; } //Nombres y apellidos del jefe directo
        public string StudentExperienceBossPosition { get; set; } //Cargo del jefe directo
        public string StudentExperienceBossPhoneNumber { get; set; } //Teléfono del jefe directo
        public string StudentExperienceBossEmail { get; set; } //Correo  del jefe directo
        public IFormFile StudentExperienceDocumentFile { get; set; } //Documento Sustentatorio

    }

    #endregion

    #endregion
}
