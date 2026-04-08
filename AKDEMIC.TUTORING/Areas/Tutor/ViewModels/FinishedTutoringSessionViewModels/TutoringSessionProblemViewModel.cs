using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.FinishedTutoringSessionViewModels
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
