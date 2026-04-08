using AKDEMIC.ESCALAFON.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerPositionClassificationViewModels
{
    public class WorkerPositionClassificationViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 100, MinimumLength = 1, ErrorMessage = "Debe escribir un nombre de mínimo 1 caracter y máximo 100")]
        [Display(Name = "Name", Prompt = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(ConstantHelpers.STATES.INACTIVE, ConstantHelpers.STATES.ACTIVE, ErrorMessage = "El estado seleccionado es invalido")]
        [Display(Name = "Status", Prompt = "Status")]
        public byte Status { get; set; }
    }
}
