using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Contract
{
    public class ResolutionViewModel
    {
        public Guid? ResolutionId { get; set; }

        public string UserId { get; set; }
        public string FullName { get; set; }
        public Guid ResolutionTypeId { get; set; }

        public Guid TeacherDedicationId { get; set; }
        [Display(Name = "Dedicación", Prompt = "Dedicación")]
        public string TeacherDedicationName { get; set; }

        public string ResolutionTypeName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(1, 2, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        [Display(Name = "Tipo de Documento", Prompt = "Tipo de Documento")]
        public byte DocumentType { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(50, ErrorMessage = "La resolución debe tener al menos un mínimo de {2} y un máximo de {1} caracteres.", MinimumLength = 1)]
        [Display(Name = "Número", Prompt = "Número")]
        public string ResolutionNumber { get; set; }

        [Display(Name = "Organismo que expide", Prompt = "Organismo que expide")]
        public string IssueAgency { get; set; }

        [Display(Name = "Observaciones", Prompt = "Observaciones")]
        public string Observation { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Fecha de Expedición", Prompt = "Fecha de Expedición")]
        public string ExpeditionDate { get; set; }

        [Display(Name = "Fecha de Inicio", Prompt = "Fecha de Inicio")]
        public string BeginDate { get; set; }

        [Display(Name = "Fecha de Fin", Prompt = "Fecha de Fin")]
        public string EndDate { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "Documento", Prompt = "Documento")]
        public IFormFile ResolutionDocument { get; set; }
        public string ResolutionDocumentUrl { get; set; }

        [Display(Name = "Tipo de Cargo", Prompt = "Tipo de Cargo")]
        public string LaborPositionType { get; set; }

        [Display(Name = "Cargo", Prompt = "Cargo")]
        public string LaborPosition { get; set; }

        [Display(Name = "Categoría", Prompt = "Categoría")]
        public Guid? CategoryId { get; set; }
        [Display(Name = "Categoría", Prompt = "Categoría")]
        public string CategoryName { get; set; }

        [Display(Name = "Condición Laboral", Prompt = "Condición Laboral")]
        public Guid? ConditionId { get; set; }
        [Display(Name = "Condición Laboral", Prompt = "Condición Laboral")]
        public string ConditionName { get; set; }

        [Display(Name = "Dependencia", Prompt = "Dependencia")]
        public Guid? Dependency { get; set; }
        public string DependencyName { get; set; }

        public bool IsAcademicActivity { get; set; }
        public string Functions { get; set; }
        public string Investigations { get; set; }
    }
}
