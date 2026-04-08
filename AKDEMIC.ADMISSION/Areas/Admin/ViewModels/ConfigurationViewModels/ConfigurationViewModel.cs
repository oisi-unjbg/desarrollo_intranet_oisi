using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        public int PaymentBank { get; set; }
        public string BankCode { get; set; }
        public string UniversityCode { get; set; }
        //public decimal PublicSchoolPayment { get; set; }
        public bool TypeOfSchoolPayment { get; set; }

        [Display(Name = "Incluir código de escuela profesional")]
        public bool PostulantCodeCareerCodeFlag { get; set; }

        [Display(Name = "Usar el documento de identidad del postulante")]
        public bool PostulantCodeDocumentFlag { get; set; }

        [Display(Name = "Nro. de dígitos del correlativo")]
        public byte PostulantCodeCorrelativeDigits { get; set; }

        [Display(Name = "Modalidad de desempate")]
        public byte AdmissionTiebreakerModality { get; set; }

        [Display(Name = "Tiempo de recogo de constancia de ingreso")]
        public byte ProofOfIncomePickUpTime { get; set; }

        [Display(Name = "Ruta de la carpeta de imágenes de postulantes")]
        public string FolderForUsersImagesPath { get; set; }
        public string FolderForUsersImagesExtension { get; set; }

        [Display(Name = "Ruta de la carpeta de huellas dactirales")]
        public string FolderForFingerprintImagesPath { get; set; }
        public string FolderForFingerprintImagesExtension { get; set; }

        public string HeaderAdmissionRecord { get; set; }
        public string SubheaderAdmissionRecord { get; set; }
        public bool FolderForUsersImages { get; set; }
        public bool VocacionalTestRequiredFlag { get; set; }
        public bool VocacionalTestVisibilityFlag { get; set; }
        public bool ValidateAdmissionFolder { get; set; }
        public bool EnableChannelForPostulant { get; set; }
        [Display(Name = "Asignación aleatoria de supervisores a las aulas :")]
        public bool EnableRandomTeacherAssignment { get; set; }
        [Display(Name = "Solicitar documentos")]
        public bool EnablePostulantUploadDocument { get; set; }
        public bool postulationCodeUsingDNI { get; set; }

        [Display(Name = "Formato del código de postulante")]
        public string PostulantCodeFormat { get; set; }

        //public bool UniversityPreparationRequiredFlag { get; set; }
        public bool PostulantPictureFlag { get; set; }
        public bool PostulantPictureRequired { get; set; }

        [Display(Name = "Validar pago previo")]
        public int PreviousPaymentType { get; set; }

        public List<SelectListItem> PreviousPaymentTypes { get; set; }

        [Display(Name = "Concepto relacionado a la inscripción extemporánea")]
        public string ExContemporaryConcept { get; set; }

        [Display(Name = "Habilitar Costo de Prospecto")]
        public bool ProspectConceptEnabled { get; set; }
        [Display(Name = "Costo de Prospecto")]
        public Guid? ProspectConcept { get; set; }
        [Display(Name = "Términos y Condiciones")]
        public string TermsAndConditions { get; set; }

        [Display(Name = "Formato de carga de resultados de admisión ordinaria")]
        public byte OrdinaryAdmissionResultsType { get; set; }

        [Display(Name = "Habilitar la inscripción de estudiantes")]
        public bool EnableStudentInscription { get; set; }

        [Display(Name = "Permitir la selección de canales en el examen de admisión")]
        public bool ExamAllowChannelSelection { get; set; }

        [Display(Name = "Modalidad de asignación de postulantes a las aulas")]
        public byte ExamnPostulantAssignmentType { get; set; }

        [Display(Name = "¿Cuántos días previos al examen se mostrará el aula al administrador?")]
        public int AdminDaysToShowClassroom { get; set; }

        [Display(Name = "¿Cuántos días previos al examen se mostrará el aula al postulante?")]
        public int PostulantDaysToShowClassroom { get; set; }

        [Display(Name = "Concepto relacionado a la re-inscripción del postulante")]
        public string ReinscriptionConceptId { get; set; }

        [Display(Name = "Validar registro de postulantes CEPRE en la carga")]
        public bool ValidateCepreLoad { get; set; }
        [Display(Name = "Validar modalidad de graduado cuando se inscribe un egresado")]
        public bool ValidateGraduateAdmissionType { get; set; }

        [Display(Name = "Requerir la selección del programa académico en la ficha")]
        public bool InscriptionRequireAcademicProgram { get; set; }

        [Display(Name = "Altura (px)")]
        public int InscriptionImageHeight { get; set; }
        [Display(Name = "Ancho (px)")]
        public int InscriptionImageWidth { get; set; }

        [Display(Name = "Declaración jurada de no tener antecedentes penales")]
        public string SwornDeclarationNoCriminalRecordDescription { get; set; }

        public string AdmissionLoginBackgroundImagePath { get; set; }

        [Display(Name = "Imagen de fondo del Login")]
        public IFormFile AdmissionLoginBackgroundImage { get; set; }

        public string PostulantHandbookPath { get; set; }

        [Display(Name = "Manual del postulante")]
        public IFormFile PostulantHandbook { get; set; }

        [Display(Name = "Texto huella 1")]
        public string SwornDeclarationFingerPrint1 { get; set; }
        [Display(Name = "Texto huella 2")]
        public string SwornDeclarationFingerPrint2 { get; set; }
        [Display(Name = "Oficina encargada")]
        public string SwornDeclarationOfficeText { get; set; }
        [Display(Name = "Título")]
        public string SwornDeclarationOfficeTitle { get; set; }
        [Display(Name = "Formato de declaración jurada")]
        public int SwornDeclarationFormat { get; set; }
        [Display(Name = "Mensaje para menor de edad")]
        public string MessageForYounger { get; set; }

        [Display(Name = "Mensaje para la orden de pago del postulante")]
        public string PaymentOrderText { get; set; }
        [Display(Name = "Mensaje a enviar por correo cuando se APRUEBEN todos los requerimientos del postulante")]
        public string ApprovedEmailText { get; set; }
        [Display(Name = "Mensaje a enviar por correo cuando se OBSERVE un requerimiento del postulante")]
        public string ObservedEmailText { get; set; }

    }
}
