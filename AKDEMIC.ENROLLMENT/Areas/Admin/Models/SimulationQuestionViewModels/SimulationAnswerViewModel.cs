using AKDEMIC.ENROLLMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SimulationQuestionViewModels
{
    public class SimulationAnswerViewModel
    {
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Pregunta", Prompt = "Pregunta")]
        public Guid SimulationQuestionId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Respuesta", Prompt = "Respuesta")]
        public string Answer { get; set; }

        [Display(Name = "Respuesta", Prompt = "Respuesta")]
        public bool IsCorrect { get; set; }
    }
}
