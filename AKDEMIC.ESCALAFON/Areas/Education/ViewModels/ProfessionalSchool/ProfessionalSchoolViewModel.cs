using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Education.ViewModels.ProfessionalSchool
{
    public class ProfessionalSchoolViewModel
    {
        public Guid? StudyId { get; set; }
        public string FullName { get; set; }
        public string UserId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Vigencia Desde", Prompt = "Vigencia Desde")]
        public string StartDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Vigencia Hasta", Prompt = "Vigencia Hasta")]
        public string EndDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 100, MinimumLength = 4, ErrorMessage = "Debe escribir una especialidad de mínimo 4 caracteres y máximo 100")]
        [Display(Name = "Specialty", Prompt = "Specialty")]
        public string Specialty { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Institution")]
        public Guid InstitutionId { get; set; }

        [Display(Name = "Institution")]
        public string InstitutionName { get; set; }
        public int? WorkerStudyModality { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY
        public string WorkerStudyModalityText { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(1, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.POSITIVE_INTEGER)]
        [Display(Name = "RegistryNumber", Prompt = "RegistryNumber")]
        public int RegistryNumber { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "ExpeditionDate", Prompt = "ExpeditionDate")]
        public string ExpeditionDate { get; set; }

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
