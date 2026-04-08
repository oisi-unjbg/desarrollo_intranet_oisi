using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherDedicationViewModel
{
    public class TeacherDedicationFieldsViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Horas lectivas")]
        public Decimal LessonHours { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Horas no lectivas")]
        public Decimal NoLessonHours { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 2, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Estado")]
        public int Status { get; set; }
    }
}
