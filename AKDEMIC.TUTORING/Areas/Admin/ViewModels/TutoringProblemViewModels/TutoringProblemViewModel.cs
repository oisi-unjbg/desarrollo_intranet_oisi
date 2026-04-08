using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringProblemViewModels
{
    public class TutoringProblemViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código", Prompt = "Código")]
        public string Code { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Descripción", Prompt = "Descripción")]
        public string Description { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Categoría", Prompt = "Categoría")]
        public byte Category { get; set; }
    }
}
