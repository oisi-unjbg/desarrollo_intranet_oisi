using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.User.ViewModels.Investigation
{
    public class ResolutionViewModel
    {
        public Guid? ResolutionId { get; set; }

        public string UserId { get; set; }

        public Guid ResolutionTypeId { get; set; }

        public string ResolutionTypeName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(1, 2, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        [Display(Name = "Tipo de Documento", Prompt = "Tipo de Documento")]
        public byte DocumentType { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 50, MinimumLength = 1, ErrorMessage = "Debe escribir un número de resolución de mínimo 1 caracter y máximo 50")]
        [Display(Name = "Número de Resolución", Prompt = "Número de Resolución")]
        public string ResolutionNumber { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 2, ErrorMessage = "Debe escribir un nombre de mínimo 2 caracter y máximo 100")]
        [Display(Name = "Institución que expide", Prompt = "Institución que expide")]
        public string IssueAgency { get; set; }

        [StringLength(maximumLength: 500, MinimumLength = 2, ErrorMessage = "Debe escribir una observación de mínimo 2 caracter y máximo 500")]
        [Display(Name = "Observaciones", Prompt = "Observaciones")]
        public string Observation { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Fecha de Expedición", Prompt = "Fecha de Expedición")]
        public string ExpeditionDate { get; set; }

        [Display(Name = "Fecha de Inicio", Prompt = "Fecha de Inicio")]
        public string BeginDate { get; set; }

        [Display(Name = "Fecha de Fin", Prompt = "Fecha de Fin")]
        public string EndDate { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "Documento", Prompt = "Documento")]
        public IFormFile ResolutionDocument { get; set; }
        public string ResolutionDocumentUrl { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_LENGTH)]
        [Display(Name = "Tipo de Trabajo", Prompt = "Tipo de Trabajo")]
        public string WorkType { get; set; }

        [StringLength(maximumLength: 300, MinimumLength = 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_LENGTH)]
        [Display(Name = "Título del Trabajo", Prompt = "Título del Trabajo")]
        public string WorkTitle { get; set; }

        [StringLength(maximumLength: 300, MinimumLength = 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_LENGTH)]
        [Display(Name = "Institución de Publicación", Prompt = "Institución de Publicación")]
        public string InstitutionPublication { get; set; }

        [Url(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.URL)]
        [StringLength(maximumLength: 500, MinimumLength = 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_LENGTH)]
        [Display(Name = "Url del Trabajo", Prompt = "Url del Trabajo")]
        public string WorkUrl { get; set; }

        public Guid InvestigationParticipationTypeId { get; set; }

        [Display(Name = "Fecha de Publicación", Prompt = "Fecha de Publicación")]
        public string PublicationDate { get; set; }
    }
}
