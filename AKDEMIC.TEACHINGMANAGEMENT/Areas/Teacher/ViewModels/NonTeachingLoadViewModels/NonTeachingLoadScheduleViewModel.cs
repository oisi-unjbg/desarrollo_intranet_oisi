using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.NonTeachingLoadViewModels
{
    public class NonTeachingLoadScheduleViewModel
    {
        public Guid? Id { get; set; }
        public Guid NonTeachingLoadId { get; set; }
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Inicia")]
        public string StartTime { get; set; }
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Finaliza")]
        public string EndTime { get; set; }
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Día")]
        public int WeekDay { get; set; }
    }
}
