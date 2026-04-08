using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCourseViewModel
{
    public class ClassScheduleViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid ClassScheduleId { get; set; }

        public ClassScheduleFieldsViewModel Fields { get; set; }
    }
}
