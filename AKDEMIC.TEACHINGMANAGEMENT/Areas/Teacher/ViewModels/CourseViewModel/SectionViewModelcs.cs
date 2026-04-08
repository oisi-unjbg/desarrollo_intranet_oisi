using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModels
{
    public class SectionViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid SectionId { get; set; }

        public SectionFieldsViewModel Fields { get; set; }

        public ClassScheduleViewModel ClassSchedule { get; set; }
    }
}
