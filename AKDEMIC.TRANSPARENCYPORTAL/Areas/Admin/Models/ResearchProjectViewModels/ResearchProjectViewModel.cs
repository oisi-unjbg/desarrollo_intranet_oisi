using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.ResearchProjectViewModels
{
    public class ResearchProjectViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Título a mostrar", Prompt = "Título a mostrar")]
        public string Title { get; set; }

        [Display(Name = "Contenido de la página")]
        public string Content { get; set; }
        public bool WithHyperlink { get; set; }
        public string Hyperlink { get; set; }

        public int Year { get; set; }
    }
}
