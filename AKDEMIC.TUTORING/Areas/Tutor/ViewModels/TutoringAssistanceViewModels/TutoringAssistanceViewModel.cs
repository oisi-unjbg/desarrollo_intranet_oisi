using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringAssistanceViewModels
{
    public class TutoringAssistanceViewModel
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tutorado", Prompt = "Tutorado")]
        public Guid TutoringStudentStudentId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nota", Prompt = "Nota")]
        public double Grade { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "¿Está Ausente?", Prompt = "¿Está Ausente?")]
        public bool IsAbsent { get; set; }

        [Display(Name = "Observaciones", Prompt = "Observaciones")]
        public string Observations { get; set; }

    }
}
