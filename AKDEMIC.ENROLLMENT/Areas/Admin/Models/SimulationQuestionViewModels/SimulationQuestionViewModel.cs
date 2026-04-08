using AKDEMIC.ENROLLMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SimulationQuestionViewModels
{
    public class SimulationQuestionViewModel
    {
        public Guid? Id { get; set; }

        [Display(Name = "Asignatura", Prompt = "Asignatura")]
        public Guid SimulationSubjectId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Área", Prompt = "Área")]
        public Guid SimulationSubjectAreaId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Pregunta", Prompt = "Pregunta")]
        public string Question { get; set; }
    }
}
