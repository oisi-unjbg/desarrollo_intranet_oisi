
using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Models.TutoringAttendanceViewModels
{
    public class TutoringSessionProblemViewModel
    {
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sesión", Prompt = "Sesión")]
        public Guid TutoringSessionId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Problema", Prompt = "Problema")]
        public Guid TutoringProblemId { get; set; }
    }
}
