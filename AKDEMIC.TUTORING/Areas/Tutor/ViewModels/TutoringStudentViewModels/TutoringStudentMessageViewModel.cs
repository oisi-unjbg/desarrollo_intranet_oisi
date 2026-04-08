using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels
{
    public class TutoringStudentMessageViewModel
    {
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Título", Prompt = "Título")]
        public string Title { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Mensaje", Prompt = "Mensaje")]
        public string Body { get; set; }

        [Display(Name = "Alumno")]
        public Guid StudentId { get; set; }
        public Guid TermId { get; set; }
    }
}
