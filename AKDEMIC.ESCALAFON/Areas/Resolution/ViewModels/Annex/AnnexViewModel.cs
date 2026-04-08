using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Annex
{
    public class AnnexViewModel
    {
        public Guid? AnnexId { get; set; }

        public string FullName { get; set; }

        public string UserId { get; set; }

        public Guid? ScaleSectionId { get; set; }

        public string Type { get; set; }
        public string Condition { get; set; }

        public byte SectionNumber { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 100, MinimumLength = 3, ErrorMessage = "Debe escribir un nombre de mínimo 3 caracteres y máximo 100")]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }
        
        [StringLength(maximumLength: 50, MinimumLength = 1, ErrorMessage = "Debe escribir un número de documento de mínimo 1 caracteres y máximo 50")]
        [Display(Name = "Número del Documento", Prompt = "Número del Documento")]
        public string DocumentNumber { get; set; }
        
        [StringLength(maximumLength: 100, MinimumLength = 2, ErrorMessage = "Debe escribir un nombre de mínimo 2 caracteres y máximo 100")]
        [Display(Name = "Organismo que expide", Prompt = "Organismo que expide")]
        public string IssueAgency { get; set; }

        [StringLength(maximumLength: 300, MinimumLength = 2, ErrorMessage = "Debe escribir una descripción de mínimo 2 caracteres y máximo 300")]
        [Display(Name = "Descripción", Prompt = "Descripción")]
        public string Description { get; set; }

        [Display(Name = "Fecha de Inicio", Prompt = "Fecha de Inicio")]
        public string BeginDate { get; set; }
        [Display(Name = "Fecha de Fin", Prompt = "Fecha de Fin")]
        public string EndDate { get; set; }
        [Display(Name = "Fecha de Expedición", Prompt = "Fecha de Expedición")]
        public string ExpeditionDate { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "Documento", Prompt = "Documento")]
        public IFormFile AnnexDocument { get; set; }
        public string AnnexDocumentUrl { get; set; }
    }
}
