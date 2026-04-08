using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModels
{
    public class SectionFieldsViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "CursoPeriodo")]
        public Guid CourseTermId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código")]
        public string Code { get; set; }

        [Display(Name = "Profesor")]
        public IList<string> TeacherId { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Vacantes")]        
        public byte Vacancies { get; set; }
    }
}
