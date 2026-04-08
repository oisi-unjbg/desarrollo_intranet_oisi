using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENROLLMENT.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseViewModels
{
    public class SectionFieldsViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "CursoPeriodo")]
        public Guid CourseTermId { get; set; }
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código")]
        public string Code { get; set; }

        [Display(Name = "Profesor")]
        public IList<string> TeacherId { get; set; } = new List<string>();

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        //[Range(1, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Vacantes")]        
        public byte Vacancies { get; set; }
    }
}
