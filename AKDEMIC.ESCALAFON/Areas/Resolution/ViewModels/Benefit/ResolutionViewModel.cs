using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Benefit
{
    public class ResolutionViewModel
    {
        public Guid? ResolutionId { get; set; }

        public string UserId { get; set; }
        public string FullName { get; set; }

        public Guid ResolutionTypeId { get; set; }

        public string ResolutionTypeName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(1, 2, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        [Display(Name = "Tipo de Documento", Prompt = "Tipo de Documento")]
        public byte DocumentType { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 50, MinimumLength = 1, ErrorMessage = "Debe escribir un número de resolución de mínimo 1 caracter y máximo 50")]
        [Display(Name = "Resolución", Prompt = "Resolución")]
        public string ResolutionNumber { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 2, ErrorMessage = "Debe escribir un nombre de mínimo 2 caracter y máximo 100")]
        [Display(Name = "Organismo que expide", Prompt = "Organismo que expide")]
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

        [Display(Name = "Tipo de Beneficio", Prompt = "Tipo de Beneficio")]
        public Guid BenefitTypeId { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 2, ErrorMessage = "Debe escribir un quinquenio de mínimo 2 caracter y máximo 100")]
        [Display(Name = "Quinquenio", Prompt = "Quinquenio")]
        public string Quinquennium { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 4, ErrorMessage = "Debe escribir un beneficio de resolución de mínimo 4 caracter y máximo 100")]
        [Display(Name = "Beneficio Otorgado", Prompt = "Beneficio Otorgado")]
        public string BenefitGranted { get; set; }
        
        [Range(0, 9999999999999999.99, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.POSITIVE_INTEGER_OR_ZERO)]
        [Display(Name = "Monto Otorgado", Prompt = "Monto Otorgado")]
        public decimal? AmountGranted { get; set; }

        [Display(Name = "Fecha de Cumplimiento de Quinquenio", Prompt = "Fecha de Cumplimiento de Quinquenio")]
        public string AccomplishmentQuinquenniumDate { get; set; }

        public bool IsQuinquennium { get; set; }
    }
}
