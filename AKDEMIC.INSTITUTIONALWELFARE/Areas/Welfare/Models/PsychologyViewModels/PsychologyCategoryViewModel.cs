using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologyViewModels
{
    public class PsychologyCategoryViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Nombre", Prompt = "Name")]
        [StringLength(maximumLength: 100, MinimumLength = 4, ErrorMessage = "El texto ingresado debe tener como mínimo 4 caracteres")]
        public string Name { get; set; }

    }
}
