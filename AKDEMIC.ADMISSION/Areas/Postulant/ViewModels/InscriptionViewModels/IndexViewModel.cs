using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ENTITIES.Models.Admission;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class IndexViewModel
    {
        public bool PideSuccessfulRequest { get; set; }
        public string TermAndConditions { get; set; }
        public string MessageForYounger { get; set; }
        public bool CanUploadPicture { get; set; }
        public bool UploadPictureRequired { get; set; }
        public int? Admissionfolder { get; set; }
        public bool HasVoucher { get; set; }
        public bool VocationalTestRequired { get; set; }
        public List<PostulantCardSection> postulantCardSections { get; set; }
        public List<VocationalTestQuestion> VocationalTestQuestions { get; set; }
        public bool HasVocationalTest { get; set; }

        [Display(Name = "Periodo de Admisión")]
        public string ApplicationTerm { get; set; }

        public string ReniecPictureBase64 { get; set; }

        public bool IsChannelsEnabled { get; set; }
        public bool RequireAcademicProgramId { get; set; }
        public bool IsPostulantDocumentEnabled { get; set; }

        public Guid Id { get; set; }

        /* STEP 1: GENERAL */

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombres * ")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Apellido Paterno * ")]
        public string PaternalLastName { get; set; }

        [Display(Name = "Apellido Materno")]
        public string MaternalLastName { get; set; }

        [Display(Name = "Tipo de documento * ")]
        public byte DocumentType { get; set; } = ConstantHelpers.DOCUMENT_TYPES.DNI;

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nro. documento * ")]
        public string Document { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sexo * ")]
        public int Sex { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de nacimiento * ")]
        public string BirthDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Edad * ")]
        public int Age { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Estado Civil * ")]
        public int MaritalStatus { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Dirección * ")]
        public string Address { get; set; } = "";

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Teléfono 1 *")]
        public string Phone1 { get; set; }

        [Display(Name = "Teléfono 2")]
        public string Phone2 { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [EmailAddress]
        [Display(Name = "Correo electrónico *")]
        public string Email { get; set; }

        [Display(Name = "Departamento")]
        public Guid? BirthDepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public Guid? BirthProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public Guid? BirthDistrictId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "N° de Hijos *")]
        public int Childrens { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Procedencia *")]
        public string NationalityCountryCode { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "País *")]
        public string BirthCountryCode { get; set; }

        /* STEP 2: FAMILY AND OCUPATIONAL INFORMATION */

        [Display(Name = "Departamento *")]
        public Guid DepartmentId { get; set; }

        [Display(Name = "Provincia *")]
        public Guid ProvinceId { get; set; }

        [Display(Name = "Distrito *")]
        public Guid DistrictId { get; set; }

        [Display(Name = "¿Se encuentra trabajando actualmente?")]
        public bool WorkingCurrently { get; set; }

        [Display(Name = "Ocupación")]
        public string Occupation { get; set; }

        [Display(Name = "Condición laboral")]
        public string EmploymentStatus { get; set; }

        [Display(Name = "Institución o Empresa")]
        public string Business { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Apoderado *")]
        public int Representative { get; set; }

        [Display(Name = "Relación *")]
        public string RepresentativeRelation { get; set; }

        [Display(Name = "Nombre completo *")]
        public string RepresentativeName { get; set; }

        [Display(Name = "Ocupación")]
        public string RepresentativeOccupation { get; set; }

        [Display(Name = "Centro laboral")]
        public string RepresentativeBusiness { get; set; }

        [Display(Name = "Teléfono *")]
        public string RepresentativePhone { get; set; }

        [Display(Name = "Correo electrónico")]
        public string RepresentativeEmail { get; set; }

        /* STEP 3: EDUCATIONAL INFORMATION */

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre de Institución *")]
        public string SecondaryEducationName { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Institución educativa *")]
        public Guid SecondaryEducationSchoolId { get; set; }

        [Display(Name = "Dirección")]
        public string SecondaryEducationAddress { get; set; }

        //[Display(Name = "Departamento")]
        //public Guid? SecondaryEducationDepartmentId { get; set; }

        //[Display(Name = "Provincia")]
        //public Guid? SecondaryEducationProvinceId { get; set; }

        //[Display(Name = "Distrito")]
        //public Guid? SecondaryEducationDistrictId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Periodo de Estudio *")]
        public string SecondaryEducationStarts { get; set; }

        [Display(Name = "Periodo de Estudio *")]
        public string SecondaryEducationEnds { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 5, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Tipo de educación *")]
        public int SecondaryEducationType { get; set; }

        //public string SecondaryEducationTypeOther { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 3, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Estudios concluidos *")]
        public int SecondaryEducationFinished { get; set; }

        public string SecondaryEducationFinishedOther { get; set; }

        public bool HasOtherSuperiorEducation { get; set; }

        [Display(Name = "Institución Educativa")]
        public string SuperiorEducationInstitution1 { get; set; }

        public bool SuperiorEducationFinished1 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationStarts1 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationEnds1 { get; set; }

        [Display(Name = "Estudios Realizados")]
        public string SuperiorEducationCareer1 { get; set; }

        [Display(Name = "Grado Obtenido")]
        public string SuperiorEducationObtainedDegree1 { get; set; }

        public bool HasTwoSuperiorEducations { get; set; }

        [Display(Name = "Institución Educativa")]
        public string SuperiorEducationInstitution2 { get; set; }

        public bool SuperiorEducationFinished2 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationStarts2 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationEnds2 { get; set; }

        [Display(Name = "Estudios Realizados")]
        public string SuperiorEducationCareer2 { get; set; }

        [Display(Name = "Grado Obtenido")]
        public string SuperiorEducationObtainedDegree2 { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.IMAGES, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Foto", Prompt = "Foto")]
        public IFormFile Picture { get; set; }

        public string PictureUrl { get; set; }

        /* STEP 4: POSTULATION DATA */
        [Display(Name = "Sede")]
        public Guid CampusId { get; set; }

        [Display(Name = "Sede para examen")]
        public Guid? ExamCampusId { get; set; }

        [Display(Name = "Seleccione un canal *")]
        public Guid ChannelId { get; set; }

        [Display(Name = "Escuela Profesional a postular")]
        public Guid CareerId { get; set; } // Campus x Career Id

        [Display(Name = "Tipo de postulación *")]
        public Guid PostulationTypeId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Medio de difusión por el cual te enteraste *")]
        public int BroadcastMedium { get; set; }

        public string BroadcastMediumOther { get; set; }

        [Display(Name = "¿Presenta alguna discapacidad? *")]
        public bool HasDiscapacity { get; set; }
        public string DiscapacityType { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Subir CV", Prompt = "CV")]
        public IFormFile CvPostulant { get; set; }

        //[Display(Name = "Programa académico")]
        [Display(Name = "Programa Académico")]
        public Guid AcademicProgramId { get; set; }

        public Guid AppTermAdmissionTypeId { get; set; }
        public Guid ApplicationTermId { get; set; }

        //public List<PostulantCardAnswerViewModel> Answers { get; set; }
        public List<VocationalTestAnswerPostulantViewModel> VocationalTestAnswerPostulants { get; set; }

        public List<LanguageOriginViewModel> LanguageOrigins { get; set; }

        public List<LanguageOriginLevelViewModel> LanguageOriginLevels { get; set; }


        //NUEVAS SECCIONES
        //deportista calificado
        [Display(Name = "Deporte")]
        public string Sport { get; set; }

        //traslado externo
        [Display(Name = "Universidad de Origen")]
        public string OriginUniversity { get; set; }
        [Display(Name = "Programa de estudio de origen")]
        public string OriginAcademicProgam { get; set; }
        [Display(Name = "Último semestre matriculado")]
        public string LastEnrolledTermExternal { get; set; }
        [Display(Name = "Año de la última matrícula")]
        public int LastEnrolledYear { get; set; }
        [Display(Name = "Nro. créditos aprobados")]
        public int ApprovedCredits { get; set; }
        // graduados o titulados
        [Display(Name = "Universidad de Origen")]
        public string GraduationUniversity { get; set; }
        [Display(Name = "Programa de estudio de origen")]
        public string GraduationAcademicProgam { get; set; }
        [Display(Name = "Periodo de estudio")]
        public string StudyTerm { get; set; }
        [Display(Name = "Bachiller o titulado")]
        public int BachelorOrGraduate { get; set; }
        //trslado interno
        [Display(Name = "Programa de estudio de origen")]
        public Guid? InternalAcademicProgram { get; set; }
        [Display(Name = "Último semestre matriculado")]
        public Guid? InternalLastEnrolledTerm { get; set; }
        [Display(Name = "Nro. de créditos aprobados")]
        public decimal InternalApprovedCredits { get; set; }
        //graduado de las ffaa y pnp
        [Display(Name = "Escuela de Origen")]
        public string GraduationSchool { get; set; }
        [Display(Name = "Periodo de estudio")]
        public string StudyTermPNP { get; set; }
        //[Required(ErrorMessage = "Datos del pago requeridos")]
        //public Guid? Voucher { get; set; }

        //preparacion universitaria
        public int? UniversityPreparationId { get; set; }
        //public int? PaymentType { get; set; }
        public string urlCropImg { get; set; }
        public List<ModalityRequirement> ModalityRequirements { get; set; }

        //Survey
        public SurveyViewModel Survey { get; set; }


        public string OriginalPeople { get; set; }
        public bool IsAfroperuvian { get; set; }
        public bool IsAsianDescendant { get; set; }

        [Display(Name = "¿Cómo se identifica usted?")]
        public byte RacialIdentity { get; set; } = ConstantHelpers.Student.RacialIdentity.OTHER;

        public int RacialIdentityCommunity { get; set; }

        public int ImageHeight { get; set; }
        public int ImageWidth { get; set; }

        public List<PaymentDataViewModel> Payments { get; set; }
    }

    public class ModalityRequirement
    {
        public Guid Id { get; set; }
        public string Requirement { get; set; }
        public bool IsOptional { get; set; }
        public IFormFile Document { get; set; }
        public string DocumentUrl { get; set; }
    }

    public class SurveyViewModel
    {
        public bool Enabled { get; set; }
        public string Name { get; set; }
        public Guid? SurveyId { get; set; }
        public List<SurveyQuestionViewModel> Questions { get; set; }
        public List<SurveyAnswerByUserViewModel> AnswerByUser { get; set; } = new List<SurveyAnswerByUserViewModel>();
    }

    public class SurveyQuestionViewModel
    {
        public Guid Id { get; set; }
        public byte Type { get; set; }
        public string Description { get; set; }
        public List<SurveyAnswerViewModel> SurveyAnswers { get; set; }
    }

    public class SurveyAnswerViewModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
    }

    public class SurveyAnswerByUserViewModel
    {
        public Guid QuestionId { get; set; }
        public string Response { get; set; }
        public Guid? AnswerId { get; set; }
    }
}
