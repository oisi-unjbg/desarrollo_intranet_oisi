using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringStudentViewModels
{
    public class NewTutoringStudentViewModel
    {
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Alumno", Prompt = "Alumno")]
        public Guid StudentId { get; set; }
    }
}
