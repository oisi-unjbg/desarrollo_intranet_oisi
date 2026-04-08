using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.PublicInformationViewModels
{
    public class PublicInformationViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Título a mostrar", Prompt = "Título a mostrar")]
        public string Title { get; set; }

        [Display(Name = "Contenido de la página")]
        public string Content { get; set; }
    }
}
