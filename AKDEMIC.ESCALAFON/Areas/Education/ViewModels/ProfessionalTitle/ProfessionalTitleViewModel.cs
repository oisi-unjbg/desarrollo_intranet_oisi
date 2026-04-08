using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Education.ViewModels.ProfessionalTitle
{
    public class ProfessionalTitleViewModel
    {
        public Guid? StudyId { get; set; }
        public string FullName { get; set; }
        public string UserId { get; set; }

        public string Abbreviation { get; set; } //Abreviatura

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 700, MinimumLength = 3, ErrorMessage = "Debe escribir un título profesional de mínimo 3 caracteres y máximo 700")]
        [Display(Name = "Título Profesional", Prompt = "Título Profesional")]
        public string Name { get; set; }

        [StringLength(maximumLength: 700, MinimumLength = 3, ErrorMessage = "Debe escribir una especialidad de mínimo 3 caracteres y máximo 700")]
        [Display(Name = "Specialty", Prompt = "Specialty")]
        public string Specialty { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Institution")]
        public Guid InstitutionId { get; set; }

        [Display(Name = "Institution")]
        public string InstitutionName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(0, 2, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        [Display(Name = "InstitutionType", Prompt = "InstitutionType")]
        public byte InstitutionType { get; set; }
        public int? WorkerStudyModality { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY
        public string WorkerStudyModalityText { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "ExpeditionDate", Prompt = "ExpeditionDate")]
        public string ExpeditionDate { get; set; }

        [Display(Name = "BeginDate", Prompt = "BeginDate")]
        public string BeginDate { get; set; }

        [Display(Name = "EndDate", Prompt = "EndDate")]
        public string EndDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "IsApprovedBySunedu", Prompt = "IsApprovedBySunedu")]
        public bool IsApprovedBySunedu { get; set; }
        public bool IsComplementary { get; set; }
        public string ValidationText { get; set; }
        public IFormFile StudyValidationDocument { get; set; }
        public string StudyValidationDocumentUrl { get; set; }

        public int FolioNumber { get; set; } //Numero de registro de hojas
        public string BookNumber { get; set; } //Numero de Libro
        public string DiplomaNumber { get; set; } // código o numero de diploma

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "Document", Prompt = "Document")]
        public IFormFile Document { get; set; }
        public string DocumentUrl { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "StudyCountryCode", Prompt = "StudyCountryCode")]
        public Guid StudyCountryCode { get; set; }
        public string StudyCountryName { get; set; }

        [Display(Name = "StudyDepartmentId", Prompt = "StudyDepartmentId")]
        public Guid? StudyDepartmentId { get; set; }
        public string StudyDepartmentName { get; set; }

        [Display(Name = "StudyProvinceId", Prompt = "StudyProvinceId")]
        public Guid? StudyProvinceId { get; set; }
        public string StudyProvinceName { get; set; }

        [Display(Name = "StudyDistrictId", Prompt = "StudyDistrictId")]
        public Guid? StudyDistrictId { get; set; }
        public string StudyDistrictName { get; set; }
    }
}
