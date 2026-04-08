using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModels
{
    public class CourseViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código", Prompt = "Código")]
        public string Code { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Área", Prompt = "Área")]
        public Guid AreaCareerId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Créditos", Prompt = "Créditos")]
        public decimal Credits { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Curso", Prompt = "Tipo de Curso")]
        public Guid CourseTypeId { get; set; }
    }
}
