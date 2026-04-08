using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.SupportOfficeUser.ViewModels.TutoringAttendanceViewModels
{
    public class TutoringAttendanceProblemViewModel
    {
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Atención", Prompt = "Atención")]
        public Guid TutoringAttendanceId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Problema", Prompt = "Problema")]
        public Guid TutoringProblemId { get; set; }
    }
}
