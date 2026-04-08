using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologyViewModels
{
    public class PsychologyTestQuestionViewModel
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public bool State { get; set; }  

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Pregunta", Prompt = "Question")]
        [StringLength(maximumLength: 250, MinimumLength = 5, ErrorMessage = "El texto ingresado debe tener como mínimo 5 caracteres")]
        public string Question { get; set; }
        
    }
}
