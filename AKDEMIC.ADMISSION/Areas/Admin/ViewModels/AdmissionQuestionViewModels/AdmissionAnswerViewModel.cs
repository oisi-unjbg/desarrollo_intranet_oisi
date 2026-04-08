using AKDEMIC.ADMISSION.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionQuestionViewModels
{
    public class AdmissionAnswerViewModel
    {
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Pregunta", Prompt = "Pregunta")]
        public Guid AdmissionQuestionId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Respuesta", Prompt = "Respuesta")]
        public string Answer { get; set; }

        [Display(Name = "Respuesta", Prompt = "Respuesta")]
        public bool IsCorrect { get; set; }
    }
}
