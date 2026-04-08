using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseViewModels
{
    public class ClassScheduleViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid ClassScheduleId { get; set; }

        public string IgnoredTeacherIds { get; set; }

        public ClassScheduleFieldsViewModel Fields { get; set; }
    }
}
