using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.SupportOfficeUser.ViewModels.TutoringStudentViewModels
{
    public class TutoringSessionAttendanceViewModel
    {
        [Display(Name = "Id", Prompt = "Id")]
        public Guid TutoringSessionStudentId { get; set; }

        [Display(Name = "Sesión", Prompt = "Sesión")]
        public Guid TutoringSessionId { get; set; }

        [Display(Name = "Tutorado", Prompt = "Tutorado")]
        public Guid TutoringStudentId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Problema", Prompt = "Problema")]
        public Guid TutoringProblemId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Observación", Prompt = "Observación")]
        public string Observation { get; set; }
    }
}
